using api.Infrastructure.Interfaces;
using System.Data;
using System.Data.SqlClient;

namespace api.Infrastructure;

public class SqlServerConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public SqlServerConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("ToDoApp")
            ?? throw new InvalidOperationException("Connection string 'ToDoApp' not found.");
    }

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}
