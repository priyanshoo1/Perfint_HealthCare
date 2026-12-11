# Test Cases & Verification Matrix

Automated unit tests are implemented in `tests/ProductComponentManager.Tests/` using **xUnit** and `InMemoryProductRepository` (allowing isolated execution without a live SQL Server instance).

## Automated Unit Test Cases

| Test ID | Test Class & Method | Requirement Covered | Expected Outcome |
| :--- | :--- | :--- | :--- |
| **TC-01** | `ProductAnalyticsServiceTests.CalculateProductTotalCost_SumsQuantityTimesUnitCost` | Cost Calculation (`Quantity * UnitCost` + Product Total) | Returns `$240.00` for `(1 * 150) + (2 * 45)`. |
| **TC-02** | `ProductAnalyticsServiceTests.CalculatePortfolioTotalCost_SumsAllProducts` | LINQ Portfolio Cost Aggregation | Returns `$700.00` across 3 sample products. |
| **TC-03** | `ProductAnalyticsServiceTests.SearchAndFilterProducts_ByCodeAndActiveStatus_ReturnsMatchingOnly` | LINQ Search (Code/Name) & Status Filter | Returns only matching Active product `MD-1002`. |
| **TC-04** | `ProductAnalyticsServiceTests.SearchAndFilterProducts_InactiveFilter_ReturnsInactiveOnly` | Status Filtering (`Inactive`) | Returns only `MD-0901`. |
| **TC-05** | `ProductAnalyticsServiceTests.SearchAndFilterProducts_SortByTotalCostDescending_OrdersCorrectly` | LINQ Sorting | Orders products descending by `TotalComponentCost` (`$300`, `$240`, `$160`). |
| **TC-06** | `InputValidatorTests.ValidateProduct_MissingCodeAndName_ReturnsErrors` | Mandatory Field Validation | Fails validation and returns `Validation_ProductCodeRequired` and `Validation_ProductNameRequired`. |
| **TC-07** | `InputValidatorTests.ValidateProduct_ValidInput_Succeeds` | Valid Product Input | Returns `IsValid == true`. |
| **TC-08** | `InputValidatorTests.ValidateComponent_ZeroQuantityAndNegativeUnitCost_ReturnsErrors` | Numeric Input Validation | Rejects `Quantity <= 0` and `UnitCost < 0`. |
| **TC-09** | `MainViewModelTests.LoadDataAsync_RaisesDataRefreshedEvent_AndPopulatesProducts` | Delegates/Events & Data Loading | Raises `DataRefreshed` with `IsAutomatic = true`, `ProductCount = 1`. |
| **TC-10** | `MainViewModelTests.LoadDataAsync_WhenRepositoryFails_LogsErrorAndSetsErrorSeverity` | Error Handling & Logging | Logs `[ERROR]` entry and sets `StatusSeverity = Error` without crashing. |
| **TC-11** | `MainViewModelTests.LocalizationManager_SwitchesBetweenEnglishAndSpanish` | Resource Localization (`.resx`) | Switches `ProductsHeader` between `"Products"` and `"Productos"`. |

## Execution Command
Run on Windows with .NET 8.0 SDK installed:
```powershell
dotnet test tests/ProductComponentManager.Tests/ProductComponentManager.Tests.csproj --verbosity normal
```
