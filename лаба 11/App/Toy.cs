using System;
namespace Lab10.Library;

public class Toy : Goods
{
    private int minimumAge;
    public int MinimumAge
    {
        get => minimumAge;
        set => minimumAge = value >= 0 && value <= 18
            ? value : throw new ArgumentException("Возраст должен быть от 0 до 18 лет.");
    }

    public Toy() : this("Игрушка", 0, 0, new Department("Игрушки"), 0) { }
    public Toy(string name, decimal price, int quantity, Department department, int minimumAge)
        : base(name, price, quantity, department) => MinimumAge = minimumAge;
    public Toy(Toy other) : this(other.Name, other.Price, other.Quantity, new Department(other.Department), other.MinimumAge) { }
    public override string GetDescription() => $"Игрушка: {Name}, цена: {Price:F2}, количество: {Quantity}, отдел: {Department.Name}, возраст: {MinimumAge}+";
    public override void Init()
    {
        base.Init();
        MinimumAge = Input.ReadInt("Минимальный возраст: ", 0, 18);
    }
    public override void RandomInit()
    {
        base.RandomInit();
        string[] names = { "Мяч", "Кукла", "Машинка" };
        Name = names[Goods.Generator.Next(names.Length)];
        Department = new Department("Игрушки");
        MinimumAge = Goods.Generator.Next(0, 13);
    }
    public override object Clone() => new Toy(this);
    public override bool Equals(object? obj) => base.Equals(obj) && MinimumAge == ((Toy)obj!).MinimumAge;
    public override int GetHashCode() => (base.GetHashCode(), MinimumAge).GetHashCode();
}
