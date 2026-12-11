# Sample Outputs & Expected Verification Results

This document provides the verified cost calculations for the seeded SQL Server 2022 dataset (`Database/02_SeedSampleData.sql`), expected unit test results, and sample application log output.

---

## 1. Seeded Data & Cost Aggregation Output

When `Database/02_SeedSampleData.sql` is loaded, the application displays 5 products (4 Active, 1 Inactive) and 16 components with a **Portfolio Total Cost of $1,328.50**:

| Product Code | Product Name | Category | Status | Items | Total Component Cost |
| :--- | :--- | :--- | :--- | :---: | :---: |
| `MD-1001` | Portable Patient Monitor | Patient Monitoring | Active | 4 | $487.20 |
| `MD-1002` | Smart Infusion Pump System | Drug Delivery | Active | 4 | $299.30 |
| `MD-1003` | Digital Pulse Oximeter Pro | Diagnostics | Active | 3 | $40.50 |
| `MD-1004` | 12-Lead ECG Telemetry Unit | Cardiology | Active | 3 | $181.50 |
| `MD-0901` | Legacy Ventilator Module V1 | Respiratory | Inactive | 2 | $320.00 |

### Component-Level Cost Breakdown (`Quantity * UnitCost`)

- **MD-1001 — Portable Patient Monitor ($487.20)**
  - `CMP-101`: 10.1" Medical IPS Display — `1 × $145.00 = $145.00`
  - `CMP-102`: ARM Cortex-M7 Mainboard — `1 × $210.50 = $210.50`
  - `CMP-103`: Li-Ion Battery Pack 11.1V — `2 × $48.75 = $97.50`
  - `CMP-104`: NIBP Pressure Transducer — `1 × $34.20 = $34.20`
- **MD-1002 — Smart Infusion Pump System ($299.30)**
  - `CMP-201`: Stepper Motor Drive Assembly — `2 × $82.00 = $164.00`
  - `CMP-202`: Ultrasonic Air-in-Line Sensor — `1 × $64.50 = $64.50`
  - `CMP-203`: Occlusion Force Load Cell — `1 × $41.00 = $41.00`
  - `CMP-204`: Polycarbonate Door & Latch — `1 × $29.80 = $29.80`
- **MD-1003 — Digital Pulse Oximeter Pro ($40.50)**
  - `CMP-301`: Dual-Wavelength LED Emitter — `1 × $12.40 = $12.40`
  - `CMP-302`: Photodiode Receiver IC — `1 × $18.60 = $18.60`
  - `CMP-303`: OLED Micro Display 0.96" — `1 × $9.50 = $9.50`
- **MD-1004 — 12-Lead ECG Telemetry Unit ($181.50)**
  - `CMP-401`: 24-Bit Biopotential ADC — `2 × $55.00 = $110.00`
  - `CMP-402`: BLE 5.3 Medical RF Module — `1 × $27.50 = $27.50`
  - `CMP-403`: Shielded ECG Lead Cable Set — `1 × $44.00 = $44.00`
- **MD-0901 — Legacy Ventilator Module V1 ($320.00)**
  - `CMP-901`: Proportional Solenoid Valve — `2 × $95.00 = $190.00`
  - `CMP-902`: Mass Flow Sensor — `1 × $130.00 = $130.00`

---

## 2. Expected `dotnet test` Summary

Running `dotnet test tests/ProductComponentManager.Tests/ProductComponentManager.Tests.csproj` on Windows executes all 11 xUnit test cases using `InMemoryProductRepository`:

- `ProductAnalyticsServiceTests` (5 tests): Cost calculation, portfolio aggregation, code/name search, Active/Inactive filtering, descending cost sort.
- `InputValidatorTests` (3 tests): Mandatory product fields, valid product input, positive quantity & non-negative unit cost checks.
- `MainViewModelTests` (3 tests): `DataRefreshed` event on automatic sync, graceful SQL failure logging/status severity, live English (`en-US`) ↔ Spanish (`es-ES`) `.resx` localization.

See `TEST_RESULTS.md` for the full test case matrix.

---

## 3. Sample Application Log Output

`FileLoggerService` writes daily logs to `%LocalAppData%\ProductComponentManager\Logs\app_yyyyMMdd.log`:

```text
[2026-12-11 19:25:01.114] [INFO] Application starting up.
[2026-12-11 19:25:01.205] [INFO] Auto-refresh timer started with 2-minute interval.
[2026-12-11 19:25:01.482] [INFO] Loaded 5 products from SQL Server.
[2026-12-11 19:26:14.310] [WARN] Product validation failed: Product Code is required.
[2026-12-11 19:27:01.503] [INFO] Loaded 5 products from SQL Server.
```
