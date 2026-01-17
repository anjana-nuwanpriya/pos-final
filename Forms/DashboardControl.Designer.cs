namespace HardwareShopPOS.Forms;

partial class DashboardControl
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

    #region Component Designer generated code

    private void InitializeComponent()
    {
        this.panelHeader = new Panel();
        this.lblDashboardTitle = new Label();
        this.lblDashboardSubtitle = new Label();
        
        this.panelCards = new FlowLayoutPanel();
        this.panelTodaySales = new Panel();
        this.panelInvoicesToday = new Panel();
        this.panelReceivables = new Panel();
        this.panelPayables = new Panel();
        this.panelLowStock = new Panel();

        this.lblTodaySalesTitle = new Label();
        this.lblTodaySalesValue = new Label();
        this.lblInvoicesTodayTitle = new Label();
        this.lblInvoicesTodayValue = new Label();
        this.lblReceivablesTitle = new Label();
        this.lblReceivablesValue = new Label();
        this.lblPayablesTitle = new Label();
        this.lblPayablesValue = new Label();
        this.lblLowStockTitle = new Label();
        this.lblLowStockValue = new Label();

        this.panelQuickTips = new Panel();
        this.panelSystemStatus = new Panel();
        
        this.lblQuickTipsTitle = new Label();
        this.lblTip1 = new Label();
        this.lblTip2 = new Label();
        this.lblTip3 = new Label();
        this.lblTip4 = new Label();

        this.lblSystemStatusTitle = new Label();
        this.lblDbStatus = new Label();
        this.lblAuthStatus = new Label();
        this.lblAuditStatus = new Label();
        this.lblModulesStatus = new Label();

        this.SuspendLayout();

        // ==================== HEADER ====================
        this.panelHeader.BackColor = Color.FromArgb(37, 99, 235);
        this.panelHeader.Location = new Point(20, 20);
        this.panelHeader.Size = new Size(1000, 100);
        this.panelHeader.Padding = new Padding(25);

        this.lblDashboardTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        this.lblDashboardTitle.ForeColor = Color.White;
        this.lblDashboardTitle.Location = new Point(25, 20);
        this.lblDashboardTitle.Size = new Size(300, 35);
        this.lblDashboardTitle.Text = "📊 Dashboard";
        panelHeader.Controls.Add(lblDashboardTitle);

        this.lblDashboardSubtitle.Font = new Font("Segoe UI", 11F);
        this.lblDashboardSubtitle.ForeColor = Color.FromArgb(200, 220, 255);
        this.lblDashboardSubtitle.Location = new Point(25, 58);
        this.lblDashboardSubtitle.Size = new Size(400, 25);
        this.lblDashboardSubtitle.Text = "Welcome back! Here's your business overview.";
        panelHeader.Controls.Add(lblDashboardSubtitle);

        // ==================== CARDS ====================
        this.panelCards.Location = new Point(20, 135);
        this.panelCards.Size = new Size(1000, 120);
        this.panelCards.FlowDirection = FlowDirection.LeftToRight;
        this.panelCards.WrapContents = false;

        // Today's Sales Card
        SetupCard(panelTodaySales, Color.FromArgb(34, 197, 94), lblTodaySalesTitle, "Today's Sales", lblTodaySalesValue, "Rs. 0");
        panelCards.Controls.Add(panelTodaySales);

        // Invoices Today Card
        SetupCard(panelInvoicesToday, Color.FromArgb(59, 130, 246), lblInvoicesTodayTitle, "Invoices Today", lblInvoicesTodayValue, "0");
        panelCards.Controls.Add(panelInvoicesToday);

        // Receivables Card
        SetupCard(panelReceivables, Color.FromArgb(249, 115, 22), lblReceivablesTitle, "Receivables", lblReceivablesValue, "Rs. 0");
        panelCards.Controls.Add(panelReceivables);

        // Payables Card
        SetupCard(panelPayables, Color.FromArgb(168, 85, 247), lblPayablesTitle, "Payables", lblPayablesValue, "Rs. 0");
        panelCards.Controls.Add(panelPayables);

        // Low Stock Card
        SetupCard(panelLowStock, Color.FromArgb(239, 68, 68), lblLowStockTitle, "Low Stock Items", lblLowStockValue, "0");
        panelCards.Controls.Add(panelLowStock);

        // ==================== QUICK TIPS ====================
        this.panelQuickTips.BackColor = Color.White;
        this.panelQuickTips.Location = new Point(20, 270);
        this.panelQuickTips.Size = new Size(480, 180);
        this.panelQuickTips.Padding = new Padding(20);

        this.lblQuickTipsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblQuickTipsTitle.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblQuickTipsTitle.Location = new Point(20, 15);
        this.lblQuickTipsTitle.Size = new Size(200, 25);
        this.lblQuickTipsTitle.Text = "💡 Quick Tips";
        panelQuickTips.Controls.Add(lblQuickTipsTitle);

        this.lblTip1.Font = new Font("Segoe UI", 9F);
        this.lblTip1.ForeColor = Color.FromArgb(34, 197, 94);
        this.lblTip1.Location = new Point(20, 50);
        this.lblTip1.Size = new Size(440, 20);
        this.lblTip1.Text = "✓ Stock deducted immediately on invoice creation";
        panelQuickTips.Controls.Add(lblTip1);

        this.lblTip2.Font = new Font("Segoe UI", 9F);
        this.lblTip2.ForeColor = Color.FromArgb(59, 130, 246);
        this.lblTip2.Location = new Point(20, 75);
        this.lblTip2.Size = new Size(440, 20);
        this.lblTip2.Text = "✓ Payment status auto-updates based on allocations";
        panelQuickTips.Controls.Add(lblTip2);

        this.lblTip3.Font = new Font("Segoe UI", 9F);
        this.lblTip3.ForeColor = Color.FromArgb(34, 197, 94);
        this.lblTip3.Location = new Point(20, 100);
        this.lblTip3.Size = new Size(440, 20);
        this.lblTip3.Text = "✓ All transactions are immutable (use reversals)";
        panelQuickTips.Controls.Add(lblTip3);

        this.lblTip4.Font = new Font("Segoe UI", 9F);
        this.lblTip4.ForeColor = Color.FromArgb(59, 130, 246);
        this.lblTip4.Location = new Point(20, 125);
        this.lblTip4.Size = new Size(440, 20);
        this.lblTip4.Text = "✓ Every change is logged in audit trail";
        panelQuickTips.Controls.Add(lblTip4);

        // ==================== SYSTEM STATUS ====================
        this.panelSystemStatus.BackColor = Color.White;
        this.panelSystemStatus.Location = new Point(520, 270);
        this.panelSystemStatus.Size = new Size(500, 180);
        this.panelSystemStatus.Padding = new Padding(20);

        this.lblSystemStatusTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        this.lblSystemStatusTitle.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblSystemStatusTitle.Location = new Point(20, 15);
        this.lblSystemStatusTitle.Size = new Size(200, 25);
        this.lblSystemStatusTitle.Text = "☑ System Status";
        panelSystemStatus.Controls.Add(lblSystemStatusTitle);

        this.lblDbStatus.Font = new Font("Segoe UI", 9F);
        this.lblDbStatus.ForeColor = Color.Gray;
        this.lblDbStatus.Location = new Point(20, 50);
        this.lblDbStatus.Size = new Size(460, 20);
        this.lblDbStatus.Text = "✓ Database: Checking...";
        panelSystemStatus.Controls.Add(lblDbStatus);

        this.lblAuthStatus.Font = new Font("Segoe UI", 9F);
        this.lblAuthStatus.ForeColor = Color.Gray;
        this.lblAuthStatus.Location = new Point(20, 75);
        this.lblAuthStatus.Size = new Size(460, 20);
        this.lblAuthStatus.Text = "✓ Authentication: Checking...";
        panelSystemStatus.Controls.Add(lblAuthStatus);

        this.lblAuditStatus.Font = new Font("Segoe UI", 9F);
        this.lblAuditStatus.ForeColor = Color.Gray;
        this.lblAuditStatus.Location = new Point(20, 100);
        this.lblAuditStatus.Size = new Size(460, 20);
        this.lblAuditStatus.Text = "✓ Audit Logging: Checking...";
        panelSystemStatus.Controls.Add(lblAuditStatus);

        this.lblModulesStatus.Font = new Font("Segoe UI", 9F);
        this.lblModulesStatus.ForeColor = Color.Gray;
        this.lblModulesStatus.Location = new Point(20, 125);
        this.lblModulesStatus.Size = new Size(460, 20);
        this.lblModulesStatus.Text = "✓ All modules: Checking...";
        panelSystemStatus.Controls.Add(lblModulesStatus);

        // ==================== MAIN CONTROL ====================
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.FromArgb(245, 245, 245);
        this.Controls.Add(this.panelSystemStatus);
        this.Controls.Add(this.panelQuickTips);
        this.Controls.Add(this.panelCards);
        this.Controls.Add(this.panelHeader);
        this.Name = "DashboardControl";
        this.Size = new Size(1040, 600);
        this.ResumeLayout(false);
    }

    private void SetupCard(Panel panel, Color bgColor, Label titleLabel, string title, Label valueLabel, string value)
    {
        panel.BackColor = bgColor;
        panel.Size = new Size(185, 100);
        panel.Margin = new Padding(0, 0, 15, 0);
        panel.Padding = new Padding(15);

        titleLabel.Font = new Font("Segoe UI", 10F);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(15, 15);
        titleLabel.Size = new Size(155, 20);
        titleLabel.Text = title;
        panel.Controls.Add(titleLabel);

        valueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        valueLabel.ForeColor = Color.White;
        valueLabel.Location = new Point(15, 45);
        valueLabel.Size = new Size(155, 40);
        valueLabel.Text = value;
        panel.Controls.Add(valueLabel);
    }

    #endregion

    private Panel panelHeader;
    private Label lblDashboardTitle;
    private Label lblDashboardSubtitle;
    private FlowLayoutPanel panelCards;
    private Panel panelTodaySales;
    private Panel panelInvoicesToday;
    private Panel panelReceivables;
    private Panel panelPayables;
    private Panel panelLowStock;
    private Label lblTodaySalesTitle;
    private Label lblTodaySalesValue;
    private Label lblInvoicesTodayTitle;
    private Label lblInvoicesTodayValue;
    private Label lblReceivablesTitle;
    private Label lblReceivablesValue;
    private Label lblPayablesTitle;
    private Label lblPayablesValue;
    private Label lblLowStockTitle;
    private Label lblLowStockValue;
    private Panel panelQuickTips;
    private Panel panelSystemStatus;
    private Label lblQuickTipsTitle;
    private Label lblTip1;
    private Label lblTip2;
    private Label lblTip3;
    private Label lblTip4;
    private Label lblSystemStatusTitle;
    private Label lblDbStatus;
    private Label lblAuthStatus;
    private Label lblAuditStatus;
    private Label lblModulesStatus;
}
