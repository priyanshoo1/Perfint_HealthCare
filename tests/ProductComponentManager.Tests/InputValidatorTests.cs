using ProductComponentManager.Core.Models;
using ProductComponentManager.Core.Validation;
using Xunit;

namespace ProductComponentManager.Tests;

public class InputValidatorTests
{
    [Fact]
    public void ValidateProduct_MissingCodeAndName_ReturnsErrors()
    {
        var product = new Product { ProductCode = "", ProductName = "   " };
        var result = InputValidator.ValidateProduct(product);

        Assert.False(result.IsValid);
        Assert.Contains("Validation_ProductCodeRequired", result.Errors);
        Assert.Contains("Validation_ProductNameRequired", result.Errors);
    }

    [Fact]
    public void ValidateProduct_ValidInput_Succeeds()
    {
        var product = new Product { ProductCode = "MD-2001", ProductName = "ECG Monitor" };
        var result = InputValidator.ValidateProduct(product);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void ValidateComponent_ZeroQuantityAndNegativeUnitCost_ReturnsErrors()
    {
        var component = new ComponentItem
        {
            ComponentCode = "CMP-01",
            ComponentName = "Sensor",
            Quantity = 0,
            UnitCost = -5.00m
        };
        var result = InputValidator.ValidateComponent(component);

        Assert.False(result.IsValid);
        Assert.Contains("Validation_QuantityPositive", result.Errors);
        Assert.Contains("Validation_UnitCostNonNegative", result.Errors);
    }
}
