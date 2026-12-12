using System;
namespace Lab10.Library;

public class Goods : IInit, IComparable<Goods>, ICloneable
{
    internal static readonly Random Generator = new Random();

    private string name = "";
    private decimal price;
    private int quantity;
    private Department department = null!;

    public string Name
    {
        get => name;
        set => name = !string.IsNullOrWhiteSpace(value)
            ? value.Trim()
            : throw new ArgumentException("Название товара не должно быть пустым.");
    }

    public decimal Price
    {
        get => price;
        set => price = value >= 0 && value <= 1000000
            ? value : throw new ArgumentException("Цена должна быть от 0 до 1000000.");
    }

    public int Quantity
    {
        get => quantity;
        set => quantity = value >= 0 && value <= 1000000
            ? value : throw new ArgumentException("Количество должно быть от 0 до 1000000.");
    }

    public Department Department
    {
        get => department;
        set => department = value ?? throw new ArgumentException("Отдел не указан.");
    }

    public Goods() : this("Товар", 0, 0, new Department("Общий")) { }

    public Goods(string name, decimal price, int quantity, Department department)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
        Department = department;
    }

    public Goods(Goods other) : this(other.Name, other.Price, other.Quantity, new Department(other.Department)) { }

    // Обычный метод всегда показывает поля базового класса.
    public void ShowBase() => Console.WriteLine($"Товар: {Name}, цена: {Price:F2}, количество: {Quantity}, отдел: {Department.Name}");

    public virtual string GetDescription() => $"Товар: {Name}, цена: {Price:F2}, количество: {Quantity}, отдел: {Department.Name}";
    public virtual void Show() => Console.WriteLine(GetDescription());

    public virtual void Init()
    {
        Name = Input.ReadText("Название: ");
        Price = Input.ReadDecimal("Цена (0–1000000): ", 0, 1000000);
        Quantity = Input.ReadInt("Количество (0–1000000): ", 0, 1000000);
        Department = new Department(Input.ReadText("Отдел: "));
    }

    public virtual void RandomInit()
    {
        string[] names = { "Молоко", "Хлеб", "Мяч", "Сыр" };
        string[] departments = { "Продукты", "Игрушки", "Общий" };
        Name = names[Goods.Generator.Next(names.Length)];
        Price = Goods.Generator.Next(10, 1001);
        Quantity = Goods.Generator.Next(1, 21);
        Department = new Department(departments[Goods.Generator.Next(departments.Length)]);
    }

    public int CompareTo(Goods? other) => other == null ? 1 : StringComparer.OrdinalIgnoreCase.Compare(Name, other.Name);
    public virtual object Clone() => new Goods(this);
    public Goods ShallowCopy() => (Goods)MemberwiseClone();

    public override string ToString() => $"{Name}|{Price}|{Quantity}|{Department.Name}";

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;
        Goods other = (Goods)obj;
        return Name == other.Name && Price == other.Price && Quantity == other.Quantity && Department.Equals(other.Department);
    }

    public override int GetHashCode() => (GetType(), Name, Price, Quantity, Department).GetHashCode();
}

