using System.Collections;
using Lab10.Library;
using Lab11;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lab11.Tests;

[TestClass]
public class CollectionTests
{
    [TestMethod]
    public void AddAndRemove_ChangesBothCollections()
    {
        CollectionsDemo collection = new CollectionsDemo();
        collection.Add(TestCollections.Generate(1));
        Assert.AreEqual(1, collection.Stack.Count);
        Assert.AreEqual(1, collection.List.Count);

        Assert.IsTrue(collection.Remove("Продукт 1"));
        Assert.AreEqual(0, collection.Stack.Count);
        Assert.AreEqual(0, collection.List.Count);
        Assert.IsFalse(collection.Remove("Неизвестный товар"));
    }

    [TestMethod]
    public void SortAndFind_WorkWithNames()
    {
        CollectionsDemo collection = new CollectionsDemo();
        collection.Add(TestCollections.Generate(2));
        collection.Add(TestCollections.Generate(1));
        collection.Sort();

        Assert.AreEqual("Продукт 1", collection.List[0].Name);
        Goods firstInStack = (Goods)collection.Stack.Peek()!;
        Assert.AreEqual("Продукт 1", firstInStack.Name);
        Assert.IsNotNull(collection.Find("ПРОДУКТ 2"));
        Assert.IsNull(collection.Find("Нет"));
    }

    [TestMethod]
    public void Clone_CreatesIndependentObjects()
    {
        CollectionsDemo collection = new CollectionsDemo();
        collection.Add(TestCollections.Generate(1));
        List<Goods> listCopy = collection.CloneList();
        Stack stackCopy = collection.CloneStack();

        listCopy[0].Department.Name = "Другой отдел";
        Goods stackItem = (Goods)stackCopy.Peek()!;
        stackItem.Name = "Другой товар";
        Assert.AreEqual("Продукты", collection.List[0].Department.Name);
        Goods original = (Goods)collection.Stack.Peek()!;
        Assert.AreEqual("Продукт 1", original.Name);
    }

    [TestMethod]
    public void Search_FindsEqualObjectsInAllCollections()
    {
        TestCollections collection = new TestCollections();
        int[] positions = { 0, 500, 999 };
        foreach (int position in positions)
        {
            Product product = TestCollections.Generate(position);
            bool[] results = collection.Search(product);
            foreach (bool result in results)
                Assert.IsTrue(result);
        }
        bool[] missingResults = collection.Search(TestCollections.Generate(1001));
        foreach (bool result in missingResults)
            Assert.IsFalse(result);
    }

    [TestMethod]
    public void AddAndRemove_UpdatesAllFourCollections()
    {
        TestCollections collection = new TestCollections(0);
        Product item = TestCollections.Generate(5);
        collection.Add(item);
        Assert.AreEqual(1, collection.Products.Count);
        Assert.AreEqual(1, collection.Strings.Count);
        Assert.AreEqual(1, collection.ByGoods.Count);
        Assert.AreEqual(1, collection.ByString.Count);

        Assert.IsTrue(collection.Remove(TestCollections.Generate(5)));
        Assert.AreEqual(0, collection.Products.Count);
        Assert.AreEqual(0, collection.Strings.Count);
        Assert.AreEqual(0, collection.ByGoods.Count);
        Assert.AreEqual(0, collection.ByString.Count);
        Assert.IsFalse(collection.Remove(item));
    }

    [TestMethod]
    public void Add_DuplicateKeyThrowsException()
    {
        TestCollections collection = new TestCollections(1);
        Assert.ThrowsException<ArgumentException>(() => collection.Add(TestCollections.Generate(0)));
        Assert.AreEqual(1, collection.Products.Count);
        Assert.AreEqual(1, collection.Strings.Count);
        Assert.AreEqual(1, collection.ByGoods.Count);
        Assert.AreEqual(1, collection.ByString.Count);
    }

    [TestMethod]
    public void Search_DistinguishesProductFieldsFromBaseKey()
    {
        TestCollections collection = new TestCollections(1);
        Product item = TestCollections.Generate(0);
        item.ShelfLifeDays = 30;
        bool[] found = collection.Search(item);
        Assert.IsFalse(found[0]);
        Assert.IsFalse(found[1]);
        Assert.IsTrue(found[2]);
        Assert.IsTrue(found[3]);
        Assert.IsFalse(found[4]);
        Assert.IsFalse(collection.Remove(item));
    }
}
