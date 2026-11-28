using System;
using System.Collections.Generic;
namespace Lab10.Library;

public static class GoodsQueries
{
    public static int CountByName(Goods[] items, string name)
    {
        int total = 0;
        foreach (Goods item in items)
            if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
                total = checked(total + item.Quantity);
        return total;
    }

    public static decimal SumByName(Goods[] items, string name)
    {
        decimal total = 0;
        foreach (Goods item in items)
            if (string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase))
                total += item.Price * item.Quantity;
        return total;
    }

    public static string[] NamesInDepartment(Goods[] items, string department)
    {
        List<string> names = new List<string>();
        foreach (Goods item in items)
            if (string.Equals(item.Department.Name, department, StringComparison.OrdinalIgnoreCase))
                names.Add(item.Name);
        return names.ToArray();
    }

    public static (Toy? cheapest, Toy? mostExpensive) FindToyPriceLimits(Goods[] items)
    {
        Toy? cheapest = null;
        Toy? mostExpensive = null;
        foreach (Goods item in items)
        {
            Toy? toy = item as Toy;
            if (toy == null) continue;
            if (cheapest == null || toy.Price < cheapest.Price) cheapest = toy;
            if (mostExpensive == null || toy.Price > mostExpensive.Price) mostExpensive = toy;
        }
        return (cheapest, mostExpensive);
    }

    public static int CountDairy(Goods[] items)
    {
        int count = 0;
        foreach (Goods item in items)
            if (item is DairyProduct) count++;
        return count;
    }
}
