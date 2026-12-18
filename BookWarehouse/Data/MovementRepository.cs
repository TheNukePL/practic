using Npgsql;
using BookWarehouse.Models;

namespace BookWarehouse.Data;

public class MovementRepository
{
    // Остаток меняет триггер fn_apply_movement; при нехватке товара он возбуждает исключение
    public async Task AddAsync(StockMovement m)
    {
        const string sql = @"INSERT INTO stock_movements
                             (book_id, user_id, movement_type, quantity, comment)
                             VALUES (@b, @u, @t, @q, @c)";
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("b", m.BookId);
        cmd.Parameters.AddWithValue("u", m.UserId);
        cmd.Parameters.AddWithValue("t", m.Type.ToDb());
        cmd.Parameters.AddWithValue("q", m.Quantity);
        cmd.Parameters.AddWithValue("c",
            string.IsNullOrWhiteSpace(m.Comment) ? DBNull.Value : (object)m.Comment);
        await cmd.ExecuteNonQueryAsync();
    }

    // Журнал последних операций по книге
    public async Task<List<StockMovement>> GetByBookAsync(int bookId)
    {
        const string sql = @"
            SELECT m.movement_id, m.movement_type, m.quantity, m.movement_date,
                   COALESCE(m.comment, ''), u.full_name, b.title
            FROM stock_movements m
            JOIN users u ON u.user_id = m.user_id
            JOIN books b ON b.book_id = m.book_id
            WHERE m.book_id = @id
            ORDER BY m.movement_date DESC, m.movement_id DESC
            LIMIT 100";
        var list = new List<StockMovement>();
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", bookId);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
        {
            list.Add(new StockMovement
            {
                Id = r.GetInt32(0), BookId = bookId,
                Type = MovementTypes.Parse(r.GetString(1)),
                Quantity = r.GetInt32(2), Date = r.GetDateTime(3),
                Comment = r.GetString(4), UserName = r.GetString(5),
                BookTitle = r.GetString(6)
            });
        }
        return list;
    }
}