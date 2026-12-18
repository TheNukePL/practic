namespace BookWarehouse.Models;

/// <summary>Фабрика: по role_id из БД создаёт объект нужного класса (схема Б).</summary>
public static class UserFactory
{
    public static AppUser Create(int roleId, int id, string login, string fullName) => roleId switch
    {
        1 => new Administrator(id, login, fullName),
        2 => new Storekeeper(id, login, fullName),
        3 => new Manager(id, login, fullName),
        _ => throw new ArgumentException("Неизвестная роль: " + roleId)
    };
}
