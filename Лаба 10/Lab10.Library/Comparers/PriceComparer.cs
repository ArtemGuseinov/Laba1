using System.Collections.Generic;
namespace Lab10.Library;

public class PriceComparer : IComparer<Goods>
{
    public int Compare(Goods? first, Goods? second)
    {
        if (ReferenceEquals(first, second)) return 0;
        if (first == null) return -1;
        if (second == null) return 1;
        return first.Price.CompareTo(second.Price);
    }
}
