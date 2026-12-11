using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Threading;
using ProductComponentManager.Core.Events;
using ProductComponentManager.Core.Interfaces;
using ProductComponentManager.Core.Models;
using ProductComponentManager.Core.Services;
using ProductComponentManager.Core.Validation;
using ProductComponentManager.WPF.Infrastructure;

namespace ProductComponentManager.WPF.ViewModels;

public class MainViewModel : ObservableBase, IDisposable
{
    private readonly IProductRepository _repository;
    private readonly ILoggerService _logger;
    private readonly ProductAnalyticsService _analytics;
    private readonly AppNotificationBus _notificationBus;
    private readonly DispatcherTimer? _autoRefreshTimer;
    private readonly Func<string, string, bool> _confirmAction;

    private readonly List<Product> _allProducts = new();

    private ObservableCollection<Product> _filteredProducts = new();
    private Product? _selectedProduct;
    private ComponentItem? _selectedComponent;

    private string _searchText = string.Empty;
    private ProductStatusFilter _selectedStatusFilter = ProductStatusFilter.All;
    private ProductSortField _selectedSortField = ProductSortField.ProductCode;
    private bool _sortAscending = true;

    private bool _isAutoRefreshEnabled = true;
    private bool _isBusy;
    private string _lastSyncedDisplay = "-";
    private string _statusMessage = string.Empty;
    private NotificationSeverity _statusSeverity = NotificationSeverity.Info;
    private string _validationMessage = string.Empty;

    private bool _isEditingProduct;
    private bool _isNewProduct;
    private Product? _editingProduct;

    private bool _isEditingComponent;
    private bool _isNewComponent;
    private ComponentItem? _editingComponent;

    private string _selectedLanguageCode = "en-US";

    public MainViewModel(
        IProductRepository repository,
        ILoggerService logger,
        ProductAnalyticsService? analytics = null,
        AppNotificationBus? notificationBus = null,
        Func<string, string, bool>? confirmAction = null,
        bool enableAutoRefreshTimer = true,
        int autoRefreshMinutes = 2)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _analytics = analytics ?? new ProductAnalyticsService();
        _notificationBus = notificationBus ?? new AppNotificationBus();
        _confirmAction = confirmAction ?? ((_, _) => true);

        // Subscribe to delegates and events on the notification bus
        _notificationBus.DataRefreshed += OnDataRefreshed;
        _notificationBus.OperationCompleted += OnOperationCompleted;
        _notificationBus.NotificationPublished += OnNotificationPublished;

        // Initialize commands
        RefreshCommand = new AsyncRelayCommand(() => LoadDataAsync(isAutomatic: false), () => !IsBusy, HandleCommandException);
        AddProductCommand = new RelayCommand(StartAddProduct, () => !IsBusy);
        EditProductCommand = new RelayCommand(StartEditProduct, () => !IsBusy && SelectedProduct != null);
        SaveProductCommand = new AsyncRelayCommand(SaveProductAsync, () => !IsBusy && EditingProduct != null, HandleCommandException);
        CancelProductEditCommand = new RelayCommand(CancelProductEdit);
        DeleteProductCommand = new AsyncRelayCommand(DeleteProductAsync, () => !IsBusy && SelectedProduct != null, HandleCommandException);

        AddComponentCommand = new RelayCommand(StartAddComponent, () => !IsBusy && SelectedProduct != null);
        EditComponentCommand = new RelayCommand(StartEditComponent, () => !IsBusy && SelectedComponent != null);
        SaveComponentCommand = new AsyncRelayCommand(SaveComponentAsync, () => !IsBusy && EditingComponent != null, HandleCommandException);
        CancelComponentEditCommand = new RelayCommand(CancelComponentEdit);
        DeleteComponentCommand = new AsyncRelayCommand(DeleteComponentAsync, () => !IsBusy && SelectedComponent != null, HandleCommandException);

        if (enableAutoRefreshTimer)
        {
            _autoRefreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(Math.Max(1, autoRefreshMinutes))
            };
            _autoRefreshTimer.Tick += async (_, _) =>
            {
                if (IsAutoRefreshEnabled && !IsBusy && !IsEditingProduct && !IsEditingComponent)
                {
                    await LoadDataAsync(isAutomatic: true);
                }
            };
            _autoRefreshTimer.Start();
            _logger.LogInfo($"Auto-refresh timer started with {Math.Max(1, autoRefreshMinutes)}-minute interval.");
        }
    }

    public LocalizationManager Loc => LocalizationManager.Instance;

    public ObservableCollection<Product> FilteredProducts
    {
        get => _filteredProducts;
        private set => SetProperty(ref _filteredProducts, value);
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            if (SetProperty(ref _selectedProduct, value))
            {
                SelectedComponent = value?.Components.FirstOrDefault();
                OnPropertyChanged(nameof(SelectedProductTotalCost));
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public ComponentItem? SelectedComponent
    {
        get => _selectedComponent;
        set
        {
            if (SetProperty(ref _selectedComponent, value))
            {
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public decimal SelectedProductTotalCost => _analytics.CalculateProductTotalCost(SelectedProduct);
    public decimal PortfolioTotalCost => _analytics.CalculatePortfolioTotalCost(_allProducts);

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilterAndSort();
            }
        }
    }

    public ProductStatusFilter SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set
        {
            if (SetProperty(ref _selectedStatusFilter, value))
            {
                ApplyFilterAndSort();
            }
        }
    }

    public ProductSortField SelectedSortField
    {
        get => _selectedSortField;
        set
        {
            if (SetProperty(ref _selectedSortField, value))
            {
                ApplyFilterAndSort();
            }
        }
    }

    public bool SortAscending
    {
        get => _sortAscending;
        set
        {
            if (SetProperty(ref _sortAscending, value))
            {
                ApplyFilterAndSort();
            }
        }
    }

    public bool IsAutoRefreshEnabled
    {
        get => _isAutoRefreshEnabled;
        set
        {
            if (SetProperty(ref _isAutoRefreshEnabled, value))
            {
                _logger.LogInfo($"Auto-refresh {(value ? "enabled" : "paused")}.");
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public string LastSyncedDisplay
    {
        get => _lastSyncedDisplay;
        private set => SetProperty(ref _lastSyncedDisplay, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public NotificationSeverity StatusSeverity
    {
        get => _statusSeverity;
        private set => SetProperty(ref _statusSeverity, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        private set
        {
            if (SetProperty(ref _validationMessage, value))
            {
                OnPropertyChanged(nameof(HasValidationError));
            }
        }
    }

    public bool HasValidationError => !string.IsNullOrWhiteSpace(ValidationMessage);

    public bool IsEditingProduct
    {
        get => _isEditingProduct;
        private set => SetProperty(ref _isEditingProduct, value);
    }

    public Product? EditingProduct
    {
        get => _editingProduct;
        private set => SetProperty(ref _editingProduct, value);
    }

    public bool IsEditingComponent
    {
        get => _isEditingComponent;
        private set => SetProperty(ref _isEditingComponent, value);
    }

    public ComponentItem? EditingComponent
    {
        get => _editingComponent;
        private set => SetProperty(ref _editingComponent, value);
    }

    public string SelectedLanguageCode
    {
        get => _selectedLanguageCode;
        set
        {
            if (SetProperty(ref _selectedLanguageCode, value))
            {
                LocalizationManager.Instance.SetLanguage(value);
                _logger.LogInfo($"UI language switched to '{value}'.");
                OnPropertyChanged(nameof(StatusFilterOptions));
                OnPropertyChanged(nameof(SortFieldOptions));
            }
        }
    }

    public IReadOnlyList<KeyValuePair<ProductStatusFilter, string>> StatusFilterOptions => new[]
    {
        new KeyValuePair<ProductStatusFilter, string>(ProductStatusFilter.All, Loc["StatusAll"]),
        new KeyValuePair<ProductStatusFilter, string>(ProductStatusFilter.Active, Loc["StatusActive"]),
        new KeyValuePair<ProductStatusFilter, string>(ProductStatusFilter.Inactive, Loc["StatusInactive"])
    };

    public IReadOnlyList<KeyValuePair<ProductSortField, string>> SortFieldOptions => new[]
    {
        new KeyValuePair<ProductSortField, string>(ProductSortField.ProductCode, Loc["SortCode"]),
        new KeyValuePair<ProductSortField, string>(ProductSortField.ProductName, Loc["SortName"]),
        new KeyValuePair<ProductSortField, string>(ProductSortField.TotalCost, Loc["SortCost"])
    };

    public IReadOnlyList<KeyValuePair<string, string>> LanguageOptions { get; } = new[]
    {
        new KeyValuePair<string, string>("en-US", "English (US)"),
        new KeyValuePair<string, string>("es-ES", "Español (ES)")
    };

    public ICommand RefreshCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand EditProductCommand { get; }
    public ICommand SaveProductCommand { get; }
    public ICommand CancelProductEditCommand { get; }
    public ICommand DeleteProductCommand { get; }
    public ICommand AddComponentCommand { get; }
    public ICommand EditComponentCommand { get; }
    public ICommand SaveComponentCommand { get; }
    public ICommand CancelComponentEditCommand { get; }
    public ICommand DeleteComponentCommand { get; }

    public string CurrentLogFilePath => _logger.CurrentLogFilePath;

    public async Task LoadDataAsync(bool isAutomatic = false)
    {
        if (IsBusy) return;

        IsBusy = true;
        ValidationMessage = string.Empty;
        try
        {
            var selectedId = SelectedProduct?.ProductId;
            var products = await _repository.GetAllProductsWithComponentsAsync();

            _allProducts.Clear();
            _allProducts.AddRange(products);

            ApplyFilterAndSort(selectedId);
            OnPropertyChanged(nameof(PortfolioTotalCost));
            OnPropertyChanged(nameof(SelectedProductTotalCost));

            _notificationBus.RaiseDataRefreshed(DateTime.Now, _allProducts.Count, isAutomatic);
        }
        catch (Exception ex)
        {
            _logger.LogError("Error loading products from database.", ex);
            _notificationBus.RaiseOperationCompleted(OperationResult.Fail(Loc["Msg_DbError"], ex));
        }
        finally
        {
            IsBusy = false;
        }
    }

    public void ApplyFilterAndSort(int? preserveSelectedProductId = null)
    {
        var targetId = preserveSelectedProductId ?? SelectedProduct?.ProductId;
        var results = _analytics.SearchAndFilterProducts(
            _allProducts,
            SearchText,
            SelectedStatusFilter,
            SelectedSortField,
            SortAscending);

        FilteredProducts = new ObservableCollection<Product>(results);

        if (targetId.HasValue)
        {
            SelectedProduct = FilteredProducts.FirstOrDefault(p => p.ProductId == targetId.Value)
                              ?? FilteredProducts.FirstOrDefault();
        }
        else
        {
            SelectedProduct = FilteredProducts.FirstOrDefault();
        }
    }

    private void StartAddProduct()
    {
        ValidationMessage = string.Empty;
        IsEditingComponent = false;
        EditingComponent = null;

        _isNewProduct = true;
        EditingProduct = new Product { IsActive = true };
        IsEditingProduct = true;
    }

    private void StartEditProduct()
    {
        if (SelectedProduct == null) return;
        ValidationMessage = string.Empty;
        IsEditingComponent = false;
        EditingComponent = null;

        _isNewProduct = false;
        EditingProduct = SelectedProduct.Clone();
        IsEditingProduct = true;
    }

    private void CancelProductEdit()
    {
        ValidationMessage = string.Empty;
        IsEditingProduct = false;
        EditingProduct = null;
    }

    private async Task SaveProductAsync()
    {
        if (EditingProduct == null) return;

        var validation = InputValidator.ValidateProduct(EditingProduct);
        if (!validation.IsValid)
        {
            ValidationMessage = string.Join(" ", validation.Errors.Select(k => Loc[k]));
            _logger.LogWarning($"Product validation failed: {ValidationMessage}");
            return;
        }

        IsBusy = true;
        ValidationMessage = string.Empty;
        try
        {
            int targetId;
            if (_isNewProduct)
            {
                targetId = await _repository.AddProductAsync(EditingProduct);
            }
            else
            {
                await _repository.UpdateProductAsync(EditingProduct);
                targetId = EditingProduct.ProductId;
            }

            var savedName = EditingProduct.ProductName;
            IsEditingProduct = false;
            EditingProduct = null;

            IsBusy = false;
            await LoadDataAsync(isAutomatic: false);
            SelectedProduct = FilteredProducts.FirstOrDefault(p => p.ProductId == targetId);

            _notificationBus.RaiseOperationCompleted(
                OperationResult.Ok(Loc.Format("Msg_ProductSaved", savedName)));
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to save product.", ex);
            ValidationMessage = ex.Message;
            _notificationBus.RaiseOperationCompleted(OperationResult.Fail(Loc["Msg_DbError"], ex));
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteProductAsync()
    {
        if (SelectedProduct == null) return;

        var product = SelectedProduct;
        var prompt = Loc.Format("ConfirmDeleteProductMsg", product.ProductName);
        if (!_confirmAction(Loc["ConfirmDeleteTitle"], prompt))
            return;

        IsBusy = true;
        try
        {
            await _repository.DeleteProductAsync(product.ProductId);
            IsBusy = false;
            await LoadDataAsync(isAutomatic: false);

            _notificationBus.RaiseOperationCompleted(
                OperationResult.Ok(Loc.Format("Msg_ProductDeleted", product.ProductName)));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to delete product ID {product.ProductId}.", ex);
            _notificationBus.RaiseOperationCompleted(OperationResult.Fail(Loc["Msg_DbError"], ex));
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void StartAddComponent()
    {
        if (SelectedProduct == null) return;
        ValidationMessage = string.Empty;
        IsEditingProduct = false;
        EditingProduct = null;

        _isNewComponent = true;
        EditingComponent = new ComponentItem
        {
            ProductId = SelectedProduct.ProductId,
            Quantity = 1,
            UnitCost = 0m
        };
        IsEditingComponent = true;
    }

    private void StartEditComponent()
    {
        if (SelectedComponent == null) return;
        ValidationMessage = string.Empty;
        IsEditingProduct = false;
        EditingProduct = null;

        _isNewComponent = false;
        EditingComponent = SelectedComponent.Clone();
        IsEditingComponent = true;
    }

    private void CancelComponentEdit()
    {
        ValidationMessage = string.Empty;
        IsEditingComponent = false;
        EditingComponent = null;
    }

    private async Task SaveComponentAsync()
    {
        if (EditingComponent == null) return;

        var validation = InputValidator.ValidateComponent(EditingComponent);
        if (!validation.IsValid)
        {
            ValidationMessage = string.Join(" ", validation.Errors.Select(k => Loc[k]));
            _logger.LogWarning($"Component validation failed: {ValidationMessage}");
            return;
        }

        IsBusy = true;
        ValidationMessage = string.Empty;
        try
        {
            var parentId = EditingComponent.ProductId;
            if (_isNewComponent)
            {
                await _repository.AddComponentAsync(EditingComponent);
            }
            else
            {
                await _repository.UpdateComponentAsync(EditingComponent);
            }

            var savedName = EditingComponent.ComponentName;
            IsEditingComponent = false;
            EditingComponent = null;

            IsBusy = false;
            await LoadDataAsync(isAutomatic: false);
            SelectedProduct = FilteredProducts.FirstOrDefault(p => p.ProductId == parentId);

            _notificationBus.RaiseOperationCompleted(
                OperationResult.Ok(Loc.Format("Msg_ComponentSaved", savedName)));
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to save component.", ex);
            ValidationMessage = ex.Message;
            _notificationBus.RaiseOperationCompleted(OperationResult.Fail(Loc["Msg_DbError"], ex));
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteComponentAsync()
    {
        if (SelectedComponent == null) return;

        var component = SelectedComponent;
        var prompt = Loc.Format("ConfirmDeleteComponentMsg", component.ComponentName);
        if (!_confirmAction(Loc["ConfirmDeleteTitle"], prompt))
            return;

        IsBusy = true;
        try
        {
            var parentId = component.ProductId;
            await _repository.DeleteComponentAsync(component.ComponentId);
            IsBusy = false;
            await LoadDataAsync(isAutomatic: false);
            SelectedProduct = FilteredProducts.FirstOrDefault(p => p.ProductId == parentId);

            _notificationBus.RaiseOperationCompleted(
                OperationResult.Ok(Loc.Format("Msg_ComponentDeleted", component.ComponentName)));
        }
        catch (Exception ex)
        {
            _logger.LogError($"Failed to delete component ID {component.ComponentId}.", ex);
            _notificationBus.RaiseOperationCompleted(OperationResult.Fail(Loc["Msg_DbError"], ex));
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void OnDataRefreshed(object? sender, DataRefreshedEventArgs e)
    {
        LastSyncedDisplay = e.RefreshedAt.ToString("HH:mm:ss");
        var tag = e.IsAutomatic ? Loc["Msg_AutoRefreshTag"] : Loc["Msg_ManualRefreshTag"];
        _notificationBus.PublishNotification(
            Loc.Format("Msg_DataRefreshed", e.ProductCount, tag),
            NotificationSeverity.Info);
    }

    private void OnOperationCompleted(OperationResult result)
    {
        _notificationBus.PublishNotification(
            result.Message,
            result.Success ? NotificationSeverity.Success : NotificationSeverity.Error);
    }

    private void OnNotificationPublished(string message, NotificationSeverity severity)
    {
        StatusMessage = message;
        StatusSeverity = severity;
    }

    private void HandleCommandException(Exception ex)
    {
        _logger.LogError("Unhandled command exception.", ex);
        _notificationBus.PublishNotification(Loc["Msg_DbError"], NotificationSeverity.Error);
    }

    public void Dispose()
    {
        _autoRefreshTimer?.Stop();
        _notificationBus.DataRefreshed -= OnDataRefreshed;
        _notificationBus.OperationCompleted -= OnOperationCompleted;
        _notificationBus.NotificationPublished -= OnNotificationPublished;
    }
}
