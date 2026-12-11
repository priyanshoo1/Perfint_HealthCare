using ProductComponentManager.Core.Models;

namespace ProductComponentManager.Core.Validation;

public class ValidationResult
{
    public bool IsValid => Errors.Count == 0;
    public List<string> Errors { get; } = new();

    public void AddError(string errorKeyOrMessage) => Errors.Add(errorKeyOrMessage);
}

/// <summary>
/// Validates Product and ComponentItem inputs before persistence.
/// Returns resource keys so callers can localize messages in the active UI language.
/// </summary>
public static class InputValidator
{
    public static ValidationResult ValidateProduct(Product? product)
    {
        var result = new ValidationResult();
        if (product == null)
        {
            result.AddError("Validation_ProductRequired");
            return result;
        }

        if (string.IsNullOrWhiteSpace(product.ProductCode))
            result.AddError("Validation_ProductCodeRequired");
        else if (product.ProductCode.Trim().Length > 50)
            result.AddError("Validation_ProductCodeLength");

        if (string.IsNullOrWhiteSpace(product.ProductName))
            result.AddError("Validation_ProductNameRequired");
        else if (product.ProductName.Trim().Length > 150)
            result.AddError("Validation_ProductNameLength");

        return result;
    }

    public static ValidationResult ValidateComponent(ComponentItem? component)
    {
        var result = new ValidationResult();
        if (component == null)
        {
            result.AddError("Validation_ComponentRequired");
            return result;
        }

        if (string.IsNullOrWhiteSpace(component.ComponentCode))
            result.AddError("Validation_ComponentCodeRequired");
        else if (component.ComponentCode.Trim().Length > 50)
            result.AddError("Validation_ComponentCodeLength");

        if (string.IsNullOrWhiteSpace(component.ComponentName))
            result.AddError("Validation_ComponentNameRequired");
        else if (component.ComponentName.Trim().Length > 150)
            result.AddError("Validation_ComponentNameLength");

        if (component.Quantity <= 0)
            result.AddError("Validation_QuantityPositive");

        if (component.UnitCost < 0)
            result.AddError("Validation_UnitCostNonNegative");

        return result;
    }
}
