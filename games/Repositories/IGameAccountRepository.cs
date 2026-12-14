
using games.Models;

namespace games.Repositories;

public interface IGameAccountRepository
{
    Task LinkAsync(int userId, int gameId);

    Task UnlinkAsync(int userId, int gameId);

    Task<List<Game>> GetGamesByUserAsync(int userId);

    Task<List<User>> GetUsersByGameAsync(int gameId);
}
