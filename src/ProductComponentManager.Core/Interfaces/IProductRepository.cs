using ProductComponentManager.Core.Models;

namespace ProductComponentManager.Core.Interfaces;

public interface IProductRepository
{
    Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetAllProductsWithComponentsAsync(CancellationToken cancellationToken = default);
    Task<Product?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);
    Task<int> AddProductAsync(Product product, CancellationToken cancellationToken = default);
    Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default);
    Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
    Task<int> AddComponentAsync(ComponentItem component, CancellationToken cancellationToken = default);
    Task UpdateComponentAsync(ComponentItem component, CancellationToken cancellationToken = default);
    Task DeleteComponentAsync(int componentId, CancellationToken cancellationToken = default);
}
