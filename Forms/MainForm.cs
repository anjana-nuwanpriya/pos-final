namespace HardwareShopPOS.Forms;

public partial class MainForm : Form
{
    private Button? _activeMenuButton;
    private Panel? _activeSubmenu;

    public MainForm()
    {
        InitializeComponent();
        SetupUI();
        LoadDashboard();
    }

    private void SetupUI()
    {
        lblUserName.Text = Program.CurrentUser?.Name ?? "User";
        lblStoreName.Text = Program.CurrentStore?.Name ?? "Store";
        SetActiveMenu(btnDashboard);
    }

    private void SetActiveMenu(Button button)
    {
        foreach (Control ctrl in panelMenu.Controls)
        {
            if (ctrl is Button btn && btn != btnLogout)
            {
                btn.BackColor = Color.FromArgb(37, 99, 235);
                btn.ForeColor = Color.White;
            }
        }
        button.BackColor = Color.White;
        button.ForeColor = Color.FromArgb(37, 99, 235);
        _activeMenuButton = button;
    }

    private void ShowSubmenu(Panel submenu)
    {
        if (_activeSubmenu != null) _activeSubmenu.Visible = false;
        if (_activeSubmenu == submenu) { _activeSubmenu = null; }
        else { submenu.Visible = true; _activeSubmenu = submenu; }
    }

    private void HideAllSubmenus()
    {
        panelMastersSubmenu.Visible = false;
        panelSalesSubmenu.Visible = false;
        panelPurchaseSubmenu.Visible = false;
        panelStockSubmenu.Visible = false;
        panelPaymentsSubmenu.Visible = false;
        panelReportsSubmenu.Visible = false;
        _activeSubmenu = null;
    }

    private void LoadFormInPanel(Form form)
    {
        panelContent.Controls.Clear();
        form.TopLevel = false;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Dock = DockStyle.Fill;
        panelContent.Controls.Add(form);
        form.Show();
    }

    private async void LoadDashboard()
    {
        HideAllSubmenus();
        SetActiveMenu(btnDashboard);
        panelContent.Controls.Clear();
        var dashboard = new DashboardControl();
        dashboard.Dock = DockStyle.Fill;
        panelContent.Controls.Add(dashboard);
        await dashboard.LoadDataAsync();
    }

    // ==================== MENU HANDLERS ====================
    private void btnDashboard_Click(object sender, EventArgs e) => LoadDashboard();
    
    private void btnMasters_Click(object sender, EventArgs e) { SetActiveMenu(btnMasters); ShowSubmenu(panelMastersSubmenu); }
    private void btnSales_Click(object sender, EventArgs e) { SetActiveMenu(btnSales); ShowSubmenu(panelSalesSubmenu); }
    private void btnPurchase_Click(object sender, EventArgs e) { SetActiveMenu(btnPurchase); ShowSubmenu(panelPurchaseSubmenu); }
    private void btnStock_Click(object sender, EventArgs e) { SetActiveMenu(btnStock); ShowSubmenu(panelStockSubmenu); }
    private void btnPayments_Click(object sender, EventArgs e) { SetActiveMenu(btnPayments); ShowSubmenu(panelPaymentsSubmenu); }
    private void btnReports_Click(object sender, EventArgs e) { SetActiveMenu(btnReports); ShowSubmenu(panelReportsSubmenu); }
    
    private void btnSettings_Click(object sender, EventArgs e) { HideAllSubmenus(); LoadFormInPanel(new SettingsForm()); }
    private void btnAuditLogs_Click(object sender, EventArgs e) { HideAllSubmenus(); LoadFormInPanel(new AuditLogsForm()); }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Are you sure you want to logout?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            Program.CurrentUser = null;
            this.Close();
        }
    }

    // ==================== MASTERS ====================
    private void btnSuppliers_Click(object sender, EventArgs e) => LoadFormInPanel(new SuppliersForm());
    private void btnCustomers_Click(object sender, EventArgs e) => LoadFormInPanel(new CustomersForm());
    private void btnItems_Click(object sender, EventArgs e) => LoadFormInPanel(new ItemsForm());
    private void btnStores_Click(object sender, EventArgs e) => LoadFormInPanel(new StoresForm());
    private void btnCategories_Click(object sender, EventArgs e) => LoadFormInPanel(new CategoriesForm());
    private void btnEmployees_Click(object sender, EventArgs e) => LoadFormInPanel(new EmployeesForm());
    private void btnSupplierOPBalance_Click(object sender, EventArgs e) => LoadFormInPanel(new SupplierOPBalanceForm());
    private void btnCustomerOPBalance_Click(object sender, EventArgs e) => LoadFormInPanel(new CustomerOPBalanceForm());

    // ==================== SALES ====================
    private void btnRetailSales_Click(object sender, EventArgs e) => LoadFormInPanel(new RetailSalesForm());
    private void btnWholesaleSales_Click(object sender, EventArgs e) => LoadFormInPanel(new WholesaleSalesForm());
    private void btnQuotations_Click(object sender, EventArgs e) => LoadFormInPanel(new QuotationsForm());
    private void btnSalesReturns_Click(object sender, EventArgs e) => LoadFormInPanel(new SalesReturnsForm());

    // ==================== PURCHASE ====================
    private void btnPurchaseOrders_Click(object sender, EventArgs e) => LoadFormInPanel(new PurchaseOrdersForm());
    private void btnGoodsReceived_Click(object sender, EventArgs e) => LoadFormInPanel(new GoodsReceivedForm());
    private void btnPurchaseReturns_Click(object sender, EventArgs e) => LoadFormInPanel(new PurchaseReturnsForm());

    // ==================== STOCK ====================
    private void btnOpeningStock_Click(object sender, EventArgs e) => LoadFormInPanel(new OpeningStockForm());
    private void btnCurrentStock_Click(object sender, EventArgs e) => LoadFormInPanel(new CurrentStockForm());
    private void btnAdjustments_Click(object sender, EventArgs e) => LoadFormInPanel(new AdjustmentsForm());
    private void btnDispatch_Click(object sender, EventArgs e) => LoadFormInPanel(new DispatchForm());

    // ==================== PAYMENTS ====================
    private void btnCustomerPayments_Click(object sender, EventArgs e) => LoadFormInPanel(new CustomerPaymentsForm());
    private void btnSupplierPayments_Click(object sender, EventArgs e) => LoadFormInPanel(new SupplierPaymentsForm());

    // ==================== REPORTS ====================
    private void btnDailySales_Click(object sender, EventArgs e) => LoadFormInPanel(new DailySalesReportForm());
    private void btnStockReport_Click(object sender, EventArgs e) => LoadFormInPanel(new StockReportForm());
    private void btnReceivablesAging_Click(object sender, EventArgs e) => LoadFormInPanel(new ReceivablesAgingForm());
    private void btnPayablesAging_Click(object sender, EventArgs e) => LoadFormInPanel(new PayablesAgingForm());

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F1: btnRetailSales_Click(this, EventArgs.Empty); return true;
            case Keys.F2: btnWholesaleSales_Click(this, EventArgs.Empty); return true;
            case Keys.F3: btnItems_Click(this, EventArgs.Empty); return true;
            case Keys.F4: btnCustomers_Click(this, EventArgs.Empty); return true;
            case Keys.F5: LoadDashboard(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
}

// ============================================================================
// ALL PLACEHOLDER FORMS IN SAME NAMESPACE
// ============================================================================

public partial class SettingsForm : Form
{
    public SettingsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Settings";
        this.BackColor = Color.FromArgb(245, 245, 245);
        var lbl = new Label { Text = "System Settings Form\nCompany Info, Prefixes, Printer Settings", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true };
        this.Controls.Add(lbl);
    }
}

public partial class AuditLogsForm : Form
{
    public AuditLogsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Audit Logs";
        this.BackColor = Color.FromArgb(245, 245, 245);
        var lbl = new Label { Text = "Audit Logs Viewer\nView all system activity", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true };
        this.Controls.Add(lbl);
    }
}

// Masters
public partial class SuppliersForm : Form
{
    public SuppliersForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Suppliers"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Suppliers Master Form\nAdd, Edit, Delete Suppliers", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class CustomersForm : Form
{
    public CustomersForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Customers"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Customers Master Form\nAdd, Edit, Delete Customers", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class ItemsForm : Form
{
    public ItemsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Items"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Items Master Form\nAdd, Edit, Delete Items", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class StoresForm : Form
{
    public StoresForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Stores"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Stores Master Form\nAdd, Edit, Delete Stores", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class CategoriesForm : Form
{
    public CategoriesForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Categories"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Categories Master Form\nAdd, Edit, Delete Categories", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class EmployeesForm : Form
{
    public EmployeesForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Employees"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Employees Master Form\nAdd, Edit, Delete Employees", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class SupplierOPBalanceForm : Form
{
    public SupplierOPBalanceForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Supplier Opening Balance"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Supplier Opening Balance Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class CustomerOPBalanceForm : Form
{
    public CustomerOPBalanceForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Customer Opening Balance"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Customer Opening Balance Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

// Sales
public partial class WholesaleSalesForm : Form
{
    public WholesaleSalesForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Wholesale Sales"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Wholesale Sales Form\nSimilar to Retail - Uses Wholesale Price", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class QuotationsForm : Form
{
    public QuotationsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Quotations"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Quotations Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class SalesReturnsForm : Form
{
    public SalesReturnsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Sales Returns"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Sales Returns Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

// Purchase
public partial class PurchaseOrdersForm : Form
{
    public PurchaseOrdersForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Purchase Orders"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Purchase Orders Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class GoodsReceivedForm : Form
{
    public GoodsReceivedForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Goods Received (GRN)"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Goods Received Note Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class PurchaseReturnsForm : Form
{
    public PurchaseReturnsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Purchase Returns"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Purchase Returns Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

// Stock
public partial class OpeningStockForm : Form
{
    public OpeningStockForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Opening Stock"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Opening Stock Entry Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class CurrentStockForm : Form
{
    public CurrentStockForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Current Stock"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Current Stock View", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class AdjustmentsForm : Form
{
    public AdjustmentsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Stock Adjustments"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Stock Adjustments Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class DispatchForm : Form
{
    public DispatchForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Item Dispatch"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Item Dispatch Form (Store to Store)", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

// Payments
public partial class CustomerPaymentsForm : Form
{
    public CustomerPaymentsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Customer Payments"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Customer Payments Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class SupplierPaymentsForm : Form
{
    public SupplierPaymentsForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Supplier Payments"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Supplier Payments Form", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

// Reports
public partial class DailySalesReportForm : Form
{
    public DailySalesReportForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Daily Sales Report"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Daily Sales Report", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class StockReportForm : Form
{
    public StockReportForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Stock Report"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Stock Report", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class ReceivablesAgingForm : Form
{
    public ReceivablesAgingForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Receivables Aging"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Receivables Aging Report", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}

public partial class PayablesAgingForm : Form
{
    public PayablesAgingForm() { InitializeComponent(); }
    private void InitializeComponent()
    {
        this.Text = "Payables Aging"; this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(new Label { Text = "Payables Aging Report", Font = new Font("Segoe UI", 14F), Location = new Point(50, 50), AutoSize = true });
    }
}
