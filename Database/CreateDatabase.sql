-- ============================================================================
-- Hardware Shop POS Database Schema for SQL Server
-- ============================================================================
-- Run this script in SQL Server Management Studio (SSMS)
-- First create the database, then run the rest

-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'HardwareShopDB')
BEGIN
    CREATE DATABASE HardwareShopDB;
END
GO

USE HardwareShopDB;
GO

-- ============================================================================
-- STORES TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Stores')
BEGIN
    CREATE TABLE Stores (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Code NVARCHAR(50) NOT NULL UNIQUE,
        Name NVARCHAR(200) NOT NULL,
        Address NVARCHAR(500),
        Phone NVARCHAR(50),
        Email NVARCHAR(100),
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- EMPLOYEES TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
BEGIN
    CREATE TABLE Employees (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Name NVARCHAR(200) NOT NULL,
        EmployeeCode NVARCHAR(50) UNIQUE,
        Phone NVARCHAR(50),
        Email NVARCHAR(100),
        Address NVARCHAR(500),
        Role NVARCHAR(50) DEFAULT 'staff',
        PasswordHash NVARCHAR(500),
        StoreId UNIQUEIDENTIFIER REFERENCES Stores(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        LastLoginAt DATETIME2,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- CATEGORIES TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
BEGIN
    CREATE TABLE Categories (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Name NVARCHAR(200) NOT NULL UNIQUE,
        Description NVARCHAR(500),
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Items')
BEGIN
    CREATE TABLE Items (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Code NVARCHAR(50) NOT NULL UNIQUE,
        Name NVARCHAR(200) NOT NULL,
        Description NVARCHAR(500),
        CategoryId UNIQUEIDENTIFIER REFERENCES Categories(Id) ON DELETE SET NULL,
        CostPrice DECIMAL(18,2) DEFAULT 0,
        RetailPrice DECIMAL(18,2) DEFAULT 0,
        WholesalePrice DECIMAL(18,2) DEFAULT 0,
        UnitOfMeasure NVARCHAR(50) DEFAULT 'piece',
        Barcode NVARCHAR(100),
        HsnCode NVARCHAR(50),
        ReorderLevel INT DEFAULT 10,
        TaxMethod NVARCHAR(50) DEFAULT 'exclusive',
        TaxRate DECIMAL(5,2) DEFAULT 0,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_Items_Barcode ON Items(Barcode) WHERE Barcode IS NOT NULL;
    CREATE INDEX IX_Items_Code ON Items(Code);
    CREATE INDEX IX_Items_Name ON Items(Name);
END
GO

-- ============================================================================
-- ITEM STORE STOCK TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ItemStoreStock')
BEGIN
    CREATE TABLE ItemStoreStock (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id) ON DELETE CASCADE,
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id) ON DELETE CASCADE,
        QuantityOnHand DECIMAL(18,2) DEFAULT 0,
        ReservedQuantity DECIMAL(18,2) DEFAULT 0,
        LastRestockDate DATE,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE(),
        CONSTRAINT UQ_ItemStoreStock UNIQUE(ItemId, StoreId)
    );
    
    CREATE INDEX IX_ItemStoreStock_ItemId ON ItemStoreStock(ItemId);
    CREATE INDEX IX_ItemStoreStock_StoreId ON ItemStoreStock(StoreId);
END
GO

-- ============================================================================
-- CUSTOMERS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers')
BEGIN
    CREATE TABLE Customers (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Name NVARCHAR(200) NOT NULL,
        Type NVARCHAR(50) DEFAULT 'retail',
        ContactPerson NVARCHAR(200),
        Phone NVARCHAR(50),
        Email NVARCHAR(100),
        Address NVARCHAR(500),
        TaxNumber NVARCHAR(50),
        CreditLimit DECIMAL(18,2) DEFAULT 0,
        CustomerSinceDate DATE,
        OpeningBalance DECIMAL(18,2) DEFAULT 0,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_Customers_Name ON Customers(Name);
    CREATE INDEX IX_Customers_IsActive ON Customers(IsActive);
END
GO

-- ============================================================================
-- SUPPLIERS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Suppliers')
BEGIN
    CREATE TABLE Suppliers (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        Name NVARCHAR(200) NOT NULL,
        ContactPerson NVARCHAR(200),
        Phone NVARCHAR(50),
        Email NVARCHAR(100),
        Address NVARCHAR(500),
        TaxNumber NVARCHAR(50),
        PaymentTerms NVARCHAR(100),
        OpeningBalance DECIMAL(18,2) DEFAULT 0,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_Suppliers_Name ON Suppliers(Name);
    CREATE INDEX IX_Suppliers_IsActive ON Suppliers(IsActive);
END
GO

-- ============================================================================
-- SALES RETAIL TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalesRetail')
BEGIN
    CREATE TABLE SalesRetail (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        InvoiceNumber NVARCHAR(100) NOT NULL UNIQUE,
        InvoiceDate DATETIME2 DEFAULT GETDATE(),
        SaleDate DATE DEFAULT CAST(GETDATE() AS DATE),
        CustomerId UNIQUEIDENTIFIER REFERENCES Customers(Id) ON DELETE SET NULL,
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        PaymentMethod NVARCHAR(50),
        PaymentStatus NVARCHAR(50) DEFAULT 'unpaid',
        Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
        Discount DECIMAL(18,2) DEFAULT 0,
        Tax DECIMAL(18,2) DEFAULT 0,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Description NVARCHAR(500),
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_SalesRetail_InvoiceNumber ON SalesRetail(InvoiceNumber);
    CREATE INDEX IX_SalesRetail_PaymentStatus ON SalesRetail(PaymentStatus);
    CREATE INDEX IX_SalesRetail_StoreId ON SalesRetail(StoreId);
    CREATE INDEX IX_SalesRetail_CustomerId ON SalesRetail(CustomerId);
    CREATE INDEX IX_SalesRetail_SaleDate ON SalesRetail(SaleDate);
END
GO

-- ============================================================================
-- SALES RETAIL ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalesRetailItems')
BEGIN
    CREATE TABLE SalesRetailItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        SalesRetailId UNIQUEIDENTIFIER NOT NULL REFERENCES SalesRetail(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        BatchNo NVARCHAR(100),
        Quantity DECIMAL(18,2) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        TaxValue DECIMAL(18,2) DEFAULT 0,
        NetValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_SalesRetailItems_SalesRetailId ON SalesRetailItems(SalesRetailId);
    CREATE INDEX IX_SalesRetailItems_ItemId ON SalesRetailItems(ItemId);
END
GO

-- ============================================================================
-- SALES WHOLESALE TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalesWholesale')
BEGIN
    CREATE TABLE SalesWholesale (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        InvoiceNumber NVARCHAR(100) NOT NULL UNIQUE,
        InvoiceDate DATETIME2 DEFAULT GETDATE(),
        SaleDate DATE DEFAULT CAST(GETDATE() AS DATE),
        CustomerId UNIQUEIDENTIFIER REFERENCES Customers(Id) ON DELETE SET NULL,
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        PaymentMethod NVARCHAR(50),
        PaymentStatus NVARCHAR(50) DEFAULT 'unpaid',
        Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
        Discount DECIMAL(18,2) DEFAULT 0,
        Tax DECIMAL(18,2) DEFAULT 0,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Description NVARCHAR(500),
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_SalesWholesale_InvoiceNumber ON SalesWholesale(InvoiceNumber);
END
GO

-- ============================================================================
-- SALES WHOLESALE ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalesWholesaleItems')
BEGIN
    CREATE TABLE SalesWholesaleItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        SalesWholesaleId UNIQUEIDENTIFIER NOT NULL REFERENCES SalesWholesale(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        BatchNo NVARCHAR(100),
        Quantity DECIMAL(18,2) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        TaxValue DECIMAL(18,2) DEFAULT 0,
        NetValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_SalesWholesaleItems_SalesWholesaleId ON SalesWholesaleItems(SalesWholesaleId);
END
GO

-- ============================================================================
-- INVENTORY TRANSACTIONS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'InventoryTransactions')
BEGIN
    CREATE TABLE InventoryTransactions (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id) ON DELETE CASCADE,
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        TransactionType NVARCHAR(50) NOT NULL,
        Quantity DECIMAL(18,2) NOT NULL,
        BatchNo NVARCHAR(100),
        BatchExpiry DATE,
        ReferenceId UNIQUEIDENTIFIER,
        ReferenceType NVARCHAR(50),
        Notes NVARCHAR(500),
        CreatedBy UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_InventoryTransactions_ItemId ON InventoryTransactions(ItemId);
    CREATE INDEX IX_InventoryTransactions_StoreId ON InventoryTransactions(StoreId);
    CREATE INDEX IX_InventoryTransactions_CreatedAt ON InventoryTransactions(CreatedAt);
END
GO

-- ============================================================================
-- OPENING STOCK ENTRIES TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OpeningStockEntries')
BEGIN
    CREATE TABLE OpeningStockEntries (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        RefNumber NVARCHAR(100) NOT NULL UNIQUE,
        EntryDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        SupplierId UNIQUEIDENTIFIER REFERENCES Suppliers(Id) ON DELETE SET NULL,
        Description NVARCHAR(500),
        TotalValue DECIMAL(18,2) DEFAULT 0,
        TotalDiscount DECIMAL(18,2) DEFAULT 0,
        NetTotal DECIMAL(18,2) DEFAULT 0,
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- OPENING STOCK ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OpeningStockItems')
BEGIN
    CREATE TABLE OpeningStockItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        OpeningStockEntryId UNIQUEIDENTIFIER NOT NULL REFERENCES OpeningStockEntries(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        BatchNo NVARCHAR(100),
        BatchExpiry DATE,
        Quantity DECIMAL(18,2) NOT NULL,
        CostPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        NetValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- STOCK ADJUSTMENTS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StockAdjustments')
BEGIN
    CREATE TABLE StockAdjustments (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        AdjustmentNumber NVARCHAR(100) NOT NULL UNIQUE,
        AdjustmentDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        Description NVARCHAR(500),
        Reason NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- STOCK ADJUSTMENT ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'StockAdjustmentItems')
BEGIN
    CREATE TABLE StockAdjustmentItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        StockAdjustmentId UNIQUEIDENTIFIER NOT NULL REFERENCES StockAdjustments(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        BatchNo NVARCHAR(100),
        CurrentStock DECIMAL(18,2),
        AdjustmentQty DECIMAL(18,2) NOT NULL,
        AdjustmentReason NVARCHAR(100),
        Remarks NVARCHAR(500),
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- PURCHASE ORDERS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PurchaseOrders')
BEGIN
    CREATE TABLE PurchaseOrders (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        PoNumber NVARCHAR(100) NOT NULL UNIQUE,
        PoDate DATETIME2 DEFAULT GETDATE(),
        SupplierId UNIQUEIDENTIFIER NOT NULL REFERENCES Suppliers(Id),
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        ExpectedDeliveryDate DATE,
        Status NVARCHAR(50) DEFAULT 'pending',
        Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
        Discount DECIMAL(18,2) DEFAULT 0,
        Tax DECIMAL(18,2) DEFAULT 0,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- PURCHASE ORDER ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PurchaseOrderItems')
BEGIN
    CREATE TABLE PurchaseOrderItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        PurchaseOrderId UNIQUEIDENTIFIER NOT NULL REFERENCES PurchaseOrders(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        Quantity DECIMAL(18,2) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        NetValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- PURCHASE GRN TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PurchaseGrns')
BEGIN
    CREATE TABLE PurchaseGrns (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        GrnNumber NVARCHAR(100) NOT NULL UNIQUE,
        GrnDate DATETIME2 DEFAULT GETDATE(),
        SupplierId UNIQUEIDENTIFIER NOT NULL REFERENCES Suppliers(Id),
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        PurchaseOrderId UNIQUEIDENTIFIER REFERENCES PurchaseOrders(Id) ON DELETE SET NULL,
        SupplierInvoiceNumber NVARCHAR(100),
        SupplierInvoiceDate DATE,
        PaymentStatus NVARCHAR(50) DEFAULT 'unpaid',
        Subtotal DECIMAL(18,2) NOT NULL DEFAULT 0,
        Discount DECIMAL(18,2) DEFAULT 0,
        Tax DECIMAL(18,2) DEFAULT 0,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- PURCHASE GRN ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PurchaseGrnItems')
BEGIN
    CREATE TABLE PurchaseGrnItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        PurchaseGrnId UNIQUEIDENTIFIER NOT NULL REFERENCES PurchaseGrns(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        OrderedQty DECIMAL(18,2),
        BatchNo NVARCHAR(100),
        BatchExpiry DATE,
        ReceivedQty DECIMAL(18,2) NOT NULL,
        CostPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        NetValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- PURCHASE RETURNS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PurchaseReturns')
BEGIN
    CREATE TABLE PurchaseReturns (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        ReturnNumber NVARCHAR(100) NOT NULL UNIQUE,
        ReturnDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        SupplierId UNIQUEIDENTIFIER NOT NULL REFERENCES Suppliers(Id),
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        GrnReferenceId UNIQUEIDENTIFIER REFERENCES PurchaseGrns(Id) ON DELETE SET NULL,
        ReturnReason NVARCHAR(100) NOT NULL,
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Description NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- PURCHASE RETURN ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'PurchaseReturnItems')
BEGIN
    CREATE TABLE PurchaseReturnItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        PurchaseReturnId UNIQUEIDENTIFIER NOT NULL REFERENCES PurchaseReturns(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        BatchNo NVARCHAR(100),
        AvailableQty DECIMAL(18,2),
        ReturnQty DECIMAL(18,2) NOT NULL,
        CostPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        NetValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- SALES RETURNS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalesReturns')
BEGIN
    CREATE TABLE SalesReturns (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        ReturnNumber NVARCHAR(100) NOT NULL UNIQUE,
        ReturnDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        CustomerId UNIQUEIDENTIFIER NOT NULL REFERENCES Customers(Id),
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        SalesRetailId UNIQUEIDENTIFIER REFERENCES SalesRetail(Id) ON DELETE SET NULL,
        ReturnReason NVARCHAR(100) NOT NULL,
        RefundMethod NVARCHAR(50),
        TotalRefundAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Description NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- SALES RETURN ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SalesReturnItems')
BEGIN
    CREATE TABLE SalesReturnItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        SalesReturnId UNIQUEIDENTIFIER NOT NULL REFERENCES SalesReturns(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        BatchNo NVARCHAR(100),
        OriginalQty DECIMAL(18,2),
        ReturnQty DECIMAL(18,2) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        RefundValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- CUSTOMER PAYMENTS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustomerPayments')
BEGIN
    CREATE TABLE CustomerPayments (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        ReceiptNumber NVARCHAR(100) NOT NULL UNIQUE,
        PaymentDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        CustomerId UNIQUEIDENTIFIER NOT NULL REFERENCES Customers(Id),
        PaymentMethod NVARCHAR(50) NOT NULL,
        ReferenceNumber NVARCHAR(100),
        ChequeNumber NVARCHAR(100),
        ChequeStatus NVARCHAR(50) DEFAULT 'received',
        TotalPaymentAmount DECIMAL(18,2) NOT NULL,
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- CUSTOMER PAYMENT ALLOCATIONS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustomerPaymentAllocations')
BEGIN
    CREATE TABLE CustomerPaymentAllocations (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        CustomerPaymentId UNIQUEIDENTIFIER NOT NULL REFERENCES CustomerPayments(Id) ON DELETE CASCADE,
        SalesRetailId UNIQUEIDENTIFIER REFERENCES SalesRetail(Id) ON DELETE SET NULL,
        SalesWholesaleId UNIQUEIDENTIFIER REFERENCES SalesWholesale(Id) ON DELETE SET NULL,
        InvoiceNumber NVARCHAR(100),
        InvoiceDate DATE,
        InvoiceAmount DECIMAL(18,2),
        PaidAmount DECIMAL(18,2),
        Outstanding DECIMAL(18,2),
        AllocationAmount DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- SUPPLIER PAYMENTS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SupplierPayments')
BEGIN
    CREATE TABLE SupplierPayments (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        PaymentNumber NVARCHAR(100) NOT NULL UNIQUE,
        PaymentDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        SupplierId UNIQUEIDENTIFIER NOT NULL REFERENCES Suppliers(Id),
        PaymentMethod NVARCHAR(50) NOT NULL,
        ReferenceNumber NVARCHAR(100),
        ChequeNumber NVARCHAR(100),
        ChequeStatus NVARCHAR(50) DEFAULT 'received',
        TotalPaymentAmount DECIMAL(18,2) NOT NULL,
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- SUPPLIER PAYMENT ALLOCATIONS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SupplierPaymentAllocations')
BEGIN
    CREATE TABLE SupplierPaymentAllocations (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        SupplierPaymentId UNIQUEIDENTIFIER NOT NULL REFERENCES SupplierPayments(Id) ON DELETE CASCADE,
        PurchaseGrnId UNIQUEIDENTIFIER REFERENCES PurchaseGrns(Id) ON DELETE SET NULL,
        InvoiceNumber NVARCHAR(100),
        InvoiceDate DATE,
        InvoiceAmount DECIMAL(18,2),
        PaidAmount DECIMAL(18,2),
        Outstanding DECIMAL(18,2),
        AllocationAmount DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- CUSTOMER OPENING BALANCES TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'CustomerOpeningBalances')
BEGIN
    CREATE TABLE CustomerOpeningBalances (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        EntryNumber NVARCHAR(100) NOT NULL UNIQUE,
        EntryDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        CustomerId UNIQUEIDENTIFIER NOT NULL REFERENCES Customers(Id),
        Amount DECIMAL(18,2) NOT NULL,
        BalanceType NVARCHAR(50) NOT NULL,
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- SUPPLIER OPENING BALANCES TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SupplierOpeningBalances')
BEGIN
    CREATE TABLE SupplierOpeningBalances (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        EntryNumber NVARCHAR(100) NOT NULL UNIQUE,
        EntryDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        SupplierId UNIQUEIDENTIFIER NOT NULL REFERENCES Suppliers(Id),
        Amount DECIMAL(18,2) NOT NULL,
        BalanceType NVARCHAR(50) NOT NULL,
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- QUOTATIONS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Quotations')
BEGIN
    CREATE TABLE Quotations (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        QuotationNumber NVARCHAR(100) NOT NULL UNIQUE,
        QuotationDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        CustomerId UNIQUEIDENTIFIER NOT NULL REFERENCES Customers(Id),
        StoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        ValidUntil DATE NOT NULL,
        Subtotal DECIMAL(18,2) DEFAULT 0,
        Discount DECIMAL(18,2) DEFAULT 0,
        Tax DECIMAL(18,2) DEFAULT 0,
        TotalAmount DECIMAL(18,2) DEFAULT 0,
        Status NVARCHAR(50) DEFAULT 'active',
        TermsConditions NVARCHAR(MAX),
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- QUOTATION ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'QuotationItems')
BEGIN
    CREATE TABLE QuotationItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        QuotationId UNIQUEIDENTIFIER NOT NULL REFERENCES Quotations(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        BatchNo NVARCHAR(100),
        Quantity DECIMAL(18,2) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        DiscountPercent DECIMAL(5,2) DEFAULT 0,
        DiscountValue DECIMAL(18,2) DEFAULT 0,
        TaxValue DECIMAL(18,2) DEFAULT 0,
        NetValue DECIMAL(18,2) NOT NULL,
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- ITEM DISPATCH NOTES TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ItemDispatchNotes')
BEGIN
    CREATE TABLE ItemDispatchNotes (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        DispatchNumber NVARCHAR(100) NOT NULL UNIQUE,
        DispatchDate DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        FromStoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        ToStoreId UNIQUEIDENTIFIER NOT NULL REFERENCES Stores(Id),
        Status NVARCHAR(50) NOT NULL DEFAULT 'pending',
        TotalItems INT DEFAULT 0,
        TotalQuantity DECIMAL(18,2) DEFAULT 0,
        Description NVARCHAR(500),
        Notes NVARCHAR(500),
        EmployeeId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        IsActive BIT DEFAULT 1,
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- ITEM DISPATCH ITEMS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ItemDispatchItems')
BEGIN
    CREATE TABLE ItemDispatchItems (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        DispatchId UNIQUEIDENTIFIER NOT NULL REFERENCES ItemDispatchNotes(Id) ON DELETE CASCADE,
        ItemId UNIQUEIDENTIFIER NOT NULL REFERENCES Items(Id),
        Quantity DECIMAL(18,2) NOT NULL,
        BatchNo NVARCHAR(100),
        BatchExpiry DATE,
        CostPrice DECIMAL(18,2) NOT NULL,
        RetailPrice DECIMAL(18,2) NOT NULL,
        WholesalePrice DECIMAL(18,2) NOT NULL,
        UnitOfMeasure NVARCHAR(50),
        DispatchValue DECIMAL(18,2) NOT NULL DEFAULT 0,
        Remarks NVARCHAR(500),
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- AUDIT LOGS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLogs')
BEGIN
    CREATE TABLE AuditLogs (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        UserId UNIQUEIDENTIFIER REFERENCES Employees(Id) ON DELETE SET NULL,
        Action NVARCHAR(50) NOT NULL,
        TableName NVARCHAR(100),
        RecordId UNIQUEIDENTIFIER,
        OldValues NVARCHAR(MAX),
        NewValues NVARCHAR(MAX),
        IpAddress NVARCHAR(50),
        UserAgent NVARCHAR(500),
        CreatedAt DATETIME2 DEFAULT GETDATE()
    );
    
    CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
    CREATE INDEX IX_AuditLogs_TableName ON AuditLogs(TableName);
    CREATE INDEX IX_AuditLogs_CreatedAt ON AuditLogs(CreatedAt);
END
GO

-- ============================================================================
-- SYSTEM SETTINGS TABLE
-- ============================================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SystemSettings')
BEGIN
    CREATE TABLE SystemSettings (
        Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
        SettingKey NVARCHAR(100) NOT NULL UNIQUE,
        SettingValue NVARCHAR(MAX),
        SettingType NVARCHAR(50),
        Description NVARCHAR(500),
        CreatedAt DATETIME2 DEFAULT GETDATE(),
        UpdatedAt DATETIME2 DEFAULT GETDATE()
    );
END
GO

-- ============================================================================
-- INSERT DEFAULT DATA
-- ============================================================================

-- Insert default store
IF NOT EXISTS (SELECT 1 FROM Stores WHERE Code = 'STORE001')
BEGIN
    INSERT INTO Stores (Code, Name, Address, Phone, Email)
    VALUES ('STORE001', 'Main Store', '123 Hardware Lane, Colombo', '+94 11 234 5678', 'store@hardware.lk');
END
GO

-- Insert admin employee (password: admin123)
IF NOT EXISTS (SELECT 1 FROM Employees WHERE EmployeeCode = 'admin')
BEGIN
    DECLARE @StoreId UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM Stores WHERE Code = 'STORE001');
    INSERT INTO Employees (Name, EmployeeCode, Role, PasswordHash, StoreId, IsActive)
    VALUES ('Administrator', 'admin', 'admin', 'admin123', @StoreId, 1);
END
GO

-- Insert Walk-in customer
IF NOT EXISTS (SELECT 1 FROM Customers WHERE Name = 'Walk-in')
BEGIN
    INSERT INTO Customers (Name, Type, IsActive)
    VALUES ('Walk-in', 'retail', 1);
END
GO

-- Insert sample categories
IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = 'Hardware Tools')
BEGIN
    INSERT INTO Categories (Name, Description) VALUES
    ('Hardware Tools', 'Various hardware tools'),
    ('Fasteners', 'Screws, nails, bolts'),
    ('Paints & Finishes', 'Paints and finishing materials'),
    ('Electrical', 'Electrical supplies and fixtures'),
    ('Plumbing', 'Plumbing materials and fixtures');
END
GO

PRINT 'Database schema created successfully!';
GO
