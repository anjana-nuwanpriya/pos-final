namespace HardwareShopPOS.Forms;

partial class RetailSalesForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        panelHeader = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblInvoiceNumber = new Label();
        panelSearch = new Panel();
        lblItem = new Label();
        txtSearch = new TextBox();
        lstSearchResults = new ListBox();
        lblStore = new Label();
        cboStore = new ComboBox();
        lblCustomer = new Label();
        cboCustomer = new ComboBox();
        lblEmployee = new Label();
        cboEmployee = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        panelGrid = new Panel();
        dgvItems = new DataGridView();
        panelDescription = new Panel();
        lblDescription = new Label();
        txtDescription = new TextBox();
        panelTotals = new Panel();
        lblTotalLabel = new Label();
        lblTotalValue = new Label();
        lblDiscountLabel = new Label();
        txtDiscount = new TextBox();
        lblDiscountValue = new Label();
        lblNetTotalLabel = new Label();
        lblNetTotal = new Label();
        panelButtons = new Panel();
        btnExit = new Button();
        btnSave = new Button();
        btnDelete = new Button();
        btnCancel = new Button();
        btnPrint = new Button();
        panelHeader.SuspendLayout();
        panelSearch.SuspendLayout();
        panelGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        panelDescription.SuspendLayout();
        panelTotals.SuspendLayout();
        panelButtons.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.BackColor = Color.White;
        panelHeader.Controls.Add(lblTitle);
        panelHeader.Controls.Add(lblSubtitle);
        panelHeader.Controls.Add(lblInvoiceNumber);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(1000, 60);
        panelHeader.TabIndex = 5;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(220, 53, 69);
        lblTitle.Location = new Point(20, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(250, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "New Retail Sale";
        // 
        // lblSubtitle
        // 
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(20, 38);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(250, 20);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Point of Sale - Create New Invoice";
        // 
        // lblInvoiceNumber
        // 
        lblInvoiceNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblInvoiceNumber.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblInvoiceNumber.Location = new Point(750, 20);
        lblInvoiceNumber.Name = "lblInvoiceNumber";
        lblInvoiceNumber.Size = new Size(230, 25);
        lblInvoiceNumber.TabIndex = 2;
        lblInvoiceNumber.Text = "Invoice No: ";
        lblInvoiceNumber.TextAlign = ContentAlignment.MiddleRight;
        // 
        // panelSearch
        // 
        panelSearch.BackColor = Color.White;
        panelSearch.Controls.Add(lblItem);
        panelSearch.Controls.Add(txtSearch);
        panelSearch.Controls.Add(lblStore);
        panelSearch.Controls.Add(cboStore);
        panelSearch.Controls.Add(lblCustomer);
        panelSearch.Controls.Add(cboCustomer);
        panelSearch.Controls.Add(lblEmployee);
        panelSearch.Controls.Add(cboEmployee);
        panelSearch.Controls.Add(lblDate);
        panelSearch.Controls.Add(dtpDate);
        panelSearch.Location = new Point(20, 70);
        panelSearch.Name = "panelSearch";
        panelSearch.Size = new Size(960, 50);
        panelSearch.TabIndex = 4;
        // 
        // lblItem
        // 
        lblItem.Font = new Font("Segoe UI", 9F);
        lblItem.Location = new Point(5, 5);
        lblItem.Name = "lblItem";
        lblItem.Size = new Size(40, 15);
        lblItem.TabIndex = 0;
        lblItem.Text = "Item";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Segoe UI", 10F);
        txtSearch.Location = new Point(5, 22);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(180, 25);
        txtSearch.TabIndex = 1;
        txtSearch.TextChanged += txtSearch_TextChanged;
        txtSearch.KeyDown += txtSearch_KeyDown;
        // 
        // lstSearchResults
        // 
        lstSearchResults.Font = new Font("Segoe UI", 9F);
        lstSearchResults.ItemHeight = 18;
        lstSearchResults.Location = new Point(25, 115);
        lstSearchResults.Name = "lstSearchResults";
        lstSearchResults.Size = new Size(350, 150);
        lstSearchResults.TabIndex = 2;
        lstSearchResults.Visible = false;
        lstSearchResults.DoubleClick += lstSearchResults_DoubleClick;
        lstSearchResults.KeyDown += lstSearchResults_KeyDown;
        // 
        // lblStore
        // 
        lblStore.Font = new Font("Segoe UI", 9F);
        lblStore.Location = new Point(195, 5);
        lblStore.Name = "lblStore";
        lblStore.Size = new Size(50, 15);
        lblStore.TabIndex = 3;
        lblStore.Text = "Store *";
        // 
        // cboStore
        // 
        cboStore.DropDownStyle = ComboBoxStyle.DropDownList;
        cboStore.Font = new Font("Segoe UI", 10F);
        cboStore.Location = new Point(195, 22);
        cboStore.Name = "cboStore";
        cboStore.Size = new Size(140, 25);
        cboStore.TabIndex = 4;
        // 
        // lblCustomer
        // 
        lblCustomer.Font = new Font("Segoe UI", 9F);
        lblCustomer.Location = new Point(345, 5);
        lblCustomer.Name = "lblCustomer";
        lblCustomer.Size = new Size(60, 15);
        lblCustomer.TabIndex = 5;
        lblCustomer.Text = "Customer";
        // 
        // cboCustomer
        // 
        cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCustomer.Font = new Font("Segoe UI", 10F);
        cboCustomer.Location = new Point(345, 22);
        cboCustomer.Name = "cboCustomer";
        cboCustomer.Size = new Size(140, 25);
        cboCustomer.TabIndex = 6;
        // 
        // lblEmployee
        // 
        lblEmployee.Font = new Font("Segoe UI", 9F);
        lblEmployee.Location = new Point(495, 5);
        lblEmployee.Name = "lblEmployee";
        lblEmployee.Size = new Size(60, 15);
        lblEmployee.TabIndex = 7;
        lblEmployee.Text = "Employee";
        // 
        // cboEmployee
        // 
        cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmployee.Font = new Font("Segoe UI", 10F);
        cboEmployee.Location = new Point(495, 22);
        cboEmployee.Name = "cboEmployee";
        cboEmployee.Size = new Size(140, 25);
        cboEmployee.TabIndex = 8;
        // 
        // lblDate
        // 
        lblDate.Font = new Font("Segoe UI", 9F);
        lblDate.Location = new Point(645, 5);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(40, 15);
        lblDate.TabIndex = 9;
        lblDate.Text = "Date";
        // 
        // dtpDate
        // 
        dtpDate.Font = new Font("Segoe UI", 10F);
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(645, 22);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(130, 25);
        dtpDate.TabIndex = 10;
        // 
        // panelGrid
        // 
        panelGrid.BackColor = Color.White;
        panelGrid.Controls.Add(dgvItems);
        panelGrid.Location = new Point(20, 130);
        panelGrid.Name = "panelGrid";
        panelGrid.Size = new Size(680, 250);
        panelGrid.TabIndex = 3;
        // 
        // dgvItems
        // 
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.BackgroundColor = Color.White;
        dgvItems.BorderStyle = BorderStyle.None;
        dgvItems.Dock = DockStyle.Fill;
        dgvItems.Location = new Point(0, 0);
        dgvItems.Name = "dgvItems";
        dgvItems.RowHeadersVisible = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(680, 250);
        dgvItems.TabIndex = 0;
        dgvItems.CellEndEdit += dgvItems_CellEndEdit;
        dgvItems.KeyDown += dgvItems_KeyDown;
        // 
        // panelDescription
        // 
        panelDescription.BackColor = Color.White;
        panelDescription.Controls.Add(lblDescription);
        panelDescription.Controls.Add(txtDescription);
        panelDescription.Location = new Point(20, 390);
        panelDescription.Name = "panelDescription";
        panelDescription.Size = new Size(400, 80);
        panelDescription.TabIndex = 2;
        // 
        // lblDescription
        // 
        lblDescription.Font = new Font("Segoe UI", 9F);
        lblDescription.Location = new Point(10, 10);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(80, 20);
        lblDescription.TabIndex = 0;
        lblDescription.Text = "Description";
        // 
        // txtDescription
        // 
        txtDescription.Font = new Font("Segoe UI", 10F);
        txtDescription.Location = new Point(10, 32);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(380, 40);
        txtDescription.TabIndex = 1;
        // 
        // panelTotals
        // 
        panelTotals.BackColor = Color.White;
        panelTotals.Controls.Add(lblTotalLabel);
        panelTotals.Controls.Add(lblTotalValue);
        panelTotals.Controls.Add(lblDiscountLabel);
        panelTotals.Controls.Add(txtDiscount);
        panelTotals.Controls.Add(lblDiscountValue);
        panelTotals.Controls.Add(lblNetTotalLabel);
        panelTotals.Controls.Add(lblNetTotal);
        panelTotals.Location = new Point(710, 130);
        panelTotals.Name = "panelTotals";
        panelTotals.Size = new Size(270, 150);
        panelTotals.TabIndex = 1;
        // 
        // lblTotalLabel
        // 
        lblTotalLabel.Font = new Font("Segoe UI", 10F);
        lblTotalLabel.Location = new Point(15, 20);
        lblTotalLabel.Name = "lblTotalLabel";
        lblTotalLabel.Size = new Size(100, 25);
        lblTotalLabel.TabIndex = 0;
        lblTotalLabel.Text = "Total Value";
        // 
        // lblTotalValue
        // 
        lblTotalValue.BorderStyle = BorderStyle.FixedSingle;
        lblTotalValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTotalValue.Location = new Point(120, 15);
        lblTotalValue.Name = "lblTotalValue";
        lblTotalValue.Size = new Size(135, 30);
        lblTotalValue.TabIndex = 1;
        lblTotalValue.Text = "Rs. 0.00";
        lblTotalValue.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblDiscountLabel
        // 
        lblDiscountLabel.Font = new Font("Segoe UI", 10F);
        lblDiscountLabel.Location = new Point(15, 60);
        lblDiscountLabel.Name = "lblDiscountLabel";
        lblDiscountLabel.Size = new Size(100, 25);
        lblDiscountLabel.TabIndex = 2;
        lblDiscountLabel.Text = "Discount";
        // 
        // txtDiscount
        // 
        txtDiscount.Font = new Font("Segoe UI", 11F);
        txtDiscount.Location = new Point(120, 55);
        txtDiscount.Name = "txtDiscount";
        txtDiscount.Size = new Size(135, 27);
        txtDiscount.TabIndex = 3;
        txtDiscount.Text = "0.00";
        txtDiscount.TextAlign = HorizontalAlignment.Right;
        txtDiscount.TextChanged += txtDiscount_TextChanged;
        // 
        // lblDiscountValue
        // 
        lblDiscountValue.Location = new Point(0, 0);
        lblDiscountValue.Name = "lblDiscountValue";
        lblDiscountValue.Size = new Size(100, 23);
        lblDiscountValue.TabIndex = 4;
        lblDiscountValue.Visible = false;
        // 
        // lblNetTotalLabel
        // 
        lblNetTotalLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblNetTotalLabel.Location = new Point(15, 110);
        lblNetTotalLabel.Name = "lblNetTotalLabel";
        lblNetTotalLabel.Size = new Size(100, 25);
        lblNetTotalLabel.TabIndex = 5;
        lblNetTotalLabel.Text = "Net Total";
        // 
        // lblNetTotal
        // 
        lblNetTotal.BackColor = Color.FromArgb(37, 99, 235);
        lblNetTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblNetTotal.ForeColor = Color.White;
        lblNetTotal.Location = new Point(120, 105);
        lblNetTotal.Name = "lblNetTotal";
        lblNetTotal.Size = new Size(135, 35);
        lblNetTotal.TabIndex = 6;
        lblNetTotal.Text = "Rs. 0.00";
        lblNetTotal.TextAlign = ContentAlignment.MiddleRight;
        // 
        // panelButtons
        // 
        panelButtons.Controls.Add(btnExit);
        panelButtons.Controls.Add(btnSave);
        panelButtons.Controls.Add(btnDelete);
        panelButtons.Controls.Add(btnCancel);
        panelButtons.Controls.Add(btnPrint);
        panelButtons.Location = new Point(20, 480);
        panelButtons.Name = "panelButtons";
        panelButtons.Size = new Size(960, 50);
        panelButtons.TabIndex = 0;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.FromArgb(239, 68, 68);
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnExit.ForeColor = Color.White;
        btnExit.Location = new Point(0, 5);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(120, 40);
        btnExit.TabIndex = 0;
        btnExit.Text = "Esc Exit";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(34, 197, 94);
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(130, 5);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(120, 40);
        btnSave.TabIndex = 1;
        btnSave.Text = "F8 Save";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(249, 115, 22);
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(260, 5);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(120, 40);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "F9 Delete";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.FromArgb(156, 163, 175);
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCancel.ForeColor = Color.White;
        btnCancel.Location = new Point(390, 5);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(120, 40);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "F12 Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        btnCancel.Click += btnCancel_Click;
        // 
        // btnPrint
        // 
        btnPrint.BackColor = Color.FromArgb(59, 130, 246);
        btnPrint.FlatAppearance.BorderSize = 0;
        btnPrint.FlatStyle = FlatStyle.Flat;
        btnPrint.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPrint.ForeColor = Color.White;
        btnPrint.Location = new Point(520, 5);
        btnPrint.Name = "btnPrint";
        btnPrint.Size = new Size(120, 40);
        btnPrint.TabIndex = 4;
        btnPrint.Text = "F2 Print";
        btnPrint.UseVisualStyleBackColor = false;
        btnPrint.Click += btnPrint_Click;
        // 
        // RetailSalesForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        ClientSize = new Size(1000, 550);
        Controls.Add(panelButtons);
        Controls.Add(panelTotals);
        Controls.Add(panelDescription);
        Controls.Add(panelGrid);
        Controls.Add(panelSearch);
        Controls.Add(panelHeader);
        Controls.Add(lstSearchResults); // Add this last so it's on top
        FormBorderStyle = FormBorderStyle.None;
        Name = "RetailSalesForm";
        Text = "Retail Sales";
        panelHeader.ResumeLayout(false);
        panelSearch.ResumeLayout(false);
        panelSearch.PerformLayout();
        panelGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        panelDescription.ResumeLayout(false);
        panelDescription.PerformLayout();
        panelTotals.ResumeLayout(false);
        panelTotals.PerformLayout();
        panelButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel panelHeader;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblInvoiceNumber;
    private Panel panelSearch;
    private Label lblItem;
    private TextBox txtSearch;
    private ListBox lstSearchResults;
    private Label lblStore;
    private ComboBox cboStore;
    private Label lblCustomer;
    private ComboBox cboCustomer;
    private Label lblEmployee;
    private ComboBox cboEmployee;
    private Label lblDate;
    private DateTimePicker dtpDate;
    private Panel panelGrid;
    private DataGridView dgvItems;
    private Panel panelDescription;
    private Label lblDescription;
    private TextBox txtDescription;
    private Panel panelTotals;
    private Label lblTotalLabel;
    private Label lblTotalValue;
    private Label lblDiscountLabel;
    private TextBox txtDiscount;
    private Label lblDiscountValue;
    private Label lblNetTotalLabel;
    private Label lblNetTotal;
    private Panel panelButtons;
    private Button btnExit;
    private Button btnSave;
    private Button btnDelete;
    private Button btnCancel;
    private Button btnPrint;
}