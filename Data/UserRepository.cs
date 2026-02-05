using Dapper;
using DapperCrudDemo.Models;

namespace DapperCrudDemo.Data;

public class UserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(
            "SELECT Id, Username, PasswordHash FROM Users WHERE Username = @Username",
            new { Username = username });
    }
}
