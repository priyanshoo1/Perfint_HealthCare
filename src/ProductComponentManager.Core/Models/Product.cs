using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace ProductComponentManager.Core.Models;

/// <summary>
/// Represents a medical device product composed of one or more components.
/// </summary>
public class Product : ObservableBase
{
    private int _productId;
    private string _productCode = string.Empty;
    private string _productName = string.Empty;
    private string _category = string.Empty;
    private string _description = string.Empty;
    private bool _isActive = true;
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime _updatedAt = DateTime.UtcNow;
    private ObservableCollection<ComponentItem> _components = new();

    public Product()
    {
        _components.CollectionChanged += OnComponentsCollectionChanged;
    }

    public int ProductId
    {
        get => _productId;
        set => SetProperty(ref _productId, value);
    }

    public string ProductCode
    {
        get => _productCode;
        set => SetProperty(ref _productCode, value);
    }

    public string ProductName
    {
        get => _productName;
        set => SetProperty(ref _productName, value);
    }

    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public DateTime CreatedAt
    {
        get => _createdAt;
        set => SetProperty(ref _createdAt, value);
    }

    public DateTime UpdatedAt
    {
        get => _updatedAt;
        set => SetProperty(ref _updatedAt, value);
    }

    public ObservableCollection<ComponentItem> Components
    {
        get => _components;
        set
        {
            if (_components == value) return;
            _components.CollectionChanged -= OnComponentsCollectionChanged;
            _components = value ?? new ObservableCollection<ComponentItem>();
            _components.CollectionChanged += OnComponentsCollectionChanged;
            OnPropertyChanged();
            RefreshCostSummary();
        }
    }

    public int ComponentCount => Components.Count;

    /// <summary>
    /// Total component cost aggregated via LINQ across all associated components.
    /// </summary>
    public decimal TotalComponentCost => Components.Sum(c => c.TotalCost);

    public void RefreshCostSummary()
    {
        OnPropertyChanged(nameof(ComponentCount));
        OnPropertyChanged(nameof(TotalComponentCost));
    }

    private void OnComponentsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RefreshCostSummary();
    }

    public Product Clone()
    {
        var copy = new Product
        {
            ProductId = ProductId,
            ProductCode = ProductCode,
            ProductName = ProductName,
            Category = Category,
            Description = Description,
            IsActive = IsActive,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt
        };
        foreach (var comp in Components)
        {
            copy.Components.Add(comp.Clone());
        }
        return copy;
    }
}
