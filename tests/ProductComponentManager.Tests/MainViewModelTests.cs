using ProductComponentManager.Core.Events;
using ProductComponentManager.Core.Interfaces;
using ProductComponentManager.Core.Models;
using ProductComponentManager.Tests.Mocks;
using ProductComponentManager.WPF.Infrastructure;
using ProductComponentManager.WPF.ViewModels;
using Xunit;

namespace ProductComponentManager.Tests;

public class MainViewModelTests
{
    private class StubLogger : ILoggerService
    {
        public List<string> Logs { get; } = new();
        public string CurrentLogFilePath => "memory.log";
        public void LogInfo(string message) => Logs.Add($"INFO: {message}");
        public void LogWarning(string message) => Logs.Add($"WARN: {message}");
        public void LogError(string message, Exception? exception = null) => Logs.Add($"ERROR: {message}");
    }

    [Fact]
    public async Task LoadDataAsync_RaisesDataRefreshedEvent_AndPopulatesProducts()
    {
        var repo = new InMemoryProductRepository();
        await repo.AddProductAsync(new Product { ProductCode = "MD-10", ProductName = "Oximeter", IsActive = true });

        var logger = new StubLogger();
        var bus = new AppNotificationBus();
        DataRefreshedEventArgs? capturedArgs = null;
        bus.DataRefreshed += (_, args) => capturedArgs = args;

        using var vm = new MainViewModel(repo, logger, notificationBus: bus, enableAutoRefreshTimer: false);
        await vm.LoadDataAsync(isAutomatic: true);

        Assert.Single(vm.FilteredProducts);
        Assert.NotNull(capturedArgs);
        Assert.True(capturedArgs!.IsAutomatic);
        Assert.Equal(1, capturedArgs.ProductCount);
    }

    [Fact]
    public async Task LoadDataAsync_WhenRepositoryFails_LogsErrorAndSetsErrorSeverity()
    {
        var repo = new InMemoryProductRepository { SimulateFailure = true };
        var logger = new StubLogger();
        var bus = new AppNotificationBus();

        using var vm = new MainViewModel(repo, logger, notificationBus: bus, enableAutoRefreshTimer: false);
        await vm.LoadDataAsync();

        Assert.Equal(NotificationSeverity.Error, vm.StatusSeverity);
        Assert.Contains(logger.Logs, l => l.StartsWith("ERROR:"));
    }

    [Fact]
    public void LocalizationManager_SwitchesBetweenEnglishAndSpanish()
    {
        LocalizationManager.Instance.SetLanguage("en-US");
        Assert.Equal("Products", LocalizationManager.Instance["ProductsHeader"]);

        LocalizationManager.Instance.SetLanguage("es-ES");
        Assert.Equal("Productos", LocalizationManager.Instance["ProductsHeader"]);

        LocalizationManager.Instance.SetLanguage("en-US");
    }
}
