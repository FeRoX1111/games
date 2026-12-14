
using games.Database;
using games.Models;
using Npgsql;

namespace games.Repositories;

public class GameAccountRepository : IGameAccountRepository
{
    private readonly DbConnectionFactory _factory;

    public GameAccountRepository(DbConnectionFactory factory)
    {
        _factory = factory;
    }

    // Привязка игры к пользователю
    public async Task LinkAsync(int userId, int gameId)
    {
        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync();

        string sql = @"
            INSERT INTO table_games_users (id_user, id_game)
            VALUES (@userId, @gameId)
            ON CONFLICT (id_user, id_game) DO NOTHING;
        ";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@userId", userId);
        command.Parameters.AddWithValue("@gameId", gameId);

        try
        {
            await command.ExecuteNonQueryAsync();
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            throw new Exception(
                "Пользователь или игра не найдены.");
        }
    }

    // Отвязка игры от пользователя
    public async Task UnlinkAsync(int userId, int gameId)
    {
        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync();

        string sql = @"
            DELETE FROM table_games_users
            WHERE id_user = @userId
            AND id_game = @gameId;
        ";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@userId", userId);
        command.Parameters.AddWithValue("@gameId", gameId);

        await command.ExecuteNonQueryAsync();
    }

    // Получение игр пользователя
    public async Task<List<Game>> GetGamesByUserAsync(int userId)
    {
        var games = new List<Game>();

        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync();

        string sql = @"
            SELECT g.id, g.title
            FROM table_games g
            INNER JOIN table_games_users gu
                ON g.id = gu.id_game
            WHERE gu.id_user = @userId;
        ";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@userId", userId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            games.Add(new Game
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1)
            });
        }

        return games;
    }

    // Получение пользователей игры
    public async Task<List<User>> GetUsersByGameAsync(int gameId)
    {
        var users = new List<User>();

        await using var connection = _factory.CreateConnection();
        await connection.OpenAsync();

        string sql = @"
            SELECT u.id, u.first_name, u.last_name
            FROM table_users u
            INNER JOIN table_games_users gu
                ON u.id = gu.id_user
            WHERE gu.id_game = @gameId;
        ";

        await using var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@gameId", gameId);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            users.Add(new User
            {
                Id = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2)
            });
        }

        return users;
    }
}
