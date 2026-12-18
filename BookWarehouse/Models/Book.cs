namespace BookWarehouse.Models;

public class Book : Entity
{
    private string _title = "";
    private decimal _price = 0.01m;
    private int _quantity;

    public string Isbn { get; set; } = "";

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название не может быть пустым");
            _title = value.Trim();
        }
    }

    // Вариант 2: связь «многие ко многим» — у книги несколько авторов
    public List<Author> Authors { get; set; } = new();

    /// <summary>Строка для dataGridView; заполняется SELECT со string_agg.</summary>
    public string AuthorsText { get; set; } = "";

    public int PublisherId { get; set; }
    public string PublisherName { get; set; } = "";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = "";
    public int Year { get; set; }

    public decimal Price
    {
        get => _price;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Цена должна быть больше нуля");
            _price = value;
        }
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value < 0)
                throw new ArgumentException("Остаток не может быть отрицательным");
            _quantity = value;
        }
    }

    public int MinQuantity { get; set; } = 5;
    public string Shelf { get; set; } = "";

    // Вычисляемые свойства (без хранения в БД)
    public decimal TotalValue => Price * Quantity;
    public bool IsLowStock => Quantity <= MinQuantity;

    public override string GetDescription() =>
        $"{Title} ({AuthorsText}), {Year} г., {Price:N2} руб.";
}