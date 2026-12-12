using System;
namespace Lab10.Library;

public class DairyProduct : Product
{
    private decimal fatPercent;
    public decimal FatPercent
    {
        get => fatPercent;
        set => fatPercent = value >= 0 && value <= 100
            ? value : throw new ArgumentException("Жирность должна быть от 0 до 100 процентов.");
    }

    public DairyProduct() : this("Молоко", 0, 0, new Department("Продукты"), 1, 0) { }
    public DairyProduct(string name, decimal price, int quantity, Department department, int shelfLifeDays, decimal fatPercent)
        : base(name, price, quantity, department, shelfLifeDays) => FatPercent = fatPercent;
    public DairyProduct(DairyProduct other) : this(other.Name, other.Price, other.Quantity, new Department(other.Department), other.ShelfLifeDays, other.FatPercent) { }
    public override string GetDescription() => $"Молочный продукт: {Name}, цена: {Price:F2}, количество: {Quantity}, отдел: {Department.Name}, срок: {ShelfLifeDays} дн., жирность: {FatPercent}%";
    public override void Init()
    {
        base.Init();
        FatPercent = Input.ReadDecimal("Жирность (0–100): ", 0, 100);
    }
    public override void RandomInit()
    {
        base.RandomInit();
        string[] names = { "Молоко", "Кефир", "Сыр" };
        Name = names[Goods.Generator.Next(names.Length)];
        ShelfLifeDays = Goods.Generator.Next(1, 31);
        FatPercent = Goods.Generator.Next(0, 101) / 10m;
    }
    public override object Clone() => new DairyProduct(this);
    public override bool Equals(object? obj) => base.Equals(obj) && FatPercent == ((DairyProduct)obj!).FatPercent;
    public override int GetHashCode() => (base.GetHashCode(), FatPercent).GetHashCode();
}
