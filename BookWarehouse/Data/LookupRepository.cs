using Npgsql;

namespace BookWarehouse.Data;

public record LookupItem(int Id, string Name)
{
    public override string ToString() => Name;    // для ComboBox
}

public class LookupRepository
{
    public Task<List<LookupItem>> GetAuthorsAsync() =>
        LoadAsync("SELECT author_id, full_name FROM authors ORDER BY full_name");
    public Task<List<LookupItem>> GetPublishersAsync() =>
        LoadAsync("SELECT publisher_id, name FROM publishers ORDER BY name");
    public Task<List<LookupItem>> GetCategoriesAsync() =>
        LoadAsync("SELECT category_id, name FROM categories ORDER BY name");
    public Task<List<LookupItem>> GetRolesAsync() =>
        LoadAsync("SELECT role_id, role_name FROM roles ORDER BY role_id");

    // sql — только константы этого класса, ввод пользователя сюда не попадает
    private static async Task<List<LookupItem>> LoadAsync(string sql)
    {
        var list = new List<LookupItem>();
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(new LookupItem(reader.GetInt32(0), reader.GetString(1)));
        return list;
    }
}