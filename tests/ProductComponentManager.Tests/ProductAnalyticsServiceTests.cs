using ProductComponentManager.Core.Models;
using ProductComponentManager.Core.Services;
using Xunit;

namespace ProductComponentManager.Tests;

public class ProductAnalyticsServiceTests
{
    private readonly ProductAnalyticsService _service = new();

    private static List<Product> CreateSampleProducts()
    {
        var p1 = new Product { ProductId = 1, ProductCode = "MD-1001", ProductName = "Patient Monitor", IsActive = true };
        p1.Components.Add(new ComponentItem { ComponentCode = "C1", ComponentName = "Display", Quantity = 1, UnitCost = 150.00m });
        p1.Components.Add(new ComponentItem { ComponentCode = "C2", ComponentName = "Battery", Quantity = 2, UnitCost = 45.00m });

        var p2 = new Product { ProductId = 2, ProductCode = "MD-1002", ProductName = "Infusion Pump", IsActive = true };
        p2.Components.Add(new ComponentItem { ComponentCode = "C3", ComponentName = "Motor", Quantity = 2, UnitCost = 80.00m });

        var p3 = new Product { ProductId = 3, ProductCode = "MD-0901", ProductName = "Legacy Ventilator", IsActive = false };
        p3.Components.Add(new ComponentItem { ComponentCode = "C4", ComponentName = "Valve", Quantity = 3, UnitCost = 100.00m });

        return new List<Product> { p1, p2, p3 };
    }

    [Fact]
    public void CalculateProductTotalCost_SumsQuantityTimesUnitCost()
    {
        var products = CreateSampleProducts();
        var total = _service.CalculateProductTotalCost(products[0]);
        Assert.Equal(240.00m, total);
    }

    [Fact]
    public void CalculatePortfolioTotalCost_SumsAllProducts()
    {
        var products = CreateSampleProducts();
        var total = _service.CalculatePortfolioTotalCost(products);
        Assert.Equal(700.00m, total);
    }

    [Fact]
    public void SearchAndFilterProducts_ByCodeAndActiveStatus_ReturnsMatchingOnly()
    {
        var products = CreateSampleProducts();
        var results = _service.SearchAndFilterProducts(products, "1002", ProductStatusFilter.Active);
        Assert.Single(results);
        Assert.Equal("Infusion Pump", results[0].ProductName);
    }

    [Fact]
    public void SearchAndFilterProducts_InactiveFilter_ReturnsInactiveOnly()
    {
        var products = CreateSampleProducts();
        var results = _service.SearchAndFilterProducts(products, null, ProductStatusFilter.Inactive);
        Assert.Single(results);
        Assert.Equal("MD-0901", results[0].ProductCode);
    }

    [Fact]
    public void SearchAndFilterProducts_SortByTotalCostDescending_OrdersCorrectly()
    {
        var products = CreateSampleProducts();
        var results = _service.SearchAndFilterProducts(
            products, null, ProductStatusFilter.All, ProductSortField.TotalCost, ascending: false);

        Assert.Equal(3, results.Count);
        Assert.Equal("MD-0901", results[0].ProductCode); // 300
        Assert.Equal("MD-1001", results[1].ProductCode); // 240
        Assert.Equal("MD-1002", results[2].ProductCode); // 160
    }
}
