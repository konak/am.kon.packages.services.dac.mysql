using System;
using System.Data;
using am.kon.packages.dac.mysql;
using am.kon.packages.dac.primitives;
using am.kon.packages.dac.primitives.Exceptions;
using MySql.Data.MySqlClient;

namespace am.kon.packages.services.dac.mysql;

public partial class DatabaseConnectionService
{
    public Task<int> ExecuteNonQueryAsync(string sql, IDataParameter[] parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteNonQueryAsync(sql, parameters, commandType);
    }

    public Task<int> ExecuteNonQueryAsync(string sql, MySqlParameter[] parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteNonQueryAsync(sql, parameters, commandType);
    }

    [Obsolete("Use ExecuteNonQueryAsync(string sql, DacMySqlParameters parameters, ...) instead.", false)]
    public Task<int> ExecuteNonQueryAsync(string sql, DacSqlParameters parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteNonQueryAsync(sql, parameters, commandType);
    }

    public Task<int> ExecuteNonQueryAsync(string sql, DacMySqlParameters parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteNonQueryAsync(sql, parameters, commandType);
    }
}
