namespace ProductComponentManager.Core.Models;

/// <summary>
/// Represents an individual component belonging to a medical device product.
/// </summary>
public class ComponentItem : ObservableBase
{
    private int _componentId;
    private int _productId;
    private string _componentCode = string.Empty;
    private string _componentName = string.Empty;
    private string _specification = string.Empty;
    private int _quantity = 1;
    private decimal _unitCost;
    private DateTime _updatedAt = DateTime.UtcNow;

    public int ComponentId
    {
        get => _componentId;
        set => SetProperty(ref _componentId, value);
    }

    public int ProductId
    {
        get => _productId;
        set => SetProperty(ref _productId, value);
    }

    public string ComponentCode
    {
        get => _componentCode;
        set => SetProperty(ref _componentCode, value);
    }

    public string ComponentName
    {
        get => _componentName;
        set => SetProperty(ref _componentName, value);
    }

    public string Specification
    {
        get => _specification;
        set => SetProperty(ref _specification, value);
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (SetProperty(ref _quantity, value))
            {
                OnPropertyChanged(nameof(TotalCost));
            }
        }
    }

    public decimal UnitCost
    {
        get => _unitCost;
        set
        {
            if (SetProperty(ref _unitCost, value))
            {
                OnPropertyChanged(nameof(TotalCost));
            }
        }
    }

    /// <summary>
    /// Calculated total cost for this component (Quantity * UnitCost).
    /// </summary>
    public decimal TotalCost => Quantity * UnitCost;

    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => SetProperty(ref _updatedAt, value);
    }

    public ComponentItem Clone() => new()
    {
        ComponentId = ComponentId,
        ProductId = ProductId,
        ComponentCode = ComponentCode,
        ComponentName = ComponentName,
        Specification = Specification,
        Quantity = Quantity,
        UnitCost = UnitCost,
        UpdatedAt = UpdatedAt
    };
}
