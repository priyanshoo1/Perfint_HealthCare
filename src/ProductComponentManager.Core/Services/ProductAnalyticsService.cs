using ProductComponentManager.Core.Models;

namespace ProductComponentManager.Core.Services;

public enum ProductStatusFilter
{
    All,
    Active,
    Inactive
}

public enum ProductSortField
{
    ProductCode,
    ProductName,
    TotalCost,
    ComponentCount
}

/// <summary>
/// Provides LINQ-based searching, filtering, sorting, and cost aggregation for products and components.
/// </summary>
public class ProductAnalyticsService
{
    public IReadOnlyList<Product> SearchAndFilterProducts(
        IEnumerable<Product> products,
        string? searchText,
        ProductStatusFilter statusFilter,
        ProductSortField sortField = ProductSortField.ProductCode,
        bool ascending = true)
    {
        if (products == null) throw new ArgumentNullException(nameof(products));

        IEnumerable<Product> query = products;

        // Status filtering via LINQ
        query = statusFilter switch
        {
            ProductStatusFilter.Active => query.Where(p => p.IsActive),
            ProductStatusFilter.Inactive => query.Where(p => !p.IsActive),
            _ => query
        };

        // Search by product code or product name via LINQ
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim();
            query = query.Where(p =>
                (!string.IsNullOrEmpty(p.ProductCode) && p.ProductCode.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(p.ProductName) && p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase)));
        }

        // Sorting via LINQ
        query = (sortField, ascending) switch
        {
            (ProductSortField.ProductCode, true) => query.OrderBy(p => p.ProductCode, StringComparer.OrdinalIgnoreCase),
            (ProductSortField.ProductCode, false) => query.OrderByDescending(p => p.ProductCode, StringComparer.OrdinalIgnoreCase),
            (ProductSortField.ProductName, true) => query.OrderBy(p => p.ProductName, StringComparer.OrdinalIgnoreCase),
            (ProductSortField.ProductName, false) => query.OrderByDescending(p => p.ProductName, StringComparer.OrdinalIgnoreCase),
            (ProductSortField.TotalCost, true) => query.OrderBy(p => p.TotalComponentCost),
            (ProductSortField.TotalCost, false) => query.OrderByDescending(p => p.TotalComponentCost),
            (ProductSortField.ComponentCount, true) => query.OrderBy(p => p.ComponentCount),
            (ProductSortField.ComponentCount, false) => query.OrderByDescending(p => p.ComponentCount),
            _ => query.OrderBy(p => p.ProductCode, StringComparer.OrdinalIgnoreCase)
        };

        return query.ToList();
    }

    public decimal CalculateProductTotalCost(Product? product)
    {
        if (product == null || product.Components.Count == 0)
            return 0m;

        return product.Components.Sum(c => c.Quantity * c.UnitCost);
    }

    public decimal CalculatePortfolioTotalCost(IEnumerable<Product>? products)
    {
        if (products == null)
            return 0m;

        return products.Sum(p => CalculateProductTotalCost(p));
    }

    public IReadOnlyList<(string ComponentName, decimal TotalCost)> GetTopCostComponents(Product product, int count = 5)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));

        return product.Components
            .OrderByDescending(c => c.TotalCost)
            .Take(count)
            .Select(c => (c.ComponentName, c.TotalCost))
            .ToList();
    }
}
