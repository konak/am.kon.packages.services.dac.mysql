# am.kon.packages.services.dac.mysql

`am.kon.packages.services.dac.mysql` wraps the MySQL DAC provider in an injectable service so you can resolve database connections via ASP.NET Core (or generic host) dependency injection. It mirrors the API exposed by the MSSQL service, making it straightforward to switch providers while keeping higher-level code identical.

## Installation

```bash
 dotnet add package am.kon.packages.services.dac.mysql
```

## Configuration

Add the DAC sections to `appsettings.json` (or another configuration source):

```json
{
  "am.kon.dac": {
    "DefaultConnection": "Primary"
  },
  "ConnectionStrings": {
    "Primary": "Server=localhost;Database=app;Uid=root;Pwd=change-me;",
    "Archive": "Server=localhost;Database=archive;Uid=root;Pwd=another-secret;"
  }
}
```

Register options and the service during startup:

```csharp
using am.kon.packages.dac.primitives.Config;
using am.kon.packages.services.dac.mysql;
using am.kon.packages.services.dac.mysql.Config;

services.Configure<DacConfig>(configuration.GetSection(DacConfig.SectionDefaultName));
services.Configure<ConnectionStringsConfig>(configuration.GetSection(ConnectionStringsConfig.SectionDefaultName));
services.AddSingleton<DatabaseConnectionService>();
```

## Working with the service

```csharp
public sealed class CustomerRepository
{
    private readonly DatabaseConnectionService _connections;

    public CustomerRepository(DatabaseConnectionService connections) => _connections = connections;

    public async Task<int> DeactivateAsync(long customerId)
    {
        var parameters = new DacMySqlParameters()
            .AddItem("@CustomerId", customerId);

        return await _connections.ExecuteNonQueryAsync(
            sql: "UPDATE customers SET is_active = 0 WHERE customer_id = @CustomerId",
            parameters: parameters.ToArray());
    }
}
```

All method groups from the provider are available—`ExecuteReaderAsync`, `ExecuteScalarAsync`, `FillData`, `GetDataSet`, etc.—with overloads for `IDataParameter[]`, `MySqlParameter[]`, and `DacMySqlParameters`.

## Transactional work

Access the underlying provider through `DefaultDatabase` to orchestrate batch work or transactions:

```csharp
var database = connections.DefaultDatabase;

await database.ExecuteTransactionalSQLBatchAsync(async transaction =>
{
    var conn = (MySqlConnection)transaction.Connection;
    var tx = (MySqlTransaction)transaction;

    using var debit = new MySqlCommand("UPDATE accounts SET balance = balance - @amount WHERE id = @source", conn, tx);
    debit.Parameters.AddWithValue("@amount", amount);
    debit.Parameters.AddWithValue("@source", sourceAccount);
    await debit.ExecuteNonQueryAsync();

    using var credit = new MySqlCommand("UPDATE accounts SET balance = balance + @amount WHERE id = @target", conn, tx);
    credit.Parameters.AddWithValue("@amount", amount);
    credit.Parameters.AddWithValue("@target", targetAccount);
    await credit.ExecuteNonQueryAsync();

    return true;
});
```

To coordinate updates across multiple named databases, wrap the calls in a `TransactionScope` (MySQL supports distributed transactions when MSDTC is configured) and only call `scope.Complete()` when every operation succeeds.

```csharp
using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

await connections.DefaultDatabase.ExecuteTransactionalSQLBatchAsync(...);
await connections["Archive"].ExecuteTransactionalSQLBatchAsync(...);

scope.Complete();
```

## Deriving specialised services

If you prefer to expose domain-specific helpers, derive from `DatabaseConnectionService` and add convenience methods that call into the base implementation:

```csharp
public sealed class ReportingConnectionService : DatabaseConnectionService
{
    public ReportingConnectionService(
        ILogger<DatabaseConnectionService> logger,
        IConfiguration configuration,
        IOptions<DacConfig> dacConfig,
        IOptions<ConnectionStringsConfig> connectionStrings)
        : base(logger, configuration, dacConfig, connectionStrings) { }

    public Task<DataTable> LoadSnapshotAsync(int year, int month)
    {
        var parameters = new DacMySqlParameters()
            .AddItem("@year", year)
            .AddItem("@month", month);

        return Task.FromResult(DefaultDatabase.GetDataTable(
            sql: "CALL reporting_monthly_snapshot(@year, @month)",
            parameters: parameters.ToArray(),
            commandType: CommandType.StoredProcedure));
    }
}
```

Register the derived type alongside the base service if consumers rely on the shared indexer and lifecycle methods.

## Lifecycle hooks

- `Start()` currently returns a completed task. It exists for symmetry with hosted services.
- `Stop()` cancels the internal `CancellationTokenSource`, signalling any long-running operations to finish promptly.

Call `Stop()` from your host shutdown path, or wrap the service in an `IHostedService` adapter to do it automatically.

For lower-level access without dependency injection, rely on [`am.kon.packages.dac.mysql`](../am.kon.packages.dac.mysql/README.md) directly.
