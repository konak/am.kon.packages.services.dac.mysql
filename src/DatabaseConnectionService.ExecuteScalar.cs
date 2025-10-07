using System;
using System.Data;
using am.kon.packages.dac.mysql;
using am.kon.packages.dac.primitives;
using am.kon.packages.dac.primitives.Exceptions;
using MySql.Data.MySqlClient;

namespace am.kon.packages.services.dac.mysql;

public partial class DatabaseConnectionService
{
    public Task<object> ExecuteScalarAsync(string sql, IDataParameter[] parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteScalarAsync(sql, parameters, commandType);
    }

    public Task<object> ExecuteScalarAsync(string sql, MySqlParameter[] parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteScalarAsync(sql, parameters, commandType);
    }

    [Obsolete("Use ExecuteScalarAsync(string sql, DacMySqlParameters parameters, ...) instead.", false)]
    public Task<object> ExecuteScalarAsync(string sql, DacSqlParameters parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteScalarAsync(sql, parameters, commandType);
    }

    public Task<object> ExecuteScalarAsync(string sql, DacMySqlParameters parameters, CommandType commandType = CommandType.Text)
    {
        return _defaultDatabase.ExecuteScalarAsync(sql, parameters, commandType);
    }
}
