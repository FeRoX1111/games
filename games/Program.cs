
using games.Database;
using games.Repositories;

string connectionString =
    "Host=localhost;Port=5432;Database=accounts_db;Username=admin;Password=1234";

var factory = new DbConnectionFactory(connectionString);

var repository = new GameAccountRepository(factory);

try
{
    int userId = 1;

    // Привязываем две игры
    await repository.LinkAsync(userId, 1);
    await repository.LinkAsync(userId, 2);

    Console.WriteLine("Игры привязаны!");

    // Получаем игры пользователя
    var games = await repository.GetGamesByUserAsync(userId);

    Console.WriteLine("\nИгры пользователя:");

    foreach (var game in games)
    {
        Console.WriteLine($"{game.Id}. {game.Title}");
    }

    // Получаем пользователей первой игры
    var users = await repository.GetUsersByGameAsync(1);

    Console.WriteLine("\nПользователи первой игры:");

    foreach (var user in users)
    {
        Console.WriteLine(
            $"{user.Id}. {user.FirstName} {user.LastName}");
    }

    // Отвязываем первую игру
    await repository.UnlinkAsync(userId, 1);

    Console.WriteLine("\nПервая игра отвязана!");

    // Проверяем результат
    games = await repository.GetGamesByUserAsync(userId);

    Console.WriteLine("\nОставшиеся игры:");

    foreach (var game in games)
    {
        Console.WriteLine($"{game.Id}. {game.Title}");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка: " + ex.Message);
}
