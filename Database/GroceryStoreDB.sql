/*
    GroceryStoreDB.sql - database setup for the Grocery Store Management System
    Run in SQL Server Management Studio. Needs SQL Server 2012 or later.

    BEFORE RUNNING: go to STEP 1 below and replace the three CHANGE_ME values.
    They become your first Admin account. The script stops if they are not changed.

    Running it again is safe: existing tables, products and accounts are kept.
*/

IF DB_ID(N'GroceryStoreDB') IS NULL
    CREATE DATABASE GroceryStoreDB;
GO

USE GroceryStoreDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

/* ============================================================
   STEP 1 - FIRST ADMIN ACCOUNT: CHANGE THESE THREE VALUES
   User ID: up to 20 characters. Password: up to 50, upper/lower case matters.
   The application stores passwords as plain text,
   so do not use a password that you use anywhere else.
   ============================================================ */
DECLARE @AdminUserID   NVARCHAR(200) = N'CHANGE_ME';
DECLARE @AdminUserName NVARCHAR(200) = N'CHANGE_ME';
DECLARE @AdminPassword NVARCHAR(200) = N'CHANGE_ME';
/* ================== nothing to change below ================== */

IF OBJECT_ID(N'tempdb..#AdminSetup') IS NOT NULL
    DROP TABLE #AdminSetup;

SELECT LTRIM(RTRIM(@AdminUserID)) AS UserID, LTRIM(RTRIM(@AdminUserName)) AS UserName, @AdminPassword AS [Password]
INTO #AdminSetup;

IF @AdminUserID = N'CHANGE_ME' OR @AdminUserName = N'CHANGE_ME' OR @AdminPassword = N'CHANGE_ME'
   OR LTRIM(@AdminUserID) = N'' OR LTRIM(@AdminUserName) = N'' OR LTRIM(@AdminPassword) = N''
   OR LEN(@AdminUserID) > 20 OR LEN(@AdminUserName) > 100 OR LEN(@AdminPassword) > 50
BEGIN
    RAISERROR(N'Set the Admin User ID, Username and Password in STEP 1 first, then run the whole script again.', 16, 1);
    SET NOEXEC ON;   -- skips everything until SET NOEXEC OFF at the end
END
GO

/* ---------- Products ---------- */
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
CREATE TABLE dbo.Products
(
    ProductID   NVARCHAR(20)  NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    ProductName NVARCHAR(100) NOT NULL,
    Category    NVARCHAR(50)  NOT NULL,
    UnitPrice   DECIMAL(10,2) NOT NULL CONSTRAINT CK_Products_UnitPrice CHECK (UnitPrice > 0),
    StockQty    INT           NOT NULL CONSTRAINT CK_Products_StockQty CHECK (StockQty >= 0),
    ExpiryDate  DATE          NOT NULL,
    Supplier    NVARCHAR(100) NOT NULL
);
GO

/* ---------- UserInfo ---------- */
IF OBJECT_ID(N'dbo.UserInfo', N'U') IS NULL
CREATE TABLE dbo.UserInfo
(
    UserID      NVARCHAR(20)  NOT NULL CONSTRAINT PK_UserInfo PRIMARY KEY,
    UserName    NVARCHAR(100) NOT NULL CONSTRAINT UQ_UserInfo_UserName UNIQUE,
    [Password]  NVARCHAR(50)  NOT NULL,
    [Role]      NVARCHAR(20)  NOT NULL CONSTRAINT CK_UserInfo_Role CHECK ([Role] IN (N'Admin', N'Salesman')),
    [Status]    NVARCHAR(20)  NOT NULL CONSTRAINT DF_UserInfo_Status DEFAULT (N'Active')
                                       CONSTRAINT CK_UserInfo_Status CHECK ([Status] IN (N'Active', N'Inactive', N'Pending')),
    CreatedDate DATE          NOT NULL CONSTRAINT DF_UserInfo_CreatedDate DEFAULT (CONVERT(DATE, GETDATE())),
    CONSTRAINT CK_UserInfo_PendingSalesman CHECK ([Status] <> N'Pending' OR [Role] = N'Salesman')
);
GO

/* ---------- Invoice ---------- */
IF OBJECT_ID(N'dbo.Invoice', N'U') IS NULL
CREATE TABLE dbo.Invoice
(
    InvoiceNo    NVARCHAR(20)  NOT NULL CONSTRAINT PK_Invoice PRIMARY KEY,
    SalesmenName NVARCHAR(100) NOT NULL,
    SubTotal     DECIMAL(18,2) NOT NULL CONSTRAINT CK_Invoice_SubTotal CHECK (SubTotal >= 0),
    GrandTotal   DECIMAL(18,2) NOT NULL CONSTRAINT CK_Invoice_GrandTotal CHECK (GrandTotal >= 0),
    [DateTime]   DATETIME2(0)  NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL CONSTRAINT DF_Invoice_PaymentMethod DEFAULT (N'Cash'),
    TransactionID NVARCHAR(30) NULL      -- demo number; NULL for cash sales
);
GO

/* Adds the payment columns to a database made before the Payment window existed */
IF COL_LENGTH(N'dbo.Invoice', N'PaymentMethod') IS NULL
    ALTER TABLE dbo.Invoice ADD PaymentMethod NVARCHAR(50) NOT NULL
        CONSTRAINT DF_Invoice_PaymentMethod DEFAULT (N'Cash') WITH VALUES;
IF COL_LENGTH(N'dbo.Invoice', N'TransactionID') IS NULL
    ALTER TABLE dbo.Invoice ADD TransactionID NVARCHAR(30) NULL;
GO

/* ---------- InvoiceDetails: name and price are copied at the time of sale ---------- */
IF OBJECT_ID(N'dbo.InvoiceDetails', N'U') IS NULL
CREATE TABLE dbo.InvoiceDetails
(
    DetailID    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_InvoiceDetails PRIMARY KEY,
    InvoiceNo   NVARCHAR(20)  NOT NULL CONSTRAINT FK_InvoiceDetails_Invoice REFERENCES dbo.Invoice (InvoiceNo),
    ProductID   NVARCHAR(20)  NOT NULL CONSTRAINT FK_InvoiceDetails_Products REFERENCES dbo.Products (ProductID),
    ProductName NVARCHAR(100) NOT NULL,
    Quantity    INT           NOT NULL CONSTRAINT CK_InvoiceDetails_Quantity CHECK (Quantity > 0),
    Price       DECIMAL(10,2) NOT NULL CONSTRAINT CK_InvoiceDetails_Price CHECK (Price > 0),
    Total       DECIMAL(18,2) NOT NULL CONSTRAINT CK_InvoiceDetails_Total CHECK (Total >= 0)
);
GO

/* ---------- Indexes ---------- */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Products_ProductName' AND object_id = OBJECT_ID(N'dbo.Products'))
    CREATE INDEX IX_Products_ProductName ON dbo.Products (ProductName);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InvoiceDetails_InvoiceNo' AND object_id = OBJECT_ID(N'dbo.InvoiceDetails'))
    CREATE INDEX IX_InvoiceDetails_InvoiceNo ON dbo.InvoiceDetails (InvoiceNo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_InvoiceDetails_ProductID' AND object_id = OBJECT_ID(N'dbo.InvoiceDetails'))
    CREATE INDEX IX_InvoiceDetails_ProductID ON dbo.InvoiceDetails (ProductID);
GO

/* ---------- Sample products: added only when the table is empty. Prices are examples in BDT. ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
INSERT INTO dbo.Products (ProductID, ProductName, Category, UnitPrice, StockQty, ExpiryDate, Supplier)
VALUES
    (N'P-001', N'Banana (Dozen)',           N'Fruits',                    120.00,  60, DATEADD(DAY,    7, GETDATE()), N'Fresh Produce Supplier'),
    (N'P-002', N'Apple 1kg',                N'Fruits',                    280.00,  40, DATEADD(DAY,   21, GETDATE()), N'Fresh Produce Supplier'),
    (N'P-003', N'Potato 1kg',               N'Vegetables',                 35.00, 150, DATEADD(DAY,   30, GETDATE()), N'Fresh Produce Supplier'),
    (N'P-004', N'Onion 1kg',                N'Vegetables',                 70.00, 120, DATEADD(DAY,   30, GETDATE()), N'Fresh Produce Supplier'),
    (N'P-005', N'Milk 1L',                  N'Dairy Products',             90.00,  80, DATEADD(DAY,    7, GETDATE()), N'Dairy Distributor'),
    (N'P-006', N'Butter 200g',              N'Dairy Products',            250.00,  30, DATEADD(MONTH,  6, GETDATE()), N'Dairy Distributor'),
    (N'P-007', N'White Bread',              N'Bakery Products',            60.00,  50, DATEADD(DAY,    5, GETDATE()), N'Bakery Supplier'),
    (N'P-008', N'Butter Cookies 300g',      N'Bakery Products',           150.00,  45, DATEADD(MONTH,  6, GETDATE()), N'Bakery Supplier'),
    (N'P-009', N'Orange Juice 1L',          N'Beverages',                 180.00,  40, DATEADD(MONTH,  6, GETDATE()), N'Beverage Distributor'),
    (N'P-010', N'Mineral Water 1L',         N'Beverages',                  25.00, 200, DATEADD(MONTH, 12, GETDATE()), N'Beverage Distributor'),
    (N'P-011', N'Potato Chips 50g',         N'Snacks',                     30.00, 100, DATEADD(MONTH,  5, GETDATE()), N'Packaged Goods Distributor'),
    (N'P-012', N'Salted Peanuts 200g',      N'Snacks',                     80.00,  70, DATEADD(MONTH,  8, GETDATE()), N'Packaged Goods Distributor'),
    (N'P-013', N'Miniket Rice 5kg',         N'Rice and Grains',           390.00,  60, DATEADD(MONTH, 12, GETDATE()), N'Wholesale Grocery Supplier'),
    (N'P-014', N'Red Lentil 1kg',           N'Rice and Grains',           140.00,  90, DATEADD(MONTH, 12, GETDATE()), N'Wholesale Grocery Supplier'),
    (N'P-015', N'Frozen Paratha 10 pcs',    N'Frozen Foods',              160.00,  35, DATEADD(MONTH,  6, GETDATE()), N'Packaged Goods Distributor'),
    (N'P-016', N'Frozen Green Peas 500g',   N'Frozen Foods',              130.00,  40, DATEADD(MONTH, 10, GETDATE()), N'Packaged Goods Distributor'),
    (N'P-017', N'Canned Tuna 185g',         N'Canned and Packaged Foods', 220.00,  50, DATEADD(MONTH, 24, GETDATE()), N'Packaged Goods Distributor'),
    (N'P-018', N'Instant Noodles 8 Pack',   N'Canned and Packaged Foods', 170.00,  80, DATEADD(MONTH,  9, GETDATE()), N'Wholesale Grocery Supplier');
GO

/* ---------- First Admin account ---------- */
IF EXISTS (SELECT 1 FROM dbo.UserInfo WHERE [Role] = N'Admin')
    PRINT N'An Admin account already exists, so no new one was created.';
ELSE
    INSERT INTO dbo.UserInfo (UserID, UserName, [Password], [Role], [Status], CreatedDate)
    SELECT UserID, UserName, [Password], N'Admin', N'Active', CONVERT(DATE, GETDATE())
    FROM #AdminSetup;
GO

PRINT N'GroceryStoreDB is ready.';
GO

SET NOEXEC OFF;
GO
