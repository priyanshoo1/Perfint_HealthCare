using ProductComponentManager.Core.Interfaces;
using ProductComponentManager.Core.Models;

namespace ProductComponentManager.Tests.Mocks;

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();
    private int _nextProductId = 1;
    private int _nextComponentId = 1;

    public bool SimulateFailure { get; set; }

    public Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(!SimulateFailure);

    public Task<IReadOnlyList<Product>> GetAllProductsWithComponentsAsync(CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        return Task.FromResult<IReadOnlyList<Product>>(_products.Select(p => p.Clone()).ToList());
    }

    public Task<Product?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        return Task.FromResult(_products.FirstOrDefault(p => p.ProductId == productId)?.Clone());
    }

    public Task<int> AddProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        var copy = product.Clone();
        copy.ProductId = _nextProductId++;
        _products.Add(copy);
        product.ProductId = copy.ProductId;
        return Task.FromResult(copy.ProductId);
    }

    public Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        var existing = _products.FirstOrDefault(p => p.ProductId == product.ProductId)
            ?? throw new KeyNotFoundException("Product not found.");
        existing.ProductCode = product.ProductCode;
        existing.ProductName = product.ProductName;
        existing.Category = product.Category;
        existing.Description = product.Description;
        existing.IsActive = product.IsActive;
        return Task.CompletedTask;
    }

    public Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        _products.RemoveAll(p => p.ProductId == productId);
        return Task.CompletedTask;
    }

    public Task<int> AddComponentAsync(ComponentItem component, CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        var parent = _products.FirstOrDefault(p => p.ProductId == component.ProductId)
            ?? throw new KeyNotFoundException("Parent product not found.");
        var copy = component.Clone();
        copy.ComponentId = _nextComponentId++;
        parent.Components.Add(copy);
        component.ComponentId = copy.ComponentId;
        return Task.FromResult(copy.ComponentId);
    }

    public Task UpdateComponentAsync(ComponentItem component, CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        var parent = _products.FirstOrDefault(p => p.ProductId == component.ProductId)
            ?? throw new KeyNotFoundException("Parent product not found.");
        var existing = parent.Components.FirstOrDefault(c => c.ComponentId == component.ComponentId)
            ?? throw new KeyNotFoundException("Component not found.");
        existing.ComponentCode = component.ComponentCode;
        existing.ComponentName = component.ComponentName;
        existing.Specification = component.Specification;
        existing.Quantity = component.Quantity;
        existing.UnitCost = component.UnitCost;
        return Task.CompletedTask;
    }

    public Task DeleteComponentAsync(int componentId, CancellationToken cancellationToken = default)
    {
        if (SimulateFailure) throw new InvalidOperationException("Simulated SQL Server connection failure.");
        foreach (var p in _products)
        {
            var item = p.Components.FirstOrDefault(c => c.ComponentId == componentId);
            if (item != null)
            {
                p.Components.Remove(item);
                break;
            }
        }
        return Task.CompletedTask;
    }
}
