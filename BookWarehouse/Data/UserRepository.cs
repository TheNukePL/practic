using System.Security.Cryptography;
using System.Text;
using Npgsql;
using BookWarehouse.Models;

namespace BookWarehouse.Data;

public class UserRepository
{
    // SHA-256 → 64 символа hex в нижнем регистре (как encode(sha256(..),'hex'))
    public static string Hash(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    // Объект нужной роли или null, если логин/пароль неверны или запись отключена
    public async Task<AppUser?> AuthenticateAsync(string login, string password)
    {
        const string sql = @"SELECT user_id, login, full_name, role_id
                             FROM users
                             WHERE login = @l AND password_hash = @h
                               AND is_active = TRUE";
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("l", login);
        cmd.Parameters.AddWithValue("h", Hash(password));
        await using var r = await cmd.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;
        return UserFactory.Create(r.GetInt32(3), r.GetInt32(0),
                                  r.GetString(1), r.GetString(2));
    }

    // Список пользователей для UsersForm (только для Администратора)
    public async Task<List<(int Id, string Login, string FullName,
                             string Role, bool Active)>> GetAllAsync()
    {
        const string sql = @"SELECT u.user_id, u.login, u.full_name,
                                    r.role_name, u.is_active
                             FROM users u
                             JOIN roles r ON r.role_id = u.role_id
                             ORDER BY u.user_id";
        var list = new List<(int, string, string, string, bool)>();
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add((r.GetInt32(0), r.GetString(1), r.GetString(2),
                      r.GetString(3), r.GetBoolean(4)));
        return list;
    }

    // Новый пользователь: пароль хранится только в виде хэша SHA-256
    public async Task AddAsync(string login, string fullName,
                               string password, int roleId)
    {
        const string sql = @"INSERT INTO users (login, password_hash, full_name, role_id)
                             VALUES (@l, @h, @n, @r)";
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("l", login);
        cmd.Parameters.AddWithValue("h", Hash(password));
        cmd.Parameters.AddWithValue("n", fullName);
        cmd.Parameters.AddWithValue("r", roleId);
        await cmd.ExecuteNonQueryAsync();
    }

    // Включение / отключение учётной записи
    public async Task SetActiveAsync(int userId, bool active)
    {
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "UPDATE users SET is_active = @a WHERE user_id = @id", conn);
        cmd.Parameters.AddWithValue("a", active);
        cmd.Parameters.AddWithValue("id", userId);
        await cmd.ExecuteNonQueryAsync();
    }
}