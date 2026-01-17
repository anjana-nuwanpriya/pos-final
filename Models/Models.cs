namespace HardwareShopPOS;

// ============================================================================
// STORE
// ============================================================================
public class Store
{
    public Guid Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public override string ToString() => Name;
}

// ============================================================================
// EMPLOYEE
// ============================================================================
public class Employee
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? EmployeeCode { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string Role { get; set; } = "staff";
    public string? PasswordHash { get; set; }
    public Guid? StoreId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Store? Store { get; set; }

    public override string ToString() => Name;
}

// ============================================================================
// CATEGORY
// ============================================================================
public class Category
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public override string ToString() => Name;
}

// ============================================================================
// ITEM
// ============================================================================
public class Item
{
    public Guid Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
    public decimal CostPrice { get; set; }
    public decimal RetailPrice { get; set; }
    public decimal WholesalePrice { get; set; }
    public string UnitOfMeasure { get; set; } = "piece";
    public string? Barcode { get; set; }
    public string? HsnCode { get; set; }
    public int ReorderLevel { get; set; } = 10;
    public string TaxMethod { get; set; } = "exclusive";
    public decimal TaxRate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation & Calculated
    public Category? Category { get; set; }
    public decimal CurrentStock { get; set; }

    public override string ToString() => $"{Code} - {Name}";
}

// ============================================================================
// ITEM STORE STOCK
// ============================================================================
public class ItemStoreStock
{
    public Guid Id { get; set; }
    public Guid ItemId { get; set; }
    public Guid StoreId { get; set; }
    public decimal QuantityOnHand { get; set; }
    public decimal ReservedQuantity { get; set; }
    public DateTime? LastRestockDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
    public Store? Store { get; set; }
}

// ============================================================================
// CUSTOMER
// ============================================================================
public class Customer
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "retail";
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? TaxNumber { get; set; }
    public decimal CreditLimit { get; set; }
    public DateTime? CustomerSinceDate { get; set; }
    public decimal OpeningBalance { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Calculated
    public decimal CurrentBalance { get; set; }

    public override string ToString() => Name;
}

// ============================================================================
// SUPPLIER
// ============================================================================
public class Supplier
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string? TaxNumber { get; set; }
    public string? PaymentTerms { get; set; }
    public decimal OpeningBalance { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Calculated
    public decimal CurrentBalance { get; set; }

    public override string ToString() => Name;
}

// ============================================================================
// SALES RETAIL
// ============================================================================
public class SalesRetail
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public DateTime InvoiceDate { get; set; }
    public DateTime SaleDate { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? EmployeeId { get; set; }
    public string? PaymentMethod { get; set; }
    public string PaymentStatus { get; set; } = "unpaid";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
    public Store? Store { get; set; }
    public Employee? Employee { get; set; }
    public List<SalesRetailItem> Items { get; set; } = new();
}

// ============================================================================
// SALES RETAIL ITEM
// ============================================================================
public class SalesRetailItem
{
    public Guid Id { get; set; }
    public Guid SalesRetailId { get; set; }
    public Guid ItemId { get; set; }
    public string? BatchNo { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal TaxValue { get; set; }
    public decimal NetValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }

    // Display properties
    public string ItemCode => Item?.Code ?? "";
    public string ItemName => Item?.Name ?? "";
}

// ============================================================================
// SALES WHOLESALE
// ============================================================================
public class SalesWholesale
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public DateTime InvoiceDate { get; set; }
    public DateTime SaleDate { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? EmployeeId { get; set; }
    public string? PaymentMethod { get; set; }
    public string PaymentStatus { get; set; } = "unpaid";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
    public Store? Store { get; set; }
    public Employee? Employee { get; set; }
    public List<SalesWholesaleItem> Items { get; set; } = new();
}

// ============================================================================
// SALES WHOLESALE ITEM
// ============================================================================
public class SalesWholesaleItem
{
    public Guid Id { get; set; }
    public Guid SalesWholesaleId { get; set; }
    public Guid ItemId { get; set; }
    public string? BatchNo { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal TaxValue { get; set; }
    public decimal NetValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }

    // Display properties
    public string ItemCode => Item?.Code ?? "";
    public string ItemName => Item?.Name ?? "";
}

// ============================================================================
// PURCHASE ORDER
// ============================================================================
public class PurchaseOrder
{
    public Guid Id { get; set; }
    public string PoNumber { get; set; } = "";
    public DateTime PoDate { get; set; }
    public Guid SupplierId { get; set; }
    public Guid StoreId { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public string Status { get; set; } = "pending";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Supplier? Supplier { get; set; }
    public Store? Store { get; set; }
    public List<PurchaseOrderItem> Items { get; set; } = new();
}

// ============================================================================
// PURCHASE ORDER ITEM
// ============================================================================
public class PurchaseOrderItem
{
    public Guid Id { get; set; }
    public Guid PurchaseOrderId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal NetValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// PURCHASE GRN (Goods Received Note)
// ============================================================================
public class PurchaseGrn
{
    public Guid Id { get; set; }
    public string GrnNumber { get; set; } = "";
    public DateTime GrnDate { get; set; }
    public Guid SupplierId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? PurchaseOrderId { get; set; }
    public string? SupplierInvoiceNumber { get; set; }
    public DateTime? SupplierInvoiceDate { get; set; }
    public string PaymentStatus { get; set; } = "unpaid";
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Supplier? Supplier { get; set; }
    public Store? Store { get; set; }
    public List<PurchaseGrnItem> Items { get; set; } = new();
}

// ============================================================================
// PURCHASE GRN ITEM
// ============================================================================
public class PurchaseGrnItem
{
    public Guid Id { get; set; }
    public Guid PurchaseGrnId { get; set; }
    public Guid ItemId { get; set; }
    public decimal? OrderedQty { get; set; }
    public string? BatchNo { get; set; }
    public DateTime? BatchExpiry { get; set; }
    public decimal ReceivedQty { get; set; }
    public decimal CostPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal NetValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// CUSTOMER PAYMENT
// ============================================================================
public class CustomerPayment
{
    public Guid Id { get; set; }
    public string ReceiptNumber { get; set; } = "";
    public DateTime PaymentDate { get; set; }
    public Guid CustomerId { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string? ReferenceNumber { get; set; }
    public string? ChequeNumber { get; set; }
    public string ChequeStatus { get; set; } = "received";
    public decimal TotalPaymentAmount { get; set; }
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
    public List<CustomerPaymentAllocation> Allocations { get; set; } = new();
}

// ============================================================================
// CUSTOMER PAYMENT ALLOCATION
// ============================================================================
public class CustomerPaymentAllocation
{
    public Guid Id { get; set; }
    public Guid CustomerPaymentId { get; set; }
    public Guid? SalesRetailId { get; set; }
    public Guid? SalesWholesaleId { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public decimal? InvoiceAmount { get; set; }
    public decimal? PaidAmount { get; set; }
    public decimal? Outstanding { get; set; }
    public decimal AllocationAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ============================================================================
// SUPPLIER PAYMENT
// ============================================================================
public class SupplierPayment
{
    public Guid Id { get; set; }
    public string PaymentNumber { get; set; } = "";
    public DateTime PaymentDate { get; set; }
    public Guid SupplierId { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string? ReferenceNumber { get; set; }
    public string? ChequeNumber { get; set; }
    public string ChequeStatus { get; set; } = "received";
    public decimal TotalPaymentAmount { get; set; }
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Supplier? Supplier { get; set; }
    public List<SupplierPaymentAllocation> Allocations { get; set; } = new();
}

// ============================================================================
// SUPPLIER PAYMENT ALLOCATION
// ============================================================================
public class SupplierPaymentAllocation
{
    public Guid Id { get; set; }
    public Guid SupplierPaymentId { get; set; }
    public Guid? PurchaseGrnId { get; set; }
    public string? InvoiceNumber { get; set; }
    public DateTime? InvoiceDate { get; set; }
    public decimal? InvoiceAmount { get; set; }
    public decimal? PaidAmount { get; set; }
    public decimal? Outstanding { get; set; }
    public decimal AllocationAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ============================================================================
// QUOTATION
// ============================================================================
public class Quotation
{
    public Guid Id { get; set; }
    public string QuotationNumber { get; set; } = "";
    public DateTime QuotationDate { get; set; }
    public Guid CustomerId { get; set; }
    public Guid StoreId { get; set; }
    public DateTime ValidUntil { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "active";
    public string? TermsConditions { get; set; }
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
    public Store? Store { get; set; }
    public List<QuotationItem> Items { get; set; } = new();
}

// ============================================================================
// QUOTATION ITEM
// ============================================================================
public class QuotationItem
{
    public Guid Id { get; set; }
    public Guid QuotationId { get; set; }
    public Guid ItemId { get; set; }
    public string? BatchNo { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal TaxValue { get; set; }
    public decimal NetValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// SALES RETURN
// ============================================================================
public class SalesReturn
{
    public Guid Id { get; set; }
    public string ReturnNumber { get; set; } = "";
    public DateTime ReturnDate { get; set; }
    public Guid CustomerId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? SalesRetailId { get; set; }
    public string ReturnReason { get; set; } = "";
    public string? RefundMethod { get; set; }
    public decimal TotalRefundAmount { get; set; }
    public string? Description { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
    public Store? Store { get; set; }
    public List<SalesReturnItem> Items { get; set; } = new();
}

// ============================================================================
// SALES RETURN ITEM
// ============================================================================
public class SalesReturnItem
{
    public Guid Id { get; set; }
    public Guid SalesReturnId { get; set; }
    public Guid ItemId { get; set; }
    public string? BatchNo { get; set; }
    public decimal? OriginalQty { get; set; }
    public decimal ReturnQty { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal RefundValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// PURCHASE RETURN
// ============================================================================
public class PurchaseReturn
{
    public Guid Id { get; set; }
    public string ReturnNumber { get; set; } = "";
    public DateTime ReturnDate { get; set; }
    public Guid SupplierId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? GrnReferenceId { get; set; }
    public string ReturnReason { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public string? Description { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Supplier? Supplier { get; set; }
    public Store? Store { get; set; }
    public List<PurchaseReturnItem> Items { get; set; } = new();
}

// ============================================================================
// PURCHASE RETURN ITEM
// ============================================================================
public class PurchaseReturnItem
{
    public Guid Id { get; set; }
    public Guid PurchaseReturnId { get; set; }
    public Guid ItemId { get; set; }
    public string? BatchNo { get; set; }
    public decimal? AvailableQty { get; set; }
    public decimal ReturnQty { get; set; }
    public decimal CostPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal NetValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// STOCK ADJUSTMENT
// ============================================================================
public class StockAdjustment
{
    public Guid Id { get; set; }
    public string AdjustmentNumber { get; set; } = "";
    public DateTime AdjustmentDate { get; set; }
    public Guid StoreId { get; set; }
    public string? Description { get; set; }
    public string? Reason { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Store? Store { get; set; }
    public List<StockAdjustmentItem> Items { get; set; } = new();
}

// ============================================================================
// STOCK ADJUSTMENT ITEM
// ============================================================================
public class StockAdjustmentItem
{
    public Guid Id { get; set; }
    public Guid StockAdjustmentId { get; set; }
    public Guid ItemId { get; set; }
    public string? BatchNo { get; set; }
    public decimal? CurrentStock { get; set; }
    public decimal AdjustmentQty { get; set; }
    public string? AdjustmentReason { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// OPENING STOCK ENTRY
// ============================================================================
public class OpeningStockEntry
{
    public Guid Id { get; set; }
    public string RefNumber { get; set; } = "";
    public DateTime EntryDate { get; set; }
    public Guid StoreId { get; set; }
    public Guid? SupplierId { get; set; }
    public string? Description { get; set; }
    public decimal TotalValue { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal NetTotal { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Store? Store { get; set; }
    public Supplier? Supplier { get; set; }
    public List<OpeningStockItem> Items { get; set; } = new();
}

// ============================================================================
// OPENING STOCK ITEM
// ============================================================================
public class OpeningStockItem
{
    public Guid Id { get; set; }
    public Guid OpeningStockEntryId { get; set; }
    public Guid ItemId { get; set; }
    public string? BatchNo { get; set; }
    public DateTime? BatchExpiry { get; set; }
    public decimal Quantity { get; set; }
    public decimal CostPrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal NetValue { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// ITEM DISPATCH NOTE
// ============================================================================
public class ItemDispatchNote
{
    public Guid Id { get; set; }
    public string DispatchNumber { get; set; } = "";
    public DateTime DispatchDate { get; set; }
    public Guid FromStoreId { get; set; }
    public Guid ToStoreId { get; set; }
    public string Status { get; set; } = "pending";
    public int TotalItems { get; set; }
    public decimal TotalQuantity { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Store? FromStore { get; set; }
    public Store? ToStore { get; set; }
    public List<ItemDispatchItem> Items { get; set; } = new();
}

// ============================================================================
// ITEM DISPATCH ITEM
// ============================================================================
public class ItemDispatchItem
{
    public Guid Id { get; set; }
    public Guid DispatchId { get; set; }
    public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public string? BatchNo { get; set; }
    public DateTime? BatchExpiry { get; set; }
    public decimal CostPrice { get; set; }
    public decimal RetailPrice { get; set; }
    public decimal WholesalePrice { get; set; }
    public string? UnitOfMeasure { get; set; }
    public decimal DispatchValue { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Item? Item { get; set; }
}

// ============================================================================
// AUDIT LOG
// ============================================================================
public class AuditLog
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public string Action { get; set; } = "";
    public string? TableName { get; set; }
    public Guid? RecordId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public Employee? User { get; set; }
}

// ============================================================================
// SYSTEM SETTING
// ============================================================================
public class SystemSetting
{
    public Guid Id { get; set; }
    public string SettingKey { get; set; } = "";
    public string? SettingValue { get; set; }
    public string? SettingType { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// ============================================================================
// CUSTOMER OPENING BALANCE
// ============================================================================
public class CustomerOpeningBalance
{
    public Guid Id { get; set; }
    public string EntryNumber { get; set; } = "";
    public DateTime EntryDate { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Amount { get; set; }
    public string BalanceType { get; set; } = "";
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Customer? Customer { get; set; }
}

// ============================================================================
// SUPPLIER OPENING BALANCE
// ============================================================================
public class SupplierOpeningBalance
{
    public Guid Id { get; set; }
    public string EntryNumber { get; set; } = "";
    public DateTime EntryDate { get; set; }
    public Guid SupplierId { get; set; }
    public decimal Amount { get; set; }
    public string BalanceType { get; set; } = "";
    public string? Notes { get; set; }
    public Guid? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public Supplier? Supplier { get; set; }
}
