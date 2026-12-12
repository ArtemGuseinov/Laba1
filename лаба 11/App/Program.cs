using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Lab10.Library;
using Lab11;

namespace Lab11;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CollectionsDemo collections = new CollectionsDemo();
        collections.Add(new Product("Хлеб", 50, 5, new Department("Продукты"), 4));
        collections.Add(new DairyProduct("Молоко", 90, 8, new Department("Продукты"), 7, 3.2m));
        collections.Add(new Toy("Мяч", 500, 3, new Department("Игрушки"), 3));

        try
        {
            RunMenu(collections);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Ввод завершён.");
        }
    }

    private static void RunMenu(CollectionsDemo collections)
    {
        while (true)
        {
            Console.WriteLine("\nПрактическая работа № 11. Вариант 7");
            Console.WriteLine("1. Вывести стек и список");
            Console.WriteLine("2. Добавить товар");
            Console.WriteLine("3. Удалить товар по названию");
            Console.WriteLine("4. Выполнить три запроса");
            Console.WriteLine("5. Клонировать коллекции");
            Console.WriteLine("6. Отсортировать коллекции");
            Console.WriteLine("7. Найти товар по названию");
            Console.WriteLine("8. Сравнить время поиска");
            Console.WriteLine("0. Выход");
            int choice = Input.ReadInt("Ваш выбор: ", 0, 8);
            if (choice == 0) break;

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Стек:");
                    ShowItems(collections.Stack);
                    Console.WriteLine("Список:");
                    ShowItems(collections.List);
                    break;
                case 2:
                    AddItem(collections);
                    break;
                case 3:
                    string name = Input.ReadText("Название товара: ");
                    Console.WriteLine(collections.Remove(name) ? "Товар удалён." : "Товар не найден.");
                    break;
                case 4:
                    Console.WriteLine("Запросы к стеку:");
                    ShowQueries(collections.Stack);
                    Console.WriteLine("Запросы к списку:");
                    ShowQueries(collections.List);
                    break;
                case 5:
                    Stack stackCopy = collections.CloneStack();
                    List<Goods> listCopy = collections.CloneList();
                    Console.WriteLine($"Созданы глубокие копии: стек — {stackCopy.Count}, список — {listCopy.Count} элементов.");
                    break;
                case 6:
                    collections.Sort();
                    Console.WriteLine("Коллекции отсортированы по названию.");
                    break;
                case 7:
                    string searchName = Input.ReadText("Название товара: ");
                    Console.WriteLine("В стеке:");
                    ShowFound(collections.FindInStack(searchName));
                    Console.WriteLine("В списке:");
                    ShowFound(collections.Find(searchName));
                    break;
                case 8:
                    CompareSearch();
                    break;
            }
        }
    }

    private static void ShowItems(IEnumerable items)
    {
        foreach (Goods item in items)
            item.Show();
    }

    private static void AddItem(CollectionsDemo collections)
    {
        Console.WriteLine("1 — товар, 2 — продукт, 3 — молочный продукт, 4 — игрушка");
        int type = Input.ReadInt("Вид товара: ", 1, 4);
        Goods item;
        switch (type)
        {
            case 2: item = new Product(); break;
            case 3: item = new DairyProduct(); break;
            case 4: item = new Toy(); break;
            default: item = new Goods(); break;
        }
        item.Init();
        collections.Add(item);
        Console.WriteLine("Товар добавлен в обе коллекции.");
    }

    private static void ShowQueries(IEnumerable items)
    {
        int toyCount = 0;
        decimal total = 0;
        Console.WriteLine("Молочные продукты:");
        foreach (Goods item in items)
        {
            if (item is Toy) toyCount++;
            if (item is DairyProduct) item.Show();
            total += item.Price * item.Quantity;
        }
        Console.WriteLine("Количество игрушек: " + toyCount);
        Console.WriteLine($"Общая стоимость товаров: {total:F2}");
    }

    private static void ShowFound(Goods? item)
    {
        if (item == null) Console.WriteLine("Не найдено.");
        else item.Show();
    }

    private static void CompareSearch()
    {
        TestCollections collections = new TestCollections(1000);
        int[] numbers = { 0, 500, 999, 1001 };
        string[] names = { "Первый", "Средний", "Последний", "Отсутствующий" };
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.WriteLine("\n" + names[i] + " элемент:");
            // Создаём новый объект с тем же содержимым, не используя исходную ссылку.
            Product product = TestCollections.Generate(numbers[i]);
            collections.MeasureTime(product);
        }
    }
}
