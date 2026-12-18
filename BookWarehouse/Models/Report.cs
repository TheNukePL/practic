using System.Text;

namespace BookWarehouse.Models;

public abstract class Report
{
    public abstract string Title { get; }
    protected abstract bool Include(Book b);
    protected virtual string Format(Book b, int n) =>
        $"{n}. {b.Title} — {b.Quantity} шт.";
    protected virtual string Footer(int count) => $"Всего позиций: {count}";

    // Общий алгоритм: цикл по массиву + условие внутри цикла (схема Г)
    public string Build(Book[] books)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Title);
        sb.AppendLine(new string('-', 70));
        int n = 0;
        for (int i = 0; i < books.Length; i++)
        {
            if (Include(books[i]))
            {
                n++;
                sb.AppendLine(Format(books[i], n));
            }
        }
        sb.AppendLine(new string('-', 70));
        sb.AppendLine(Footer(n));
        return sb.ToString();
    }
}

public class LowStockReport : Report
{
    public override string Title => "ОТЧЁТ: книги с низким остатком";
    protected override bool Include(Book b) => b.IsLowStock;
    protected override string Format(Book b, int n) =>
        $"{n}. {b.AuthorsText} — {b.Title}: остаток {b.Quantity}, " +
        $"минимум {b.MinQuantity}, заказать не менее {b.MinQuantity - b.Quantity + 1} шт.";
}

public class InventoryReport : Report
{
    public override string Title => "ИНВЕНТАРИЗАЦИОННАЯ ВЕДОМОСТЬ";
    protected override bool Include(Book b) => true;
    protected override string Format(Book b, int n) =>
        $"{n}. {b.Isbn} | {b.Title} | {b.AuthorsText} | " +
        $"{b.Quantity} шт. x {b.Price:N2} = {b.TotalValue:N2} руб.";
}