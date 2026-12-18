using Npgsql;

namespace BookWarehouse.Data;

public static class Db
{
    public static NpgsqlConnection CreateConnection() => new(Config.ConnectionString);

    /// <summary>Проверка доступности БД для индикатора «Open / Closed».</summary>
    public static async Task<bool> CheckAsync()
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync();
            return true;
        }
        catch { return false; }
    }
}