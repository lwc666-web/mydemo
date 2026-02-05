using Microsoft.Data.Sqlite;
using System.Data;

namespace DapperCrudDemo.Data;

public class SqliteConnectionFactory : IDbConnectionFactory
{
    private readonly IConfiguration _configuration;

    public SqliteConnectionFactory(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("未配置 DefaultConnection");
        return new SqliteConnection(connectionString);
    }
}
