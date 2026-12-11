using Microsoft.Data.SqlClient;
using ProductComponentManager.Core.Interfaces;
using ProductComponentManager.Core.Models;

namespace ProductComponentManager.Data;

/// <summary>
/// SQL Server 2022 repository implementing parameterized CRUD operations for Products and Components.
/// </summary>
public class SqlProductRepository : IProductRepository
{
    private readonly string _connectionString;
    private readonly ILoggerService _logger;

    public SqlProductRepository(string connectionString, ILoggerService logger)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("SQL Server connection string cannot be empty.", nameof(connectionString));

        _connectionString = connectionString;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError("Database connection test failed.", ex);
            return false;
        }
    }

    public async Task<IReadOnlyList<Product>> GetAllProductsWithComponentsAsync(CancellationToken cancellationToken = default)
    {
        var productsById = new Dictionary<int, Product>();

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);

            const string productSql = @"
                SELECT ProductId, ProductCode, ProductName, Category, Description, IsActive, CreatedAt, UpdatedAt
                FROM dbo.Products
                ORDER BY ProductCode;";

            await using (var cmd = new SqlCommand(productSql, conn))
            await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    var product = new Product
                    {
                        ProductId = reader.GetInt32(0),
                        ProductCode = reader.GetString(1),
                        ProductName = reader.GetString(2),
                        Category = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                        Description = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        IsActive = reader.GetBoolean(5),
                        CreatedAt = reader.GetDateTime(6),
                        UpdatedAt = reader.GetDateTime(7)
                    };
                    productsById[product.ProductId] = product;
                }
            }

            const string componentSql = @"
                SELECT ComponentId, ProductId, ComponentCode, ComponentName, Specification, Quantity, UnitCost, UpdatedAt
                FROM dbo.Components
                ORDER BY ComponentCode;";

            await using (var cmd = new SqlCommand(componentSql, conn))
            await using (var reader = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    var productId = reader.GetInt32(1);
                    if (productsById.TryGetValue(productId, out var parent))
                    {
                        parent.Components.Add(new ComponentItem
                        {
                            ComponentId = reader.GetInt32(0),
                            ProductId = productId,
                            ComponentCode = reader.GetString(2),
                            ComponentName = reader.GetString(3),
                            Specification = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                            Quantity = reader.GetInt32(5),
                            UnitCost = reader.GetDecimal(6),
                            UpdatedAt = reader.GetDateTime(7)
                        });
                    }
                }
            }

            _logger.LogInfo($"Loaded {productsById.Count} products from SQL Server.");
            return productsById.Values.ToList();
        }
        catch (SqlException ex)
        {
            _logger.LogError("SQL Server error while loading products and components.", ex);
            throw;
        }
    }

    public async Task<Product?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        var all = await GetAllProductsWithComponentsAsync(cancellationToken);
        return all.FirstOrDefault(p => p.ProductId == productId);
    }

    public async Task<int> AddProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        const string sql = @"
            INSERT INTO dbo.Products (ProductCode, ProductName, Category, Description, IsActive, CreatedAt, UpdatedAt)
            OUTPUT INSERTED.ProductId
            VALUES (@ProductCode, @ProductName, @Category, @Description, @IsActive, SYSUTCDATETIME(), SYSUTCDATETIME());";

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode.Trim());
            cmd.Parameters.AddWithValue("@ProductName", product.ProductName.Trim());
            cmd.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(product.Category) ? DBNull.Value : product.Category.Trim());
            cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(product.Description) ? DBNull.Value : product.Description.Trim());
            cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

            var newId = (int)(await cmd.ExecuteScalarAsync(cancellationToken) ?? 0);
            product.ProductId = newId;
            _logger.LogInfo($"Added product '{product.ProductCode}' (ID: {newId}).");
            return newId;
        }
        catch (SqlException ex)
        {
            _logger.LogError($"Failed to add product '{product.ProductCode}'.", ex);
            throw;
        }
    }

    public async Task UpdateProductAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        const string sql = @"
            UPDATE dbo.Products
            SET ProductCode = @ProductCode,
                ProductName = @ProductName,
                Category = @Category,
                Description = @Description,
                IsActive = @IsActive,
                UpdatedAt = SYSUTCDATETIME()
            WHERE ProductId = @ProductId;";

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
            cmd.Parameters.AddWithValue("@ProductCode", product.ProductCode.Trim());
            cmd.Parameters.AddWithValue("@ProductName", product.ProductName.Trim());
            cmd.Parameters.AddWithValue("@Category", string.IsNullOrWhiteSpace(product.Category) ? DBNull.Value : product.Category.Trim());
            cmd.Parameters.AddWithValue("@Description", string.IsNullOrWhiteSpace(product.Description) ? DBNull.Value : product.Description.Trim());
            cmd.Parameters.AddWithValue("@IsActive", product.IsActive);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            _logger.LogInfo($"Updated product '{product.ProductCode}' (ID: {product.ProductId}).");
        }
        catch (SqlException ex)
        {
            _logger.LogError($"Failed to update product ID {product.ProductId}.", ex);
            throw;
        }
    }

    public async Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbo.Products WHERE ProductId = @ProductId;";

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ProductId", productId);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            _logger.LogInfo($"Deleted product ID {productId} (and cascading components).");
        }
        catch (SqlException ex)
        {
            _logger.LogError($"Failed to delete product ID {productId}.", ex);
            throw;
        }
    }

    public async Task<int> AddComponentAsync(ComponentItem component, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(component);

        const string sql = @"
            INSERT INTO dbo.Components (ProductId, ComponentCode, ComponentName, Specification, Quantity, UnitCost, UpdatedAt)
            OUTPUT INSERTED.ComponentId
            VALUES (@ProductId, @ComponentCode, @ComponentName, @Specification, @Quantity, @UnitCost, SYSUTCDATETIME());";

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ProductId", component.ProductId);
            cmd.Parameters.AddWithValue("@ComponentCode", component.ComponentCode.Trim());
            cmd.Parameters.AddWithValue("@ComponentName", component.ComponentName.Trim());
            cmd.Parameters.AddWithValue("@Specification", string.IsNullOrWhiteSpace(component.Specification) ? DBNull.Value : component.Specification.Trim());
            cmd.Parameters.AddWithValue("@Quantity", component.Quantity);
            cmd.Parameters.AddWithValue("@UnitCost", component.UnitCost);

            var newId = (int)(await cmd.ExecuteScalarAsync(cancellationToken) ?? 0);
            component.ComponentId = newId;
            _logger.LogInfo($"Added component '{component.ComponentCode}' to Product ID {component.ProductId} (Component ID: {newId}).");
            return newId;
        }
        catch (SqlException ex)
        {
            _logger.LogError($"Failed to add component '{component.ComponentCode}'.", ex);
            throw;
        }
    }

    public async Task UpdateComponentAsync(ComponentItem component, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(component);

        const string sql = @"
            UPDATE dbo.Components
            SET ComponentCode = @ComponentCode,
                ComponentName = @ComponentName,
                Specification = @Specification,
                Quantity = @Quantity,
                UnitCost = @UnitCost,
                UpdatedAt = SYSUTCDATETIME()
            WHERE ComponentId = @ComponentId;";

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ComponentId", component.ComponentId);
            cmd.Parameters.AddWithValue("@ComponentCode", component.ComponentCode.Trim());
            cmd.Parameters.AddWithValue("@ComponentName", component.ComponentName.Trim());
            cmd.Parameters.AddWithValue("@Specification", string.IsNullOrWhiteSpace(component.Specification) ? DBNull.Value : component.Specification.Trim());
            cmd.Parameters.AddWithValue("@Quantity", component.Quantity);
            cmd.Parameters.AddWithValue("@UnitCost", component.UnitCost);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            _logger.LogInfo($"Updated component '{component.ComponentCode}' (ID: {component.ComponentId}).");
        }
        catch (SqlException ex)
        {
            _logger.LogError($"Failed to update component ID {component.ComponentId}.", ex);
            throw;
        }
    }

    public async Task DeleteComponentAsync(int componentId, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbo.Components WHERE ComponentId = @ComponentId;";

        try
        {
            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(cancellationToken);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ComponentId", componentId);

            await cmd.ExecuteNonQueryAsync(cancellationToken);
            _logger.LogInfo($"Deleted component ID {componentId}.");
        }
        catch (SqlException ex)
        {
            _logger.LogError($"Failed to delete component ID {componentId}.", ex);
            throw;
        }
    }
}
