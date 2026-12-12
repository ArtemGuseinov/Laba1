using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Lab10.Library;

namespace Lab11;

// Работа со стеком из System.Collections и списком из System.Collections.Generic.
public class CollectionsDemo
{
    public Stack Stack { get; private set; } = new Stack();
    public List<Goods> List { get; private set; } = new List<Goods>();

    public void Add(Goods item)
    {
        Stack.Push(item);
        List.Add((Goods)item.Clone());
    }

    public bool Remove(string name)
    {
        Goods? found = Find(name);
        if (found == null) return false;
        List.Remove(found);

        // В стеке нет удаления по индексу. Переносим элементы во временный стек.
        Stack temp = new Stack();
        bool removed = false;
        while (Stack.Count > 0)
        {
            Goods current = (Goods)Stack.Pop()!;
            if (!removed && current.Equals(found))
                removed = true;
            else
                temp.Push(current);
        }
        while (temp.Count > 0)
            Stack.Push(temp.Pop());
        return true;
    }

    public Stack CloneStack()
    {
        Stack temp = new Stack();
        Stack copy = new Stack();
        foreach (Goods item in Stack)
            temp.Push((Goods)item.Clone());
        while (temp.Count > 0)
            copy.Push(temp.Pop());
        return copy;
    }

    public List<Goods> CloneList()
    {
        List<Goods> copy = new List<Goods>();
        foreach (Goods item in List)
            copy.Add((Goods)item.Clone());
        return copy;
    }

    public void Sort()
    {
        List.Sort(); // Сравнение по названию задано в Goods.CompareTo.
        List<Goods> sorted = new List<Goods>();
        foreach (Goods item in Stack)
            sorted.Add(item);
        sorted.Sort();
        Stack.Clear();
        // Вершина стека должна стать первым элементом при переборе.
        for (int i = sorted.Count - 1; i >= 0; i--)
            Stack.Push(sorted[i]);
    }

    public Goods? Find(string name)
    {
        foreach (Goods item in List)
            if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
                return item;
        return null;
    }

    public Goods? FindInStack(string name)
    {
        foreach (Goods item in Stack)
            if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
                return item;
        return null;
    }
}

// Коллекции для сравнения времени поиска.
public class TestCollections
{
    public LinkedList<Product> Products { get; } = new LinkedList<Product>();
    public LinkedList<string> Strings { get; } = new LinkedList<string>();
    public Dictionary<Goods, Product> ByGoods { get; } = new Dictionary<Goods, Product>();
    public Dictionary<string, Product> ByString { get; } = new Dictionary<string, Product>();

    public static Goods BaseProduct(Product product)
    {
        return product.BaseGoods;
    }

    public static string Key(Goods goods)
    {
        return goods.ToString();
    }

    public static Product Generate(int number)
    {
        return new Product("Продукт " + number, number % 1000, number % 100,
            new Department("Продукты"), number % 365 + 1);
    }

    public TestCollections(int count = 1000)
    {
        if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
        for (int i = 0; i < count; i++)
            Add(Generate(i));
    }

    public void Add(Product product)
    {
        Product copy = new Product(product);
        Goods key = BaseProduct(copy);
        string text = Key(key);
        if (ByGoods.ContainsKey(key) || ByString.ContainsKey(text))
            throw new ArgumentException("Товар с таким ключом уже существует.");

        Products.AddLast(copy);
        Strings.AddLast(copy.ToString());
        ByGoods.Add(key, copy);
        ByString.Add(text, copy);
    }

    public bool Remove(Product product)
    {
        Goods key = BaseProduct(product);
        string text = Key(key);
        if (!ByGoods.TryGetValue(key, out Product? stored) || !stored.Equals(product))
            return false;
        Products.Remove(stored);
        Strings.Remove(stored.ToString());
        ByGoods.Remove(key);
        ByString.Remove(text);
        return true;
    }

    public bool[] Search(Product product)
    {
        Goods key = BaseProduct(product);
        bool[] found = new bool[5];
        found[0] = Products.Contains(product);
        found[1] = Strings.Contains(product.ToString());
        found[2] = ByGoods.ContainsKey(key);
        found[3] = ByString.ContainsKey(key.ToString());
        found[4] = ByGoods.ContainsValue(product);
        return found;
    }

    private static void PrintTime(string name, bool found, Stopwatch stopwatch, int count)
    {
        double nanoseconds = stopwatch.Elapsed.TotalMilliseconds * 1000000 / count;
        Console.WriteLine($"{name}: найден = {found}; {stopwatch.ElapsedTicks} тиков за {count} поисков; {nanoseconds:F1} нс/поиск");
    }

    public void MeasureTime(Product product)
    {
        const int count = 1000;
        Goods key = BaseProduct(product);
        string keyText = key.ToString();
        string productText = product.ToString();
        Stopwatch stopwatch = new Stopwatch();
        bool found = false;

        Products.Contains(product); // Прогрев перед измерением.
        stopwatch.Start();
        for (int i = 0; i < count; i++) found = Products.Contains(product);
        stopwatch.Stop();
        PrintTime("LinkedList<Product>.Contains", found, stopwatch, count);

        Strings.Contains(productText);
        stopwatch.Restart();
        for (int i = 0; i < count; i++) found = Strings.Contains(productText);
        stopwatch.Stop();
        PrintTime("LinkedList<string>.Contains", found, stopwatch, count);

        ByGoods.ContainsKey(key);
        stopwatch.Restart();
        for (int i = 0; i < count; i++) found = ByGoods.ContainsKey(key);
        stopwatch.Stop();
        PrintTime("Dictionary<Goods, Product>.ContainsKey", found, stopwatch, count);

        ByString.ContainsKey(keyText);
        stopwatch.Restart();
        for (int i = 0; i < count; i++) found = ByString.ContainsKey(keyText);
        stopwatch.Stop();
        PrintTime("Dictionary<string, Product>.ContainsKey", found, stopwatch, count);

        ByGoods.ContainsValue(product);
        stopwatch.Restart();
        for (int i = 0; i < count; i++) found = ByGoods.ContainsValue(product);
        stopwatch.Stop();
        PrintTime("Dictionary<Goods, Product>.ContainsValue", found, stopwatch, count);
    }
}

