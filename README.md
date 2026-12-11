# Product and Component Management Application

A C# / WPF desktop application built with the **MVVM (Model–View–ViewModel)** pattern, **LINQ**, and **SQL Server 2022** for managing medical device products, their sub-components, quantities, unit costs, and aggregated BOM costs.

---

## 1. System & Software Requirements

### For Running the Full Desktop Application (WPF + SQL Server)
- **Operating System:** Windows 10 (1809+) or Windows 11 (WPF requires Windows; on macOS/Linux, use a Windows VM such as Parallels, UTM, or VirtualBox).
- **Runtime / SDK:** [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (includes .NET Desktop Runtime).
- **IDE (Optional):** Visual Studio 2022 (v17.8+) with the **.NET Desktop Development** workload.
- **Database:** Microsoft SQL Server 2022 (Developer, Express, LocalDB, or Docker container) + SSMS or `sqlcmd`.
- **NuGet Dependencies** (restored automatically on build):
  - `Microsoft.Data.SqlClient` (`5.2.2`)
  - `Microsoft.NET.Test.Sdk` (`17.11.1`), `xunit` (`2.9.2`), `xunit.runner.visualstudio` (`2.8.2`)

### Cross-Platform Support (macOS / Linux)
- `ProductComponentManager.Core` and `ProductComponentManager.Data` target platform-independent `net8.0` and build on Windows, macOS, and Linux.
- SQL Server 2022 can be run on macOS/Linux via Docker (see Section 2B below).

---

## 2. Database Setup (SQL Server 2022)

### Option A: Windows (SSMS / Local SQL Server / Express)
1. Open **SQL Server Management Studio (SSMS)** and connect to your SQL Server 2022 instance (e.g., `localhost`, `.\SQLEXPRESS`, or `(localdb)\MSSQLLocalDB`).
2. Execute `Database/01_CreateDatabaseAndTables.sql` to create `MedicalDeviceProductDB`, `dbo.Products`, and `dbo.Components` (with cascade delete, indexes, and check constraints).
3. Execute `Database/02_SeedSampleData.sql` to populate 5 sample medical device products (4 Active, 1 Inactive) and 16 components.

### Option B: Any OS via Docker (SQL Server 2022 Container)
```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 --name sql2022 -d mcr.microsoft.com/mssql/server:2022-latest
```
Then run both SQL scripts using `sqlcmd` or Azure Data Studio against `localhost,1433`, and update `appsettings.json` with `Server=localhost,1433;Database=MedicalDeviceProductDB;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;`.

---

## 3. Configuration

Edit `src/ProductComponentManager.WPF/appsettings.json` to match your SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MedicalDeviceProductDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "AppSettings": {
    "AutoRefreshIntervalMinutes": 2,
    "DefaultLanguage": "en-US"
  }
}
```

---

## 4. Build, Run & Test Instructions

### Option 1: Visual Studio 2022 (Windows)
1. Open `ProductComponentManager.sln`.
2. Right-click `ProductComponentManager.WPF` in **Solution Explorer** → **Set as Startup Project**.
3. Press **F5** (or **Ctrl+F5**) to restore NuGet packages, build, and launch.

### Option 2: .NET CLI (Windows PowerShell / Terminal)
```powershell
dotnet restore ProductComponentManager.sln
dotnet build ProductComponentManager.sln -c Release
dotnet run --project src/ProductComponentManager.WPF/ProductComponentManager.WPF.csproj
```

### Running Unit Tests (Windows)
```powershell
dotnet test tests/ProductComponentManager.Tests/ProductComponentManager.Tests.csproj --verbosity normal
```

### Building Core & Data Libraries on macOS / Linux
```bash
dotnet build src/ProductComponentManager.Core/ProductComponentManager.Core.csproj
dotnet build src/ProductComponentManager.Data/ProductComponentManager.Data.csproj
```

---

## 5. Architecture & Implementation Decisions

| Layer | Project | Responsibilities |
| :--- | :--- | :--- |
| **Domain & Core** | `ProductComponentManager.Core` | `Product` and `ComponentItem` models (`INotifyPropertyChanged`), `IProductRepository`, `ILoggerService`, `FileLoggerService`, `ProductAnalyticsService` (LINQ), `InputValidator`, and `AppNotificationBus` (delegates & events). |
| **Data Access** | `ProductComponentManager.Data` | `SqlProductRepository` using `Microsoft.Data.SqlClient` with parameterized async SQL queries against SQL Server 2022. |
| **Presentation (MVVM)** | `ProductComponentManager.WPF` | `MainViewModel`, `RelayCommand`/`AsyncRelayCommand`, `LocalizationManager` (`.resx` live switching), `MainWindow.xaml` master-detail UI, and `DispatcherTimer` for 2-minute auto-refresh. |
| **Tests** | `ProductComponentManager.Tests` | xUnit tests with `InMemoryProductRepository` covering LINQ search/filter/sort, cost aggregation, input validation, error handling, delegates/events, and localization. |

### Key Functional Highlights
- **LINQ Search, Filter, Sort & Costing:** `ProductAnalyticsService` uses LINQ (`Where`, `OrderBy`/`OrderByDescending`, `Sum`, `Take`, `Select`) for live search by product code/name, status filtering (`All` / `Active` / `Inactive`), sorting, per-product total cost, and portfolio total cost.
- **Automatic 2-Minute Refresh:** `DispatcherTimer` triggers `LoadDataAsync(isAutomatic: true)` every 2 minutes (pausing automatically while an edit form is open).
- **Delegates & Events:** `OperationCompletedHandler`, `NotificationHandler`, and `EventHandler<DataRefreshedEventArgs>` decouple repository/business outcomes from UI status updates.
- **Resource Localization:** `Strings.resx` (`en-US`) and `Strings.es.resx` (`es-ES`) allow instant runtime language switching via `LocalizationManager`.
- **Logging & Error Handling:** `FileLoggerService` writes timestamped daily logs to `%LocalAppData%\ProductComponentManager\Logs\app_yyyyMMdd.log`, while `App.xaml.cs` and `MainViewModel` catch SQL and UI exceptions gracefully.

---

## 6. Additional Documentation
- `TEST_RESULTS.md` — Detailed unit test case matrix.
- `SAMPLE_OUTPUTS.md` — Verified cost breakdown for seeded data, expected test summary, and sample log output.
