-- ============================================================================
-- SQL Server 2022 Sample Data Script (Medical Device Domain)
-- ============================================================================

USE MedicalDeviceProductDB;
GO

DELETE FROM dbo.Components;
DELETE FROM dbo.Products;
DBCC CHECKIDENT ('dbo.Components', RESEED, 0);
DBCC CHECKIDENT ('dbo.Products', RESEED, 0);
GO

INSERT INTO dbo.Products (ProductCode, ProductName, Category, Description, IsActive)
VALUES
    (N'MD-1001', N'Portable Patient Monitor',     N'Patient Monitoring', N'Compact multi-parameter bedside and transport vital signs monitor.', 1),
    (N'MD-1002', N'Smart Infusion Pump System',   N'Drug Delivery',      N'Volumetric infusion pump with dual-channel precision flow control.', 1),
    (N'MD-1003', N'Digital Pulse Oximeter Pro',   N'Diagnostics',        N'High-accuracy fingertip SpO2 and pulse rate diagnostic sensor.', 1),
    (N'MD-1004', N'12-Lead ECG Telemetry Unit',   N'Cardiology',         N'Wireless 12-lead ambulatory ECG acquisition and telemetry unit.', 1),
    (N'MD-0901', N'Legacy Ventilator Module V1',  N'Respiratory',        N'First-generation pneumatic flow module (end-of-sale).', 0);
GO

DECLARE @MonitorId   INT = (SELECT ProductId FROM dbo.Products WHERE ProductCode = N'MD-1001');
DECLARE @PumpId      INT = (SELECT ProductId FROM dbo.Products WHERE ProductCode = N'MD-1002');
DECLARE @OximeterId  INT = (SELECT ProductId FROM dbo.Products WHERE ProductCode = N'MD-1003');
DECLARE @EcgId       INT = (SELECT ProductId FROM dbo.Products WHERE ProductCode = N'MD-1004');
DECLARE @VentId      INT = (SELECT ProductId FROM dbo.Products WHERE ProductCode = N'MD-0901');

INSERT INTO dbo.Components (ProductId, ComponentCode, ComponentName, Specification, Quantity, UnitCost)
VALUES
    -- MD-1001: Portable Patient Monitor
    (@MonitorId, N'CMP-101', N'10.1" Medical IPS Display',       N'1280x800 anti-glare capacitive touch panel', 1, 145.00),
    (@MonitorId, N'CMP-102', N'ARM Cortex-M7 Mainboard',         N'Medical-grade 6-layer PCB assembly',         1, 210.50),
    (@MonitorId, N'CMP-103', N'Li-Ion Battery Pack 11.1V',       N'6600mAh IEC 62133 certified pack',           2,  48.75),
    (@MonitorId, N'CMP-104', N'NIBP Pressure Transducer',        N'0-300 mmHg calibrated sensor',               1,  34.20),

    -- MD-1002: Smart Infusion Pump System
    (@PumpId,    N'CMP-201', N'Stepper Motor Drive Assembly',    N'High-torque micro-stepping peristaltic drive', 2,  82.00),
    (@PumpId,    N'CMP-202', N'Ultrasonic Air-in-Line Sensor',   N'Detects micro-bubbles >= 50 uL',             1,  64.50),
    (@PumpId,    N'CMP-203', N'Occlusion Force Load Cell',       N'0-25 N strain gauge bridge',                 1,  41.00),
    (@PumpId,    N'CMP-204', N'Polycarbonate Door & Latch',      N'Sterilizable medical housing',               1,  29.80),

    -- MD-1003: Digital Pulse Oximeter Pro
    (@OximeterId, N'CMP-301', N'Dual-Wavelength LED Emitter',    N'660nm Red / 905nm IR optical emitter',       1,  12.40),
    (@OximeterId, N'CMP-302', N'Photodiode Receiver IC',         N'Low-noise analog front-end',                 1,  18.60),
    (@OximeterId, N'CMP-303', N'OLED Micro Display 0.96"',       N'128x64 monochrome high-contrast',            1,   9.50),

    -- MD-1004: 12-Lead ECG Telemetry Unit
    (@EcgId,     N'CMP-401', N'24-Bit Biopotential ADC',         N'8-channel simultaneous sampling AFE',          2,  55.00),
    (@EcgId,     N'CMP-402', N'BLE 5.3 Medical RF Module',       N'FCC/CE pre-certified low-energy transceiver',  1,  27.50),
    (@EcgId,     N'CMP-403', N'Shielded ECG Lead Cable Set',     N'10-electrodesnap leadwire harness',          1,  44.00),

    -- MD-0901: Legacy Ventilator Module V1 (Inactive)
    (@VentId,    N'CMP-901', N'Proportional Solenoid Valve',     N'24VDC brass pneumatic valve',                2,  95.00),
    (@VentId,    N'CMP-902', N'Mass Flow Sensor',                N'0-120 L/min thermal anemometer',             1, 130.00);
GO
