using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using ProductComponentManager.Core.Interfaces;
using ProductComponentManager.Core.Services;
using ProductComponentManager.Data;
using ProductComponentManager.WPF.Infrastructure;
using ProductComponentManager.WPF.ViewModels;
using ProductComponentManager.WPF.Views;

namespace ProductComponentManager.WPF;

public partial class App : Application
{
    private ILoggerService? _logger;
    private MainViewModel? _mainViewModel;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _logger = new FileLoggerService();
        _logger.LogInfo("Application starting up.");

        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

        var (connectionString, refreshMinutes, defaultLang) = LoadConfiguration();
        LocalizationManager.Instance.SetLanguage(defaultLang);

        IProductRepository repository = new SqlProductRepository(connectionString, _logger);

        _mainViewModel = new MainViewModel(
            repository: repository,
            logger: _logger,
            confirmAction: (title, message) =>
                MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes,
            enableAutoRefreshTimer: true,
            autoRefreshMinutes: refreshMinutes);

        _mainViewModel.SelectedLanguageCode = defaultLang;

        var mainWindow = new MainWindow(_mainViewModel);
        mainWindow.Show();

        await _mainViewModel.LoadDataAsync(isAutomatic: false);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _logger?.LogInfo("Application shutting down.");
        _mainViewModel?.Dispose();
        base.OnExit(e);
    }

    private (string ConnectionString, int RefreshMinutes, string DefaultLang) LoadConfiguration()
    {
        const string fallbackConn = "Server=localhost;Database=MedicalDeviceProductDB;Trusted_Connection=True;TrustServerCertificate=True;";
        try
        {
            var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            if (!File.Exists(configPath))
            {
                _logger?.LogWarning("appsettings.json not found; using default localhost SQL Server connection.");
                return (fallbackConn, 2, "en-US");
            }

            using var doc = JsonDocument.Parse(File.ReadAllText(configPath));
            var root = doc.RootElement;

            var conn = root.TryGetProperty("ConnectionStrings", out var cs) &&
                       cs.TryGetProperty("DefaultConnection", out var dc)
                ? dc.GetString() ?? fallbackConn
                : fallbackConn;

            int minutes = 2;
            string lang = "en-US";
            if (root.TryGetProperty("AppSettings", out var appSettings))
            {
                if (appSettings.TryGetProperty("AutoRefreshIntervalMinutes", out var minsProp) &&
                    minsProp.TryGetInt32(out var parsedMins))
                {
                    minutes = parsedMins;
                }
                if (appSettings.TryGetProperty("DefaultLanguage", out var langProp))
                {
                    lang = langProp.GetString() ?? "en-US";
                }
            }

            return (conn, minutes, lang);
        }
        catch (Exception ex)
        {
            _logger?.LogError("Failed to read appsettings.json; using fallback defaults.", ex);
            return (fallbackConn, 2, "en-US");
        }
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        _logger?.LogError("Unhandled UI exception.", e.Exception);
        MessageBox.Show(
            $"An unexpected error occurred: {e.Exception.Message}",
            "Application Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }

    private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            _logger?.LogError("Unhandled domain exception.", ex);
        }
    }
}
