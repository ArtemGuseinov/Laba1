using System;
namespace Lab10.Library;

public class Product : Goods
{
    private int shelfLifeDays;
    public int ShelfLifeDays
    {
        get => shelfLifeDays;
        set => shelfLifeDays = value >= 1 && value <= 3650
            ? value : throw new ArgumentException("Срок годности должен быть от 1 до 3650 дней.");
    }

    public Product() : this("Продукт", 0, 0, new Department("Продукты"), 1) { }
    public Product(string name, decimal price, int quantity, Department department, int shelfLifeDays)
        : base(name, price, quantity, department) => ShelfLifeDays = shelfLifeDays;
    public Product(Product other) : this(other.Name, other.Price, other.Quantity, new Department(other.Department), other.ShelfLifeDays) { }
    public override string GetDescription() => $"Продукт: {Name}, цена: {Price:F2}, количество: {Quantity}, отдел: {Department.Name}, срок: {ShelfLifeDays} дн.";
    public override void Init()
    {
        base.Init();
        ShelfLifeDays = Input.ReadInt("Срок годности в днях: ", 1, 3650);
    }
    public override void RandomInit()
    {
        base.RandomInit();
        string[] names = { "Хлеб", "Крупа", "Печенье" };
        Name = names[Goods.Generator.Next(names.Length)];
        Department = new Department("Продукты");
        ShelfLifeDays = Goods.Generator.Next(1, 181);
    }
    public Goods BaseGoods => new Goods(Name, Price, Quantity, new Department(Department));
    public override string ToString() => $"{base.ToString()}|{ShelfLifeDays}";
    public override object Clone() => new Product(this);
    public override bool Equals(object? obj) => base.Equals(obj) && ShelfLifeDays == ((Product)obj!).ShelfLifeDays;
    public override int GetHashCode() => (base.GetHashCode(), ShelfLifeDays).GetHashCode();
}

