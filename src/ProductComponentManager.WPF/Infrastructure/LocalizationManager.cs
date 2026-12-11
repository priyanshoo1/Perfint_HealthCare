using System.ComponentModel;
using System.Globalization;
using System.Resources;

namespace ProductComponentManager.WPF.Infrastructure;

/// <summary>
/// Provides live runtime UI localization backed by .resx resource files.
/// </summary>
public class LocalizationManager : INotifyPropertyChanged
{
    private static readonly Lazy<LocalizationManager> _instance = new(() => new LocalizationManager());
    public static LocalizationManager Instance => _instance.Value;

    private readonly ResourceManager _resourceManager;
    private CultureInfo _currentCulture = new("en-US");

    public event PropertyChangedEventHandler? PropertyChanged;

    private LocalizationManager()
    {
        _resourceManager = new ResourceManager(
            "ProductComponentManager.WPF.Resources.Strings",
            typeof(LocalizationManager).Assembly);
    }

    public CultureInfo CurrentCulture
    {
        get => _currentCulture;
        private set
        {
            if (Equals(_currentCulture, value)) return;
            _currentCulture = value;
            CultureInfo.CurrentUICulture = value;
            CultureInfo.CurrentCulture = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentCulture)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
        }
    }

    public string this[string key]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(key)) return string.Empty;
            return _resourceManager.GetString(key, CurrentCulture) ?? key;
        }
    }

    public void SetLanguage(string cultureCode)
    {
        if (string.IsNullOrWhiteSpace(cultureCode)) return;
        CurrentCulture = new CultureInfo(cultureCode);
    }

    public string Format(string key, params object[] args)
    {
        var template = this[key];
        return string.Format(CurrentCulture, template, args);
    }
}
