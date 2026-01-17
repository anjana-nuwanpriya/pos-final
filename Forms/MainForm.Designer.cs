namespace HardwareShopPOS.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.panelSidebar = new Panel();
        this.panelMenu = new Panel();
        this.panelHeader = new Panel();
        this.panelContent = new Panel();
        this.panelTopBar = new Panel();
        
        // Header controls
        this.lblTitle = new Label();
        this.lblSubtitle = new Label();
        
        // Menu buttons
        this.btnDashboard = new Button();
        this.btnMasters = new Button();
        this.btnSales = new Button();
        this.btnPurchase = new Button();
        this.btnStock = new Button();
        this.btnPayments = new Button();
        this.btnReports = new Button();
        this.btnSettings = new Button();
        this.btnAuditLogs = new Button();
        this.btnLogout = new Button();

        // Submenus
        this.panelMastersSubmenu = new Panel();
        this.panelSalesSubmenu = new Panel();
        this.panelPurchaseSubmenu = new Panel();
        this.panelStockSubmenu = new Panel();
        this.panelPaymentsSubmenu = new Panel();
        this.panelReportsSubmenu = new Panel();

        // Masters submenu buttons
        this.btnSuppliers = new Button();
        this.btnCustomers = new Button();
        this.btnItems = new Button();
        this.btnStores = new Button();
        this.btnCategories = new Button();
        this.btnEmployees = new Button();
        this.btnSupplierOPBalance = new Button();
        this.btnCustomerOPBalance = new Button();

        // Sales submenu buttons
        this.btnRetailSales = new Button();
        this.btnWholesaleSales = new Button();
        this.btnQuotations = new Button();
        this.btnSalesReturns = new Button();

        // Purchase submenu buttons
        this.btnPurchaseOrders = new Button();
        this.btnGoodsReceived = new Button();
        this.btnPurchaseReturns = new Button();

        // Stock submenu buttons
        this.btnOpeningStock = new Button();
        this.btnCurrentStock = new Button();
        this.btnAdjustments = new Button();
        this.btnDispatch = new Button();

        // Payments submenu buttons
        this.btnCustomerPayments = new Button();
        this.btnSupplierPayments = new Button();

        // Reports submenu buttons
        this.btnDailySales = new Button();
        this.btnStockReport = new Button();
        this.btnReceivablesAging = new Button();
        this.btnPayablesAging = new Button();

        // TopBar controls
        this.lblUserName = new Label();
        this.lblStoreName = new Label();

        this.panelSidebar.SuspendLayout();
        this.panelHeader.SuspendLayout();
        this.panelMenu.SuspendLayout();
        this.panelTopBar.SuspendLayout();
        this.SuspendLayout();

        // ==================== SIDEBAR ====================
        this.panelSidebar.BackColor = Color.FromArgb(37, 99, 235);
        this.panelSidebar.Controls.Add(this.panelMenu);
        this.panelSidebar.Controls.Add(this.panelHeader);
        this.panelSidebar.Dock = DockStyle.Left;
        this.panelSidebar.Location = new Point(0, 0);
        this.panelSidebar.Name = "panelSidebar";
        this.panelSidebar.Size = new Size(200, 700);
        this.panelSidebar.TabIndex = 0;

        // ==================== HEADER ====================
        this.panelHeader.Controls.Add(this.lblSubtitle);
        this.panelHeader.Controls.Add(this.lblTitle);
        this.panelHeader.Dock = DockStyle.Top;
        this.panelHeader.Location = new Point(0, 0);
        this.panelHeader.Name = "panelHeader";
        this.panelHeader.Padding = new Padding(15, 15, 15, 10);
        this.panelHeader.Size = new Size(200, 70);
        this.panelHeader.TabIndex = 0;

        this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.White;
        this.lblTitle.Location = new Point(15, 15);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(170, 25);
        this.lblTitle.Text = "Hardware Shop";

        this.lblSubtitle.Font = new Font("Segoe UI", 9F);
        this.lblSubtitle.ForeColor = Color.FromArgb(200, 220, 255);
        this.lblSubtitle.Location = new Point(15, 42);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(170, 20);
        this.lblSubtitle.Text = "Management System";

        // ==================== MENU PANEL ====================
        this.panelMenu.AutoScroll = true;
        this.panelMenu.Dock = DockStyle.Fill;
        this.panelMenu.Location = new Point(0, 70);
        this.panelMenu.Name = "panelMenu";
        this.panelMenu.Size = new Size(200, 630);
        this.panelMenu.TabIndex = 1;

        int menuY = 5;
        int menuHeight = 35;
        int submenuItemHeight = 30;

        // Dashboard
        SetupMenuButton(btnDashboard, "  📊  Dashboard", menuY);
        btnDashboard.Click += btnDashboard_Click;
        menuY += menuHeight + 5;

        // Masters
        SetupMenuButton(btnMasters, "  1. Masters  ▼", menuY);
        btnMasters.Click += btnMasters_Click;
        menuY += menuHeight;

        // Masters Submenu
        this.panelMastersSubmenu.Location = new Point(0, menuY);
        this.panelMastersSubmenu.Size = new Size(200, submenuItemHeight * 8);
        this.panelMastersSubmenu.Visible = false;
        SetupSubmenuButton(btnSuppliers, "     Suppliers", 0, panelMastersSubmenu);
        btnSuppliers.Click += btnSuppliers_Click;
        SetupSubmenuButton(btnCustomers, "     Customers", submenuItemHeight, panelMastersSubmenu);
        btnCustomers.Click += btnCustomers_Click;
        SetupSubmenuButton(btnItems, "     Items", submenuItemHeight * 2, panelMastersSubmenu);
        btnItems.Click += btnItems_Click;
        SetupSubmenuButton(btnStores, "     Stores", submenuItemHeight * 3, panelMastersSubmenu);
        btnStores.Click += btnStores_Click;
        SetupSubmenuButton(btnCategories, "     Categories", submenuItemHeight * 4, panelMastersSubmenu);
        btnCategories.Click += btnCategories_Click;
        SetupSubmenuButton(btnEmployees, "     Employees", submenuItemHeight * 5, panelMastersSubmenu);
        btnEmployees.Click += btnEmployees_Click;
        SetupSubmenuButton(btnSupplierOPBalance, "     Supplier OP Balance", submenuItemHeight * 6, panelMastersSubmenu);
        btnSupplierOPBalance.Click += btnSupplierOPBalance_Click;
        SetupSubmenuButton(btnCustomerOPBalance, "     Customer OP Balance", submenuItemHeight * 7, panelMastersSubmenu);
        btnCustomerOPBalance.Click += btnCustomerOPBalance_Click;
        panelMenu.Controls.Add(panelMastersSubmenu);
        menuY += 5;

        // Sales
        SetupMenuButton(btnSales, "  2. Sales  ▼", menuY);
        btnSales.Click += btnSales_Click;
        menuY += menuHeight;

        // Sales Submenu
        this.panelSalesSubmenu.Location = new Point(0, menuY);
        this.panelSalesSubmenu.Size = new Size(200, submenuItemHeight * 4);
        this.panelSalesSubmenu.Visible = false;
        SetupSubmenuButton(btnRetailSales, "     Retail Sales", 0, panelSalesSubmenu);
        btnRetailSales.Click += btnRetailSales_Click;
        SetupSubmenuButton(btnWholesaleSales, "     Wholesale Sales", submenuItemHeight, panelSalesSubmenu);
        btnWholesaleSales.Click += btnWholesaleSales_Click;
        SetupSubmenuButton(btnQuotations, "     Quotations", submenuItemHeight * 2, panelSalesSubmenu);
        btnQuotations.Click += btnQuotations_Click;
        SetupSubmenuButton(btnSalesReturns, "     Sales Returns", submenuItemHeight * 3, panelSalesSubmenu);
        btnSalesReturns.Click += btnSalesReturns_Click;
        panelMenu.Controls.Add(panelSalesSubmenu);
        menuY += 5;

        // Purchase
        SetupMenuButton(btnPurchase, "  3. Purchase  ▼", menuY);
        btnPurchase.Click += btnPurchase_Click;
        menuY += menuHeight;

        // Purchase Submenu
        this.panelPurchaseSubmenu.Location = new Point(0, menuY);
        this.panelPurchaseSubmenu.Size = new Size(200, submenuItemHeight * 3);
        this.panelPurchaseSubmenu.Visible = false;
        SetupSubmenuButton(btnPurchaseOrders, "     Purchase Orders", 0, panelPurchaseSubmenu);
        btnPurchaseOrders.Click += btnPurchaseOrders_Click;
        SetupSubmenuButton(btnGoodsReceived, "     Goods Received", submenuItemHeight, panelPurchaseSubmenu);
        btnGoodsReceived.Click += btnGoodsReceived_Click;
        SetupSubmenuButton(btnPurchaseReturns, "     Purchase Returns", submenuItemHeight * 2, panelPurchaseSubmenu);
        btnPurchaseReturns.Click += btnPurchaseReturns_Click;
        panelMenu.Controls.Add(panelPurchaseSubmenu);
        menuY += 5;

        // Stock Management
        SetupMenuButton(btnStock, "  4. Stock Management  ▼", menuY);
        btnStock.Click += btnStock_Click;
        menuY += menuHeight;

        // Stock Submenu
        this.panelStockSubmenu.Location = new Point(0, menuY);
        this.panelStockSubmenu.Size = new Size(200, submenuItemHeight * 4);
        this.panelStockSubmenu.Visible = false;
        SetupSubmenuButton(btnOpeningStock, "     Opening Stock", 0, panelStockSubmenu);
        btnOpeningStock.Click += btnOpeningStock_Click;
        SetupSubmenuButton(btnCurrentStock, "     Current Stock", submenuItemHeight, panelStockSubmenu);
        btnCurrentStock.Click += btnCurrentStock_Click;
        SetupSubmenuButton(btnAdjustments, "     Adjustments", submenuItemHeight * 2, panelStockSubmenu);
        btnAdjustments.Click += btnAdjustments_Click;
        SetupSubmenuButton(btnDispatch, "     Dispatch", submenuItemHeight * 3, panelStockSubmenu);
        btnDispatch.Click += btnDispatch_Click;
        panelMenu.Controls.Add(panelStockSubmenu);
        menuY += 5;

        // Payments
        SetupMenuButton(btnPayments, "  5. Payments  ▼", menuY);
        btnPayments.Click += btnPayments_Click;
        menuY += menuHeight;

        // Payments Submenu
        this.panelPaymentsSubmenu.Location = new Point(0, menuY);
        this.panelPaymentsSubmenu.Size = new Size(200, submenuItemHeight * 2);
        this.panelPaymentsSubmenu.Visible = false;
        SetupSubmenuButton(btnCustomerPayments, "     Customer Payments", 0, panelPaymentsSubmenu);
        btnCustomerPayments.Click += btnCustomerPayments_Click;
        SetupSubmenuButton(btnSupplierPayments, "     Supplier Payments", submenuItemHeight, panelPaymentsSubmenu);
        btnSupplierPayments.Click += btnSupplierPayments_Click;
        panelMenu.Controls.Add(panelPaymentsSubmenu);
        menuY += 5;

        // Reports
        SetupMenuButton(btnReports, "  6. Reports  ▼", menuY);
        btnReports.Click += btnReports_Click;
        menuY += menuHeight;

        // Reports Submenu
        this.panelReportsSubmenu.Location = new Point(0, menuY);
        this.panelReportsSubmenu.Size = new Size(200, submenuItemHeight * 4);
        this.panelReportsSubmenu.Visible = false;
        SetupSubmenuButton(btnDailySales, "     Daily Sales", 0, panelReportsSubmenu);
        btnDailySales.Click += btnDailySales_Click;
        SetupSubmenuButton(btnStockReport, "     Stock Report", submenuItemHeight, panelReportsSubmenu);
        btnStockReport.Click += btnStockReport_Click;
        SetupSubmenuButton(btnReceivablesAging, "     Receivables Aging", submenuItemHeight * 2, panelReportsSubmenu);
        btnReceivablesAging.Click += btnReceivablesAging_Click;
        SetupSubmenuButton(btnPayablesAging, "     Payables Aging", submenuItemHeight * 3, panelReportsSubmenu);
        btnPayablesAging.Click += btnPayablesAging_Click;
        panelMenu.Controls.Add(panelReportsSubmenu);
        menuY += 10;

        // Settings
        SetupMenuButton(btnSettings, "  ⚙  Settings", menuY);
        btnSettings.Click += btnSettings_Click;
        menuY += menuHeight + 5;

        // Audit Logs
        SetupMenuButton(btnAuditLogs, "  📋  Audit Logs", menuY);
        btnAuditLogs.Click += btnAuditLogs_Click;
        menuY += menuHeight + 20;

        // Logout
        this.btnLogout.BackColor = Color.FromArgb(220, 53, 69);
        this.btnLogout.FlatAppearance.BorderSize = 0;
        this.btnLogout.FlatStyle = FlatStyle.Flat;
        this.btnLogout.Font = new Font("Segoe UI", 9F);
        this.btnLogout.ForeColor = Color.White;
        this.btnLogout.Location = new Point(10, menuY);
        this.btnLogout.Size = new Size(180, 35);
        this.btnLogout.Text = "  🚪  Logout";
        this.btnLogout.TextAlign = ContentAlignment.MiddleLeft;
        this.btnLogout.Cursor = Cursors.Hand;
        this.btnLogout.Click += btnLogout_Click;
        panelMenu.Controls.Add(btnLogout);

        // ==================== TOP BAR ====================
        this.panelTopBar.BackColor = Color.White;
        this.panelTopBar.Dock = DockStyle.Top;
        this.panelTopBar.Location = new Point(200, 0);
        this.panelTopBar.Name = "panelTopBar";
        this.panelTopBar.Size = new Size(1080, 50);
        this.panelTopBar.TabIndex = 1;

        this.lblStoreName.Font = new Font("Segoe UI", 10F);
        this.lblStoreName.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblStoreName.Location = new Point(20, 15);
        this.lblStoreName.Name = "lblStoreName";
        this.lblStoreName.Size = new Size(300, 20);
        this.lblStoreName.Text = "Store Name";
        panelTopBar.Controls.Add(lblStoreName);

        this.lblUserName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.lblUserName.Font = new Font("Segoe UI", 10F);
        this.lblUserName.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblUserName.Location = new Point(880, 15);
        this.lblUserName.Name = "lblUserName";
        this.lblUserName.Size = new Size(180, 20);
        this.lblUserName.Text = "User Name";
        this.lblUserName.TextAlign = ContentAlignment.MiddleRight;
        panelTopBar.Controls.Add(lblUserName);

        // ==================== CONTENT PANEL ====================
        this.panelContent.BackColor = Color.FromArgb(245, 245, 245);
        this.panelContent.Dock = DockStyle.Fill;
        this.panelContent.Location = new Point(200, 50);
        this.panelContent.Name = "panelContent";
        this.panelContent.Padding = new Padding(20);
        this.panelContent.Size = new Size(1080, 650);
        this.panelContent.TabIndex = 2;

        // ==================== MAIN FORM ====================
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1280, 700);
        this.Controls.Add(this.panelContent);
        this.Controls.Add(this.panelTopBar);
        this.Controls.Add(this.panelSidebar);
        this.MinimumSize = new Size(1200, 650);
        this.Name = "MainForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Hardware Shop - Management System";
        this.WindowState = FormWindowState.Maximized;
        this.panelSidebar.ResumeLayout(false);
        this.panelHeader.ResumeLayout(false);
        this.panelMenu.ResumeLayout(false);
        this.panelTopBar.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private void SetupMenuButton(Button btn, string text, int y)
    {
        btn.BackColor = Color.FromArgb(37, 99, 235);
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 9F);
        btn.ForeColor = Color.White;
        btn.Location = new Point(0, y);
        btn.Size = new Size(200, 35);
        btn.Text = text;
        btn.TextAlign = ContentAlignment.MiddleLeft;
        btn.Cursor = Cursors.Hand;
        panelMenu.Controls.Add(btn);
    }

    private void SetupSubmenuButton(Button btn, string text, int y, Panel parent)
    {
        btn.BackColor = Color.FromArgb(30, 64, 175);
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 9F);
        btn.ForeColor = Color.FromArgb(200, 220, 255);
        btn.Location = new Point(0, y);
        btn.Size = new Size(200, 30);
        btn.Text = text;
        btn.TextAlign = ContentAlignment.MiddleLeft;
        btn.Cursor = Cursors.Hand;
        parent.Controls.Add(btn);
    }

    #endregion

    private Panel panelSidebar;
    private Panel panelHeader;
    private Panel panelMenu;
    private Panel panelContent;
    private Panel panelTopBar;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblUserName;
    private Label lblStoreName;
    
    // Menu buttons
    private Button btnDashboard;
    private Button btnMasters;
    private Button btnSales;
    private Button btnPurchase;
    private Button btnStock;
    private Button btnPayments;
    private Button btnReports;
    private Button btnSettings;
    private Button btnAuditLogs;
    private Button btnLogout;

    // Submenus
    private Panel panelMastersSubmenu;
    private Panel panelSalesSubmenu;
    private Panel panelPurchaseSubmenu;
    private Panel panelStockSubmenu;
    private Panel panelPaymentsSubmenu;
    private Panel panelReportsSubmenu;

    // Masters submenu
    private Button btnSuppliers;
    private Button btnCustomers;
    private Button btnItems;
    private Button btnStores;
    private Button btnCategories;
    private Button btnEmployees;
    private Button btnSupplierOPBalance;
    private Button btnCustomerOPBalance;

    // Sales submenu
    private Button btnRetailSales;
    private Button btnWholesaleSales;
    private Button btnQuotations;
    private Button btnSalesReturns;

    // Purchase submenu
    private Button btnPurchaseOrders;
    private Button btnGoodsReceived;
    private Button btnPurchaseReturns;

    // Stock submenu
    private Button btnOpeningStock;
    private Button btnCurrentStock;
    private Button btnAdjustments;
    private Button btnDispatch;

    // Payments submenu
    private Button btnCustomerPayments;
    private Button btnSupplierPayments;

    // Reports submenu
    private Button btnDailySales;
    private Button btnStockReport;
    private Button btnReceivablesAging;
    private Button btnPayablesAging;
}
