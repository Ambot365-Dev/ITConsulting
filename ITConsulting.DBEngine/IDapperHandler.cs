using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;
using Dapper;
using static Dapper.SqlMapper;

namespace ITConsulting.DBEngine
{
    public interface IDapperHandler
    {
        IDbConnection Connection { get; }

        // return the single-row result
        Task<T> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null,
            CommandType commandType = CommandType.Text);

        // single row, e.g., from SP
        Task<T> QuerySingleAsync<T>(string sql, object? parameters = null,
            CommandType commandType = CommandType.Text);

        // scalar value
        Task<T> ExecuteScalarAsync<T>(string sql, object? parameters = null,
            CommandType commandType = CommandType.Text);

        // insert / update / delete
        Task<int> ExecuteAsync(string sql, object? parameters = null,
            CommandType commandType = CommandType.Text);

        // multiple rows
        Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null,
            CommandType commandType = CommandType.Text);

        // multiple result sets
        Task<GridReader> QueryMultipleAsync(string sql, object? parameters = null,
            CommandType commandType = CommandType.Text);

        // execute a script (no result)
        void ExecuteScript(string script);

        // execute script and return scalar
        object ExecuteScalar(string script);
    }

    public class DapperHandler : IDapperHandler
    {
        private readonly IConfiguration _configuration;

        public DapperHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection Connection
        {
            get
            {
                return new NpgsqlConnection(
                    _configuration.GetConnectionString("ConnString"));
            }
        }

        public async Task<T> QueryFirstOrDefaultAsync<T>(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = Connection;
            return await connection.QueryFirstOrDefaultAsync<T>(
                sql, parameters, commandType: commandType);
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = Connection;
            return await connection.QueryAsync<T>(
                sql, parameters, commandType: commandType, commandTimeout: 600);
        }

        public async Task<T> QuerySingleAsync<T>(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = Connection;
            return await connection.QuerySingleAsync<T>(
                sql, parameters, commandType: commandType);
        }

        public async Task<T> ExecuteScalarAsync<T>(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = Connection;
            return await connection.ExecuteScalarAsync<T>(
                sql, parameters, commandType: commandType);
        }

        public async Task<int> ExecuteAsync(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = Connection;
            return await connection.ExecuteAsync(
                sql, parameters, commandType: commandType);
        }

        public async Task<GridReader> QueryMultipleAsync(
            string sql,
            object? parameters = null,
            CommandType commandType = CommandType.Text)
        {
            using var connection = Connection;
            return await connection.QueryMultipleAsync(
                sql, parameters, commandType: commandType, commandTimeout: 180);
        }

        public void ExecuteScript(string script)
        {
            using var connection = Connection;
            connection.Open();
            connection.Execute(script);
        }

        public object ExecuteScalar(string script)
        {
            using var connection = Connection;
            connection.Open();
            return connection.ExecuteScalar(script);
        }
    }
}
