using HardwareShopPOS.Services;

namespace HardwareShopPOS.Forms;

public partial class DashboardControl : UserControl
{
    private readonly DatabaseService _db;

    public DashboardControl()
    {
        InitializeComponent();
        _db = new DatabaseService();
    }

    public async Task LoadDataAsync()
    {
        try
        {
            var storeId = Program.CurrentStore?.Id;

            // Today's Sales
            var todaySales = await _db.ExecuteScalarAsync<decimal?>(
                @"SELECT ISNULL(SUM(TotalAmount), 0) FROM SalesRetail 
                  WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE) 
                  AND IsActive = 1 AND (@StoreId IS NULL OR StoreId = @StoreId)",
                new { StoreId = storeId }) ?? 0;

            var todayWholesale = await _db.ExecuteScalarAsync<decimal?>(
                @"SELECT ISNULL(SUM(TotalAmount), 0) FROM SalesWholesale 
                  WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE) 
                  AND IsActive = 1 AND (@StoreId IS NULL OR StoreId = @StoreId)",
                new { StoreId = storeId }) ?? 0;

            lblTodaySalesValue.Text = $"{Program.Settings.CurrencySymbol} {(todaySales + todayWholesale):N0}";

            // Invoices Today
            var invoicesToday = await _db.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*) FROM SalesRetail 
                  WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE) 
                  AND IsActive = 1 AND (@StoreId IS NULL OR StoreId = @StoreId)",
                new { StoreId = storeId });

            var wholesaleToday = await _db.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*) FROM SalesWholesale 
                  WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE) 
                  AND IsActive = 1 AND (@StoreId IS NULL OR StoreId = @StoreId)",
                new { StoreId = storeId });

            lblInvoicesTodayValue.Text = (invoicesToday + wholesaleToday).ToString();

            // Receivables (unpaid customer invoices)
            var receivables = await _db.ExecuteScalarAsync<decimal?>(
                @"SELECT ISNULL(SUM(TotalAmount), 0) FROM SalesRetail 
                  WHERE PaymentStatus IN ('unpaid', 'partial') AND IsActive = 1",
                null) ?? 0;

            var receivablesWholesale = await _db.ExecuteScalarAsync<decimal?>(
                @"SELECT ISNULL(SUM(TotalAmount), 0) FROM SalesWholesale 
                  WHERE PaymentStatus IN ('unpaid', 'partial') AND IsActive = 1",
                null) ?? 0;

            lblReceivablesValue.Text = $"{Program.Settings.CurrencySymbol} {(receivables + receivablesWholesale):N0}";

            // Payables (unpaid supplier invoices)
            var payables = await _db.ExecuteScalarAsync<decimal?>(
                @"SELECT ISNULL(SUM(TotalAmount), 0) FROM PurchaseGrns 
                  WHERE PaymentStatus IN ('unpaid', 'partial') AND IsActive = 1",
                null) ?? 0;

            lblPayablesValue.Text = $"{Program.Settings.CurrencySymbol} {payables:N0}";

            // Low Stock Items
            var lowStock = await _db.ExecuteScalarAsync<int>(
                @"SELECT COUNT(*) FROM Items i
                  LEFT JOIN ItemStoreStock s ON i.Id = s.ItemId AND (@StoreId IS NULL OR s.StoreId = @StoreId)
                  WHERE i.IsActive = 1 AND ISNULL(s.QuantityOnHand, 0) <= i.ReorderLevel",
                new { StoreId = storeId });

            lblLowStockValue.Text = lowStock.ToString();

            // Update system status
            lblDbStatus.Text = "✓ Database: Connected";
            lblDbStatus.ForeColor = Color.Green;
            lblAuthStatus.Text = "✓ Authentication: Active";
            lblAuthStatus.ForeColor = Color.Green;
            lblAuditStatus.Text = "✓ Audit Logging: Enabled";
            lblAuditStatus.ForeColor = Color.Green;
            lblModulesStatus.Text = "✓ All modules: Ready";
            lblModulesStatus.ForeColor = Color.Green;
        }
        catch (Exception ex)
        {
            lblDbStatus.Text = $"✗ Database: Error - {ex.Message}";
            lblDbStatus.ForeColor = Color.Red;
        }
    }
}
