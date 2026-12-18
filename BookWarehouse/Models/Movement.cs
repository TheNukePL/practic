namespace BookWarehouse.Models;

public enum MovementType { In, Out, WriteOff }

public static class MovementTypes
{
    public static string ToDb(this MovementType t) => t switch
    {
        MovementType.In       => "IN",
        MovementType.Out      => "OUT",
        MovementType.WriteOff => "WRITE_OFF",
        _ => throw new ArgumentOutOfRangeException(nameof(t))
    };

    public static MovementType Parse(string code) => code switch
    {
        "IN"        => MovementType.In,
        "OUT"       => MovementType.Out,
        "WRITE_OFF" => MovementType.WriteOff,
        _ => throw new ArgumentException("Неизвестный тип операции: " + code)
    };

    public static string ToRussian(this MovementType t) => t switch
    {
        MovementType.In  => "Приход",
        MovementType.Out => "Расход",
        _                => "Списание"
    };
}

public class StockMovement : Entity
{
    private int _quantity = 1;

    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int UserId { get; set; }
    public string UserName { get; set; } = "";
    public MovementType Type { get; set; }
    public DateTime Date { get; set; }
    public string Comment { get; set; } = "";

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Количество должно быть больше нуля");
            _quantity = value;
        }
    }

    public string TypeText => Type.ToRussian();

    public override string GetDescription() =>
        $"{Date:dd.MM.yyyy HH:mm} — {TypeText}, {Quantity} шт. — {BookTitle}";
}