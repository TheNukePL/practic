using Npgsql;
using NpgsqlTypes;
using BookWarehouse.Models;

namespace BookWarehouse.Data;

public class BookRepository
{
    private const string SelectSql = @"
        SELECT b.book_id, b.isbn, b.title,
               COALESCE(string_agg(a.full_name, ', ' ORDER BY a.full_name), '')
                   AS authors,
               b.publisher_id, p.name, b.category_id, c.name,
               b.year_published, b.price, b.quantity, b.min_quantity, b.shelf
        FROM books b
        JOIN publishers p ON p.publisher_id = b.publisher_id
        JOIN categories c ON c.category_id = b.category_id
        LEFT JOIN book_authors ba ON ba.book_id = b.book_id
        LEFT JOIN authors a       ON a.author_id = ba.author_id";

    // GROUP BY вынесен отдельно: по правилам SQL условие WHERE
    // должно стоять до группировки
    private const string GroupSql = @"
        GROUP BY b.book_id, b.isbn, b.title, b.publisher_id, p.name,
                 b.category_id, c.name, b.year_published, b.price,
                 b.quantity, b.min_quantity, b.shelf";

    private static Book Map(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0), Isbn = r.GetString(1), Title = r.GetString(2),
        AuthorsText = r.GetString(3),
        PublisherId = r.GetInt32(4), PublisherName = r.GetString(5),
        CategoryId = r.GetInt32(6), CategoryName = r.GetString(7),
        Year = r.GetInt32(8), Price = r.GetDecimal(9),
        Quantity = r.GetInt32(10), MinQuantity = r.GetInt32(11),
        Shelf = r.IsDBNull(12) ? "" : r.GetString(12)
    };

    // Поиск и фильтр: один запрос с параметрами; пустая строка / 0 = «без условия»
    public async Task<List<Book>> GetAllAsync(string search = "", int categoryId = 0)
    {
        const string where = @"
            WHERE (@s = '' OR b.title ILIKE '%' || @s || '%'
                           OR a.full_name ILIKE '%' || @s || '%'
                           OR b.isbn ILIKE '%' || @s || '%')
              AND (@cat = 0 OR b.category_id = @cat)";
        var list = new List<Book>();
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(SelectSql + where + GroupSql + " ORDER BY b.title", conn);
        cmd.Parameters.AddWithValue("s", search ?? "");
        cmd.Parameters.AddWithValue("cat", categoryId);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    // Одна книга по идентификатору (обновление формы после движения)
    public async Task<Book?> GetByIdAsync(int id)
    {
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(SelectSql + " WHERE b.book_id = @id" + GroupSql, conn);
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    // Список «Требуют заказа»: остаток не выше минимального (для Dashboard)
    public async Task<List<Book>> GetLowStockAsync()
    {
        const string sql = SelectSql +
            " WHERE b.quantity <= b.min_quantity" + GroupSql +
            " ORDER BY (b.min_quantity - b.quantity) DESC, b.title";
        var list = new List<Book>();
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(Map(reader));
        return list;
    }

    // Общие параметры книги для INSERT и UPDATE
    private static void AddBookParameters(NpgsqlCommand cmd, Book b)
    {
        cmd.Parameters.AddWithValue("isbn", b.Isbn);
        cmd.Parameters.AddWithValue("title", b.Title);
        cmd.Parameters.AddWithValue("p", b.PublisherId);
        cmd.Parameters.AddWithValue("c", b.CategoryId);
        cmd.Parameters.AddWithValue("y", b.Year);
        cmd.Parameters.AddWithValue("price", b.Price);
        cmd.Parameters.AddWithValue("min", b.MinQuantity);
        cmd.Parameters.AddWithValue("shelf",
            string.IsNullOrWhiteSpace(b.Shelf) ? DBNull.Value : (object)b.Shelf);
    }

    private const string InsertSql = @"
        INSERT INTO books (isbn, title, publisher_id, category_id,
                           year_published, price, quantity, min_quantity, shelf)
        VALUES (@isbn, @title, @p, @c, @y, @price, @q, @min, @shelf)
        RETURNING book_id";
    private const string UpdateSql = @"
        UPDATE books SET isbn = @isbn, title = @title, publisher_id = @p,
                         category_id = @c, year_published = @y, price = @price,
                         min_quantity = @min, shelf = @shelf
        WHERE book_id = @id";

    private const string LinkSql =
        "INSERT INTO book_authors (book_id, author_id) VALUES (@b, @a)";

    // Вставка связей «книга — автор» (вариант 2)
    private static async Task InsertLinksAsync(NpgsqlConnection conn,
        NpgsqlTransaction tx, int bookId, IReadOnlyList<Author> authors)
    {
        await using var link = new NpgsqlCommand(LinkSql, conn, tx);
        link.Parameters.Add("b", NpgsqlDbType.Integer);
        link.Parameters.Add("a", NpgsqlDbType.Integer);
        foreach (Author author in authors)
        {
            link.Parameters["b"].Value = bookId;
            link.Parameters["a"].Value = author.Id;
            await link.ExecuteNonQueryAsync();
        }
    }

    // Сохранение книги с несколькими авторами: одна транзакция
    public async Task<int> AddAsync(Book b)
    {
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        int bookId;
        await using (var cmd = new NpgsqlCommand(InsertSql, conn, tx))
        {
            AddBookParameters(cmd, b);
            cmd.Parameters.AddWithValue("q", b.Quantity);
            bookId = (int)(await cmd.ExecuteScalarAsync())!;
        }
        await InsertLinksAsync(conn, tx, bookId, b.Authors);
        await tx.CommitAsync();
        return bookId;
    }

    // Изменение книги: остаток здесь НЕ меняется — только движением товара
    public async Task UpdateAsync(Book b)
    {
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        await using (var cmd = new NpgsqlCommand(UpdateSql, conn, tx))
        {
            AddBookParameters(cmd, b);
            cmd.Parameters.AddWithValue("id", b.Id);
            await cmd.ExecuteNonQueryAsync();
        }

        await using (var del = new NpgsqlCommand(
            "DELETE FROM book_authors WHERE book_id = @id", conn, tx))
        {
            del.Parameters.AddWithValue("id", b.Id);
            await del.ExecuteNonQueryAsync();
        }
        await InsertLinksAsync(conn, tx, b.Id, b.Authors);
        await tx.CommitAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new NpgsqlCommand(
            "DELETE FROM books WHERE book_id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        await cmd.ExecuteNonQueryAsync();     // связи удалит ON DELETE CASCADE
    }

    // Агрегаты через ExecuteScalar для Dashboard и строки итогов
    public async Task<(long Titles, long Copies, decimal Value)> GetStatsAsync()
    {
        await using var conn = Db.CreateConnection();
        await conn.OpenAsync();
        long titles = Convert.ToInt64(
            await ScalarAsync(conn, "SELECT COUNT(*) FROM books"));
        long copies = Convert.ToInt64(
            await ScalarAsync(conn, "SELECT COALESCE(SUM(quantity),0) FROM books"));
        decimal value = Convert.ToDecimal(
            await ScalarAsync(conn, "SELECT COALESCE(SUM(price*quantity),0) FROM books"));
        return (titles, copies, value);
    }

    private static async Task<object?> ScalarAsync(NpgsqlConnection conn, string sql)
    {
        await using var cmd = new NpgsqlCommand(sql, conn);
        return await cmd.ExecuteScalarAsync();
    }
}