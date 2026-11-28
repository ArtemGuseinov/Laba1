using System;
using System.IO;
using System.Linq;
using Lab10.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab10.Tests;

[TestClass]
public class GoodsTests
{
    [TestMethod]
    public void Constructors_SaveFieldsAndVirtualDescriptionUsesRealType()
    {
        Goods[] items = { new Goods(), new Product(), new DairyProduct(), new Toy() };
        string[] names = { "Товар", "Продукт", "Молочный продукт", "Игрушка" };
        for (int i = 0; i < items.Length; i++)
            StringAssert.StartsWith(items[i].GetDescription(), names[i]);
        Goods milk = new DairyProduct("Молоко", 75, 4, new Department("Продукты"), 10, 2.5m);
        Assert.AreEqual(75m, milk.Price);
        Assert.AreEqual(2.5m, ((DairyProduct)milk).FatPercent);
    }

    [TestMethod]
    public void Properties_RejectInvalidValues()
    {
        Assert.ThrowsException<ArgumentException>(() => new Goods("", 1, 1, new Department("A")));
        Assert.ThrowsException<ArgumentException>(() => new Goods("A", -1, 1, new Department("A")));
        Assert.ThrowsException<ArgumentException>(() => new Goods("A", 1, -1, new Department("A")));
        Assert.ThrowsException<ArgumentException>(() => new Goods("A", 1, 1, null!));
        Assert.ThrowsException<ArgumentException>(() => new Product("A", 1, 1, new Department("A"), 0));
        Assert.ThrowsException<ArgumentException>(() => new DairyProduct("A", 1, 1, new Department("A"), 2, 101));
        Assert.ThrowsException<ArgumentException>(() => new Toy("A", 1, 1, new Department("A"), 19));
        Assert.ThrowsException<ArgumentException>(() => new Department(" "));
    }

    [TestMethod]
    public void CopyConstructors_AndEquality_IncludeDerivedFields()
    {
        Goods goods = new("Мяч", 20, 4, new Department("Общий"));
        Product product = new("Хлеб", 40, 2, new Department("Продукты"), 3);
        DairyProduct milk = new("Молоко", 70, 2, new Department("Продукты"), 8, 2.5m);
        Toy toy = new("Мяч", 100, 2, new Department("Игрушки"), 3);
        Assert.AreEqual(goods, new Goods(goods));
        Assert.AreEqual(product, new Product(product));
        Assert.AreEqual(milk, new DairyProduct(milk));
        Assert.AreEqual(toy, new Toy(toy));
        Assert.AreEqual(milk.GetHashCode(), new DairyProduct(milk).GetHashCode());
        Assert.AreNotEqual(milk, new DairyProduct("Молоко", 70, 2, new Department("Продукты"), 8, 3m));
        Assert.AreNotEqual(goods, toy);
    }

    [TestMethod]
    public void Queries_CountQuantityAndTotalValue_ByNameIgnoringCase()
    {
        Goods[] items = { new Goods("Мяч", 100, 2, new Department("Общий")), new Toy("МЯЧ", 150, 3, new Department("Игрушки"), 3), new Product("Хлеб", 40, 1, new Department("Продукты"), 2) };
        Assert.AreEqual(5, GoodsQueries.CountByName(items, "мяч"));
        Assert.AreEqual(650m, GoodsQueries.SumByName(items, "мяч"));
        Assert.AreEqual(0, GoodsQueries.CountByName(items, "Нет"));
        Assert.AreEqual(0m, GoodsQueries.SumByName(items, "Нет"));
    }

    [TestMethod]
    public void Queries_FindDepartmentDairyAndToyExtremes()
    {
        Goods[] items = { new Toy("Мяч", 100, 1, new Department("Игрушки"), 3), new Toy("Кукла", 300, 1, new Department("Игрушки"), 5), new DairyProduct("Молоко", 70, 3, new Department("Продукты"), 7, 2.5m), new Product() };
        CollectionAssert.AreEqual(new[] { "Мяч", "Кукла" }, GoodsQueries.NamesInDepartment(items, "игрушки"));
        Assert.AreEqual(1, GoodsQueries.CountDairy(items));
        var (cheapest, expensive) = GoodsQueries.FindToyPriceLimits(items);
        Assert.AreEqual("Мяч", cheapest!.Name);
        Assert.AreEqual("Кукла", expensive!.Name);
    }

    [TestMethod]
    public void EmptyQueries_AndMissingToys_ReturnEmptyResults()
    {
        Goods[] items = Array.Empty<Goods>();
        Assert.AreEqual(0, GoodsQueries.CountByName(items, "Мяч"));
        Assert.AreEqual(0m, GoodsQueries.SumByName(items, "Мяч"));
        Assert.AreEqual(0, GoodsQueries.NamesInDepartment(items, "Игрушки").Length);
        Assert.AreEqual(0, GoodsQueries.CountDairy(items));
        var (cheapest, expensive) = GoodsQueries.FindToyPriceLimits(items);
        Assert.IsNull(cheapest);
        Assert.IsNull(expensive);
    }

    [TestMethod]
    public void SingleToy_IsBothCheapestAndMostExpensive()
    {
        Toy toy = new("Мяч", 0, 1, new Department("Игрушки"), 0);
        var (cheapest, expensive) = GoodsQueries.FindToyPriceLimits(new Goods[] { toy });
        Assert.AreSame(toy, cheapest);
        Assert.AreSame(toy, expensive);
    }

    [TestMethod]
    public void SortingAndBinarySearch_UseMatchingComparers()
    {
        Goods[] items = { new Toy("Мяч", 300, 1, new Department("Игрушки"), 3), new Product("Хлеб", 40, 1, new Department("Продукты"), 2), new Goods("Альбом", 100, 1, new Department("Общий")) };
        Array.Sort(items);
        CollectionAssert.AreEqual(new[] { "Альбом", "Мяч", "Хлеб" }, items.Select(x => x.Name).ToArray());
        Assert.IsTrue(Array.BinarySearch(items, new Goods("мяч", 0, 0, new Department("Поиск"))) >= 0);
        Assert.IsTrue(Array.BinarySearch(items, new Goods("Яблоко", 0, 0, new Department("Поиск"))) < 0);
        PriceComparer comparer = new();
        Array.Sort(items, comparer);
        Assert.IsTrue(Array.BinarySearch(items, new Goods("Поиск", 100, 0, new Department("Поиск")), comparer) >= 0);
        Assert.IsTrue(Array.BinarySearch(items, new Goods("Поиск", 99, 0, new Department("Поиск")), comparer) < 0);
    }

    [TestMethod]
    public void CloneAndShallowCopy_DifferInDepartmentReference()
    {
        Goods original = new DairyProduct("Молоко", 70, 2, new Department("Продукты"), 8, 2.5m);
        Goods shallow = original.ShallowCopy();
        Goods deep = (Goods)original.Clone();
        Assert.AreSame(original.Department, shallow.Department);
        Assert.AreNotSame(original.Department, deep.Department);
        shallow.Department.Name = "Новый отдел";
        Assert.AreEqual("Новый отдел", original.Department.Name);
        Assert.AreEqual("Продукты", deep.Department.Name);
        Assert.IsInstanceOfType(deep, typeof(DairyProduct));
        Assert.IsInstanceOfType(new Toy().Clone(), typeof(Toy));
        Assert.IsInstanceOfType(new Product().Clone(), typeof(Product));
    }

    [TestMethod]
    public void RandomInit_InitializesEveryClassThroughInterface()
    {
        IInit[] items = { new Goods(), new Product(), new DairyProduct(), new Toy(), new Customer() };
        foreach (IInit item in items) item.RandomInit();
        foreach (Goods item in items.OfType<Goods>())
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(item.Name));
            Assert.IsTrue(item.Price >= 0 && item.Quantity >= 0);
        }
        Assert.IsTrue(((Product)items[1]).ShelfLifeDays > 0);
        Assert.IsTrue(((DairyProduct)items[2]).FatPercent <= 100);
        Assert.IsFalse(string.IsNullOrWhiteSpace(((Customer)items[4]).Name));
    }

    [TestMethod]
    public void Init_ReadsValuesAndRepeatsInvalidInput()
    {
        TextReader previous = Console.In;
        try
        {
            Console.SetIn(new StringReader("Молоко\n-1\n75\n4\nПродукты\n7\n2,5\n"));
            System.Globalization.CultureInfo oldCulture = System.Globalization.CultureInfo.CurrentCulture;
            try
            {
                System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("ru-RU");
                DairyProduct milk = new();
                milk.Init();
                Assert.AreEqual(75m, milk.Price);
                Assert.AreEqual(2.5m, milk.FatPercent);
                Assert.AreEqual("Продукты", milk.Department.Name);
            }
            finally { System.Globalization.CultureInfo.CurrentCulture = oldCulture; }
            Console.SetIn(new StringReader("Мария\n"));
            Customer customer = new();
            customer.Init();
            Assert.AreEqual("Мария", customer.Name);
        }
        finally { Console.SetIn(previous); }
    }
}
