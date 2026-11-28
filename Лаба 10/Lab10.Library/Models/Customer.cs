using System;
namespace Lab10.Library;

// Покупатель не относится к иерархии товаров, но реализует тот же интерфейс.
public class Customer : IInit
{
    public string Name { get; private set; } = "Покупатель";
    public void Init() => Name = Input.ReadText("Имя покупателя: ");
    public void RandomInit()
    {
        string[] names = { "Анна", "Иван", "Мария" };
        Name = names[Goods.Generator.Next(names.Length)];
    }
    public override string ToString() => $"Покупатель: {Name}";
}
