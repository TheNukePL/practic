namespace BookWarehouse.Models;

/// <summary>Базовая сущность: идентификатор и текстовое описание.</summary>
public abstract class Entity
{
    public int Id { get; set; }
    public abstract string GetDescription();   // каждый потомок реализует по-своему
    public override string ToString() => GetDescription();
}

/// <summary>Автор для таблицы связи book_authors (вариант 2).</summary>
public record Author(int Id, string FullName);