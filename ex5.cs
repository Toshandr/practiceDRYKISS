using System;
using System.Collections.Generic;
using System.Linq;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public int Stock { get; set; }
}

// Критерии фильтрации
public class FilterCriteria
{
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string Category { get; set; }
    public int? MinStock { get; set; }
}

// Критерии сортировки
public enum SortBy
{
    None,
    NameAsc,
    PriceAsc,
    PriceDesc
}

// Упрощённый фильтр с использованием DRY
public class ProductFilter
{
    public IEnumerable<Product> Filter(
        IEnumerable<Product> products,
        FilterCriteria criteria = null,
        SortBy sortBy = SortBy.None)
    {
        var result = products;

        if (criteria != null)
        {
            result = ApplyFilters(result, criteria);
        }

        result = ApplySort(result, sortBy);

        return result;
    }

    private IEnumerable<Product> ApplyFilters(IEnumerable<Product> products, FilterCriteria criteria)
    {
        var result = products;

        if (criteria.MinPrice.HasValue)
            result = result.Where(p => p.Price >= criteria.MinPrice.Value);

        if (criteria.MaxPrice.HasValue)
            result = result.Where(p => p.Price <= criteria.MaxPrice.Value);

        if (!string.IsNullOrEmpty(criteria.Category))
            result = result.Where(p => p.Category == criteria.Category);

        if (criteria.MinStock.HasValue)
            result = result.Where(p => p.Stock >= criteria.MinStock.Value);

        return result;
    }

    private IEnumerable<Product> ApplySort(IEnumerable<Product> products, SortBy sortBy)
    {
        return sortBy switch
        {
            SortBy.NameAsc => products.OrderBy(p => p.Name),
            SortBy.PriceAsc => products.OrderBy(p => p.Price),
            SortBy.PriceDesc => products.OrderByDescending(p => p.Price),
            _ => products
        };
    }
}

