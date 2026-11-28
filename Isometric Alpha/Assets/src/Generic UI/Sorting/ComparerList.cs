using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public interface ISortable : IDescribable
{
    public int quantity { get; }

    public int worth { get; }

    public string type { get; }

    public string subtype { get; }

    public int level { get; }

    public int number { get; }
}

public enum SortBy { Name = 1, Quantity = 2, Worth = 3, Type = 4, Level = 5, Number = 6, Eligibility = 7}

public static class ComparerList
{ 

    public static IComparer<ISortable> getComparer(SortBy sortBy)
    {
        switch (sortBy)
        {
            case SortBy.Name:
                return new NameComparer();
            case SortBy.Quantity:
                return new QuantityComparer();
            case SortBy.Worth:
                return new WorthComparer();
            case SortBy.Type:
                return new TypeComparer();
            case SortBy.Level:
                return new LevelComparer();
            case SortBy.Number:
                return new NumberComparer();
            case SortBy.Eligibility:
                return new EligibilityComparer();
            default:
                throw new IOException("Unimplemented SortBy: " + sortBy.ToString());
        }
    }

}


public class NameComparer : IComparer<ISortable>
{
    public int Compare(ISortable x, ISortable y)
    {
        return x.displayName.CompareTo(y.displayName);
    }
}

public class QuantityComparer : IComparer<ISortable>
{
    public int Compare(ISortable x, ISortable y)
    {
        int comparisonInt = x.quantity - y.quantity;

        if (comparisonInt != 0)
        {
            return comparisonInt;
        }
        else
        {
            return x.displayName.CompareTo(y.displayName);
        }
    }
}

public class WorthComparer : IComparer<ISortable>
{
    public int Compare(ISortable x, ISortable y)
    {
        int comparisonInt = x.worth - y.worth;

        if (comparisonInt != 0)
        {
            return comparisonInt;
        }
        else
        {
            return x.displayName.CompareTo(y.displayName);
        }
    }
}

public class TypeComparer : IComparer<ISortable>
{
    public int Compare(ISortable x, ISortable y)
    {
        int comparisonInt = x.type.CompareTo(y.type);

        if (comparisonInt != 0)
        {
            return comparisonInt;
        }
        else
        {
            comparisonInt = x.subtype.CompareTo(y.subtype);

            if (comparisonInt != 0)
            {
                return comparisonInt;
            } else
            {
                return x.displayName.CompareTo(y.displayName);
            }
        }
    }
}

public class LevelComparer : IComparer<ISortable>
{
    public int Compare(ISortable x, ISortable y)
    {
        int comparisonInt = x.level - y.level;

        if (comparisonInt != 0)
        {
            return comparisonInt;
        }
        else
        {
            return x.displayName.CompareTo(y.displayName);
        }
    }
}

public class NumberComparer : IComparer<ISortable> //NumberComparer is set to compare in descending order, so the largest/latest numbers are displayed first
{
    public int Compare(ISortable x, ISortable y)
    {
        int comparisonInt =  y.number - x.number; //y and x are flipped

        if (comparisonInt != 0)
        {
            return comparisonInt;
        }
        else
        {
            return x.displayName.CompareTo(y.displayName);
        }
    }
}

public class EligibilityComparer : IComparer<IDescribable> //EligibilityComparer is set to compare so that eligible items are sorted first
{
    public int Compare(IDescribable x, IDescribable y)
    {
        if (!x.ineligible() && y.ineligible())
        {
            return 1;
        } else if(x.ineligible() && !y.ineligible())
        {
            return -1;
        }
        else
        {
            return x.displayName.CompareTo(y.displayName);
        }
    }
}

