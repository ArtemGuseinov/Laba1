using System;
using System.IO;
using Lab10.Library;

namespace Lab10.App;

public class Program
{
    public static void Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        try
        {
            Run();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    private static void Run()
    {
        Goods[] items = { new Goods(), new Product(), new DairyProduct(), new Toy(), new Toy(), new DairyProduct() };
        foreach (Goods item in items)
            item.RandomInit();

        while (true)
        {
            Console.WriteLine("\nЛабораторная работа №10. Вариант 7");
            Console.WriteLine("1. Обычный и виртуальный вывод товаров");
            Console.WriteLine("2. Запросы к товарам");
            Console.WriteLine("3. Сортировка и бинарный поиск");
            Console.WriteLine("4. Интерфейс IInit");
            Console.WriteLine("5. Клонирование и поверхностная копия");
            Console.WriteLine("0. Выход");
            int choice = Input.ReadInt("Выберите пункт: ", 0, 5);
            if (choice == 0) return;
            if (choice == 1) ShowGoods(items);
            if (choice == 2) ShowQueries(items);
            if (choice == 3) ShowSorting(items);
            if (choice == 4) ShowInitialization();
            if (choice == 5) ShowCopies(items);
        }
    }

    private static void ShowGoods(Goods[] items)
    {
        Console.WriteLine("Обычный метод — только поля товара:");
        foreach (Goods item in items) item.ShowBase();
        Console.WriteLine("Виртуальный метод — данные конкретного типа:");
        foreach (Goods item in items) item.Show();
    }

    private static void ShowQueries(Goods[] items)
    {
        Console.WriteLine("Исходные товары:");
        foreach (Goods item in items) item.Show();
        string name = Input.ReadText("Название товара: ");
        string department = Input.ReadText("Название отдела: ");
        Console.WriteLine($"Количество товара «{name}»: {GoodsQueries.CountByName(items, name)}");
        Console.WriteLine($"Общая стоимость товара «{name}»: {GoodsQueries.SumByName(items, name):F2} руб.");
        string[] names = GoodsQueries.NamesInDepartment(items, department);
        Console.WriteLine(names.Length == 0 ? "Товаров в таком отделе нет." : $"Товары отдела «{department}»: {string.Join(", ", names)}");
        Console.WriteLine($"Объектов молочных продуктов: {GoodsQueries.CountDairy(items)}");
        var (cheapest, mostExpensive) = GoodsQueries.FindToyPriceLimits(items);
        if (cheapest == null || mostExpensive == null)
            Console.WriteLine("Игрушек нет.");
        else
        {
            Console.WriteLine($"Самая дешёвая игрушка: {cheapest.Name}, {cheapest.Price:F2} руб.");
            Console.WriteLine($"Самая дорогая игрушка: {mostExpensive.Name}, {mostExpensive.Price:F2} руб.");
        }
    }

    private static void ShowSorting(Goods[] items)
    {
        Goods[] sorted = (Goods[])items.Clone();
        Array.Sort(sorted);
        Console.WriteLine("Сортировка по названию (IComparable):");
        foreach (Goods item in sorted) item.Show();
        string name = Input.ReadText("Название для бинарного поиска: ");
        Goods nameKey = new Goods(name, 0, 0, new Department("Поиск"));
        int index = Array.BinarySearch(sorted, nameKey);
        Console.WriteLine(index >= 0 ? $"Найдено: {sorted[index].GetDescription()}" : "Товар не найден.");

        PriceComparer comparer = new PriceComparer();
        Array.Sort(sorted, comparer);
        Console.WriteLine("Сортировка по цене (IComparer):");
        foreach (Goods item in sorted) item.Show();
        decimal price = Input.ReadDecimal("Цена для бинарного поиска: ", 0, 1000000);
        Goods priceKey = new Goods("Поиск", price, 0, new Department("Поиск"));
        index = Array.BinarySearch(sorted, priceKey, comparer);
        Console.WriteLine(index >= 0 ? $"Найдено: {sorted[index].GetDescription()}" : "Товар с такой ценой не найден.");
    }

    private static void ShowInitialization()
    {
        IInit[] objects = { new Goods(), new Product(), new DairyProduct(), new Toy(), new Customer() };
        Console.WriteLine("Случайное заполнение:");
        foreach (IInit item in objects)
        {
            item.RandomInit();
            PrintItem(item);
        }
        Console.WriteLine("Ручное заполнение: 1 — товар, 2 — продукт, 3 — молочный продукт, 4 — игрушка, 5 — покупатель.");
        int choice = Input.ReadInt("Выберите объект: ", 1, objects.Length);
        objects[choice - 1].Init();
        PrintItem(objects[choice - 1]);
    }

    private static void PrintItem(IInit item)
    {
        if (item is Goods goods) goods.Show();
        else Console.WriteLine(item);
    }

    private static void ShowCopies(Goods[] items)
    {
        Goods original = items[0];
        Goods shallow = original.ShallowCopy();
        Goods deep = (Goods)original.Clone();
        Console.WriteLine("До изменения:");
        original.Show();
        shallow.Show();
        deep.Show();
        string oldName = original.Department.Name;
        shallow.Department.Name = oldName + " (изменён)";
        Console.WriteLine("После изменения отдела через поверхностную копию:");
        Console.WriteLine($"Исходный товар: {original.Department.Name}");
        Console.WriteLine($"Поверхностная копия: {shallow.Department.Name}");
        Console.WriteLine($"Глубокая копия: {deep.Department.Name}");
        original.Department.Name = oldName;
    }
}
