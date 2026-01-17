using Microsoft.Data.SqlClient;
using Dapper;
using System.Data;

namespace HardwareShopPOS.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        _connectionString = Program.Settings.ConnectionString;
    }

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public SqlConnection GetConnection()
    {
        return new SqlConnection(_connectionString);
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var connection = GetConnection();
            await connection.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? param = null)
    {
        using var connection = GetConnection();
        return await connection.QueryAsync<T>(sql, param);
    }

    public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? param = null)
    {
        using var connection = GetConnection();
        return await connection.QueryFirstOrDefaultAsync<T>(sql, param);
    }

    public async Task<int> ExecuteAsync(string sql, object? param = null)
    {
        using var connection = GetConnection();
        return await connection.ExecuteAsync(sql, param);
    }

    public async Task<T> ExecuteScalarAsync<T>(string sql, object? param = null)
    {
        using var connection = GetConnection();
        return await connection.ExecuteScalarAsync<T>(sql, param);
    }

    // Get next invoice number
    public async Task<string> GetNextInvoiceNumberAsync(string prefix, string tableName, string columnName)
    {
        var sql = $@"
            SELECT ISNULL(MAX(CAST(SUBSTRING({columnName}, LEN(@Prefix) + 2, LEN({columnName})) AS INT)), 0) + 1
            FROM {tableName}
            WHERE {columnName} LIKE @Prefix + '-%'";
        
        using var connection = GetConnection();
        var nextNumber = await connection.ExecuteScalarAsync<int>(sql, new { Prefix = prefix });
        return $"{prefix}-{nextNumber:D4}";
    }
}
