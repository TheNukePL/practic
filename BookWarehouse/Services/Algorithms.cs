namespace BookWarehouse.Services;

using BookWarehouse.Models;

/// <summary>Подпрограммы обработки массива книг (структурный стиль).</summary>
public static class Algorithms
{
    // Сумма: цикл for с накоплением
    public static int CountTotalQuantity(Book[] books)
    {
        int sum = 0;
        for (int i = 0; i < books.Length; i++)
            sum += books[i].Quantity;
        return sum;
    }

    // Стоимость склада: цикл foreach
    public static decimal CalcStockValue(Book[] books)
    {
        decimal total = 0m;
        foreach (Book b in books)
            total += b.Price * b.Quantity;
        return total;
    }

    // Максимум: начальное значение + сравнение в цикле
    public static Book? FindMostExpensive(Book[] books)
    {
        if (books.Length == 0) return null;      // ветвление: пустой массив
        Book max = books[0];
        for (int i = 1; i < books.Length; i++)
            if (books[i].Price > max.Price) max = books[i];
        return max;
    }

    // Подсчёт книг с низким остатком: цикл while
    public static int CountLowStock(Book[] books)
    {
        int i = 0, count = 0;
        while (i < books.Length)
        {
            if (books[i].IsLowStock) count++;
            i++;
        }
        return count;
    }

    // Линейный поиск по ISBN с досрочным выходом; -1, если не найдено
    public static int FindIndexByIsbn(Book[] books, string isbn)
    {
        for (int i = 0; i < books.Length; i++)
            if (books[i].Isbn == isbn) return i;
        return -1;
    }

    // Сортировка пузырьком по возрастанию цены (на месте)
    public static void SortByPrice(Book[] books)
    {
        for (int i = 0; i < books.Length - 1; i++)
            for (int j = 0; j < books.Length - 1 - i; j++)
                if (books[j].Price > books[j + 1].Price)
                    (books[j], books[j + 1]) = (books[j + 1], books[j]);
    }

    // Массив счётчиков: книги по ценовым диапазонам
    public static int[] CountByPriceRange(Book[] books)
    {
        int[] ranges = new int[3];               // до 500; 500–1500; свыше 1500
        foreach (Book b in books)
        {
            if (b.Price < 500m) ranges[0]++;
            else if (b.Price <= 1500m) ranges[1]++;
            else ranges[2]++;
        }
        return ranges;
    }
}