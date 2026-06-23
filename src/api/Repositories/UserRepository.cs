using api.Infrastructure.Interfaces;
using api.Models.Entities;
using api.Repositories.Interfaces;
using Dapper;

namespace api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UserRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    /// <inheritdoc/>
    public User Add(User user)
    {
        const string sql = @"
            INSERT INTO T_User (Email, FirstName, LastName)
            VALUES (@Email, @FirstName, @LastName);
            SELECT CAST(SCOPE_IDENTITY() as int);";

        using var db = _connectionFactory.CreateConnection();
        var id = db.QuerySingle<int>(sql, user);
        user.UserId = id;
        return user;
    }

    /// <inheritdoc/>
    public IReadOnlyList<User> GetAll()
    {
        const string sql = @"
            SELECT UserId, Email, FirstName, LastName
            FROM T_User
            ORDER BY UserId;";

        using var db = _connectionFactory.CreateConnection();
        return db.Query<User>(sql).ToList();
    }

    /// <inheritdoc/>
    public User? GetByEmail(string email)
    {
        const string sql = @"
            SELECT UserId, Email, FirstName, LastName
            FROM T_User
            WHERE Email = @Email;";

        using var db = _connectionFactory.CreateConnection();
        return db.QueryFirstOrDefault<User>(sql, new { Email = email });
    }
}
