using Dapper;

namespace DapperCrudDemo.Data;

public class DbInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DbInitializer(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task InitializeAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        await connection.ExecuteAsync(@"
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL
);");

        await connection.ExecuteAsync(@"
CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL,
    Price REAL NOT NULL,
    Description TEXT NULL
);");

        const string adminUser = "admin";
        const string adminPassword = "123456";
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(adminPassword);

        var exists = await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM Users WHERE Username = @Username",
            new { Username = adminUser });

        if (exists == 0)
        {
            await connection.ExecuteAsync(
                "INSERT INTO Users (Username, PasswordHash) VALUES (@Username, @PasswordHash)",
                new { Username = adminUser, PasswordHash = passwordHash });
        }
    }
}
