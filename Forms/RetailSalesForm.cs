using HardwareShopPOS.Services;
using System.ComponentModel;

namespace HardwareShopPOS.Forms;

// Display class for DataGridView binding
public class SalesRetailItemDisplay
{
    public Guid ItemId { get; set; }
    public string Code { get; set; } = "";
    public string Item { get; set; } = "";
    public string Batch { get; set; } = "";
    public decimal Price { get; set; }
    public decimal Qty { get; set; }
    public decimal DisPercent { get; set; }
    public decimal DisVal { get; set; }
    public decimal Net { get; set; }
}

public partial class RetailSalesForm : Form
{
    private readonly DatabaseService _db;
    private List<SalesRetailItem> _cartItems = new();
    private BindingList<SalesRetailItemDisplay> _displayItems = new();
    private List<Item> _allItems = new();
    private List<Customer> _allCustomers = new();
    private string _currentInvoiceNumber = "";
    private bool _isEditingGrid = false;

    public RetailSalesForm()
    {
        InitializeComponent();
        _db = new DatabaseService();
        this.KeyPreview = true;
        this.KeyDown += RetailSalesForm_KeyDown;

        // Setup DataGridView for editing
        dgvItems.ReadOnly = false;
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.EditMode = DataGridViewEditMode.EditOnEnter;
        dgvItems.AutoGenerateColumns = true;

        // Bind to BindingList
        dgvItems.DataSource = _displayItems;

        // Enable custom drawing for listbox
        lstSearchResults.DrawMode = DrawMode.OwnerDrawFixed;
        lstSearchResults.DrawItem += LstSearchResults_DrawItem;

        // Configure columns after DataSource is set
        dgvItems.DataBindingComplete += (s, e) => ConfigureGridColumns();
    }

    private void ConfigureGridColumns()
    {
        if (dgvItems.Columns.Contains("ItemId"))
            dgvItems.Columns["ItemId"].Visible = false;

        // Make certain columns read-only
        if (dgvItems.Columns.Contains("Code"))
            dgvItems.Columns["Code"].ReadOnly = true;
        if (dgvItems.Columns.Contains("Item"))
            dgvItems.Columns["Item"].ReadOnly = true;
        if (dgvItems.Columns.Contains("Batch"))
            dgvItems.Columns["Batch"].ReadOnly = true;
        if (dgvItems.Columns.Contains("Net"))
            dgvItems.Columns["Net"].ReadOnly = true;

        // Make sure editable columns are NOT read-only
        if (dgvItems.Columns.Contains("Qty"))
            dgvItems.Columns["Qty"].ReadOnly = false;
        if (dgvItems.Columns.Contains("Price"))
            dgvItems.Columns["Price"].ReadOnly = false;
        if (dgvItems.Columns.Contains("DisPercent"))
            dgvItems.Columns["DisPercent"].ReadOnly = false;
        if (dgvItems.Columns.Contains("DisVal"))
            dgvItems.Columns["DisVal"].ReadOnly = false;
    }

    private void LstSearchResults_DrawItem(object sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        e.DrawBackground();

        if (sender is ListBox lb && lb.Items[e.Index] is Item item)
        {
            string displayText = $"{item.Name} (Code: {item.Code}) - Stock: {item.CurrentStock}";

            using (Brush textBrush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(displayText, e.Font, textBrush, e.Bounds);
            }
        }

        e.DrawFocusRectangle();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await LoadDataAsync();
        await NewInvoiceAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var storeId = Program.CurrentStore?.Id ?? Guid.Empty;

            _allItems = (await _db.QueryAsync<Item>(
                @"SELECT i.*, ISNULL(s.QuantityOnHand, 0) as CurrentStock
                  FROM Items i 
                  LEFT JOIN ItemStoreStock s ON i.Id = s.ItemId AND s.StoreId = @StoreId
                  WHERE i.IsActive = 1 ORDER BY i.Name",
                new { StoreId = storeId })).ToList();

            _allCustomers = (await _db.QueryAsync<Customer>(
                "SELECT * FROM Customers WHERE IsActive = 1 ORDER BY Name")).ToList();

            cboCustomer.DataSource = new List<Customer>(_allCustomers);
            cboCustomer.DisplayMember = "Name";
            cboCustomer.ValueMember = "Id";

            var walkIn = _allCustomers.FirstOrDefault(c => c.Name == "Walk-in");
            if (walkIn != null) cboCustomer.SelectedValue = walkIn.Id;

            var stores = await _db.QueryAsync<Store>("SELECT * FROM Stores WHERE IsActive = 1");
            cboStore.DataSource = stores.ToList();
            cboStore.DisplayMember = "Name";
            cboStore.ValueMember = "Id";
            if (Program.CurrentStore != null) cboStore.SelectedValue = Program.CurrentStore.Id;

            var employees = (await _db.QueryAsync<Employee>("SELECT * FROM Employees WHERE IsActive = 1")).ToList();
            employees.Insert(0, new Employee { Id = Guid.Empty, Name = "Select" });
            cboEmployee.DataSource = employees;
            cboEmployee.DisplayMember = "Name";
            cboEmployee.ValueMember = "Id";

            dtpDate.Value = DateTime.Today;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task NewInvoiceAsync()
    {
        _cartItems.Clear();
        RefreshCart();

        _currentInvoiceNumber = await _db.GetNextInvoiceNumberAsync(
            Program.Settings.RetailInvoicePrefix, "SalesRetail", "InvoiceNumber");

        lblInvoiceNumber.Text = $"Invoice No: {_currentInvoiceNumber}";
        txtSearch.Clear();
        txtDescription.Clear();
        txtDiscount.Text = "0.00";
        dtpDate.Value = DateTime.Today;

        var walkIn = _allCustomers.FirstOrDefault(c => c.Name == "Walk-in");
        if (walkIn != null) cboCustomer.SelectedValue = walkIn.Id;

        _isEditingGrid = false;
        txtSearch.Focus();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        var search = txtSearch.Text.Trim().ToLower();
        if (search.Length >= 1)
        {
            var filtered = _allItems
                .Where(i => i.Code.ToLower().Contains(search) || i.Name.ToLower().Contains(search))
                .Take(10)
                .ToList();

            lstSearchResults.DataSource = null;
            lstSearchResults.DataSource = filtered;
            lstSearchResults.DisplayMember = "Name";
            lstSearchResults.ValueMember = "Id";

            lstSearchResults.Visible = filtered.Any();

            if (lstSearchResults.Visible)
            {
                lstSearchResults.BringToFront();
            }
        }
        else
        {
            lstSearchResults.Visible = false;
        }
    }

    private void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Down && lstSearchResults.Visible && lstSearchResults.Items.Count > 0)
        {
            lstSearchResults.Focus();
            lstSearchResults.SelectedIndex = 0;
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Enter)
        {
            if (lstSearchResults.Visible && lstSearchResults.SelectedIndex >= 0)
            {
                AddSelectedItemToCart();
                e.Handled = true;
            }
            else if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                // Try exact match by code first (fastest for keyboard entry)
                var search = txtSearch.Text.Trim();
                var exactMatch = _allItems.FirstOrDefault(i =>
                    i.Code.Equals(search, StringComparison.OrdinalIgnoreCase));

                if (exactMatch != null)
                {
                    // Found exact match - add directly
                    AddItemToCart(exactMatch);
                    e.Handled = true;
                }
                else if (lstSearchResults.Visible && lstSearchResults.Items.Count == 1)
                {
                    // Only one result - auto-select it
                    AddSelectedItemToCart();
                    e.Handled = true;
                }
            }
        }
        else if (e.KeyCode == Keys.Escape && lstSearchResults.Visible)
        {
            lstSearchResults.Visible = false;
            txtSearch.Focus();
            e.Handled = true;
        }
    }

    private void lstSearchResults_DoubleClick(object sender, EventArgs e) => AddSelectedItemToCart();

    private void lstSearchResults_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            AddSelectedItemToCart();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            lstSearchResults.Visible = false;
            txtSearch.Focus();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.Up && lstSearchResults.SelectedIndex == 0)
        {
            txtSearch.Focus();
            e.Handled = true;
        }
    }

    private void AddSelectedItemToCart()
    {
        if (lstSearchResults.SelectedItem is Item item)
        {
            AddItemToCart(item);
        }
    }

    private void AddItemToCart(Item item)
    {
        var existing = _cartItems.FirstOrDefault(i => i.ItemId == item.Id);
        if (existing != null)
        {
            existing.Quantity += 1;
            existing.DiscountValue = existing.Quantity * existing.UnitPrice * existing.DiscountPercent / 100;
            existing.NetValue = (existing.Quantity * existing.UnitPrice) - existing.DiscountValue;
            RefreshCart();
        }
        else
        {
            _cartItems.Add(new SalesRetailItem
            {
                Id = Guid.NewGuid(),
                ItemId = item.Id,
                Item = item,
                Quantity = 1,
                UnitPrice = item.RetailPrice,
                NetValue = item.RetailPrice
            });
            RefreshCart();
            _isEditingGrid = true;

            // Focus on Qty of newly added item
            if (dgvItems.Rows.Count > 0)
            {
                int lastRow = dgvItems.Rows.Count - 1;
                dgvItems.CurrentCell = dgvItems.Rows[lastRow].Cells["Qty"];
                dgvItems.BeginEdit(true);
            }
        }

        lstSearchResults.Visible = false;
        txtSearch.Clear();
    }

    private void RefreshCart()
    {
        // Clear and rebuild the display list
        _displayItems.Clear();

        foreach (var i in _cartItems)
        {
            _displayItems.Add(new SalesRetailItemDisplay
            {
                ItemId = i.ItemId,
                Code = i.Item?.Code ?? "",
                Item = i.Item?.Name ?? "",
                Batch = i.BatchNo ?? "",
                Price = i.UnitPrice,
                Qty = i.Quantity,
                DisPercent = i.DiscountPercent,
                DisVal = i.DiscountValue,
                Net = i.NetValue
            });
        }

        CalculateTotals();
    }

    private void CalculateTotals()
    {
        decimal subtotal = _cartItems.Sum(i => i.NetValue);
        decimal.TryParse(txtDiscount.Text, out decimal discount);
        decimal netTotal = subtotal - discount;

        lblTotalValue.Text = $"{Program.Settings.CurrencySymbol} {subtotal:N2}";
        lblDiscountValue.Text = $"{Program.Settings.CurrencySymbol} {discount:N2}";
        lblNetTotal.Text = $"{Program.Settings.CurrencySymbol} {netTotal:N2}";
    }

    private void txtDiscount_TextChanged(object sender, EventArgs e) => CalculateTotals();

    private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _cartItems.Count) return;
        if (e.RowIndex >= _displayItems.Count) return;

        var item = _cartItems[e.RowIndex];
        var displayItem = _displayItems[e.RowIndex];
        var col = dgvItems.Columns[e.ColumnIndex].Name;

        if (col == "Qty")
        {
            item.Quantity = displayItem.Qty;
            item.DiscountValue = item.Quantity * item.UnitPrice * item.DiscountPercent / 100;
            item.NetValue = (item.Quantity * item.UnitPrice) - item.DiscountValue;
        }
        else if (col == "DisPercent")
        {
            item.DiscountPercent = displayItem.DisPercent;
            item.DiscountValue = item.Quantity * item.UnitPrice * displayItem.DisPercent / 100;
            item.NetValue = (item.Quantity * item.UnitPrice) - item.DiscountValue;

            // Update display item DisVal
            displayItem.DisVal = item.DiscountValue;
        }
        else if (col == "DisVal")
        {
            item.DiscountValue = displayItem.DisVal;
            // Calculate discount percentage based on discount value
            if (item.Quantity > 0 && item.UnitPrice > 0)
            {
                item.DiscountPercent = (displayItem.DisVal / (item.Quantity * item.UnitPrice)) * 100;
            }
            item.NetValue = (item.Quantity * item.UnitPrice) - item.DiscountValue;

            // Update display item DisPercent
            displayItem.DisPercent = item.DiscountPercent;
        }
        else if (col == "Price")
        {
            item.UnitPrice = displayItem.Price;
            item.DiscountValue = item.Quantity * displayItem.Price * item.DiscountPercent / 100;
            item.NetValue = (item.Quantity * displayItem.Price) - item.DiscountValue;
        }

        // Update Net value in display
        displayItem.Net = item.NetValue;
        displayItem.DisVal = item.DiscountValue;
        displayItem.DisPercent = item.DiscountPercent;

        // Refresh the specific row
        dgvItems.InvalidateRow(e.RowIndex);

        CalculateTotals();
    }

    private void dgvItems_KeyDown(object sender, KeyEventArgs e)
    {
        if (!_isEditingGrid) return;

        var currentCell = dgvItems.CurrentCell;
        if (currentCell == null) return;

        // Check if actively typing in cell
        bool isInEditMode = dgvItems.IsCurrentCellInEditMode;

        int rowIndex = currentCell.RowIndex;
        int colIndex = currentCell.ColumnIndex;

        // Column order: Qty -> Price -> DisPercent -> DisVal
        string[] editableColsOrdered = { "Qty", "Price", "DisPercent", "DisVal" };
        int currentColPosition = System.Array.IndexOf(editableColsOrdered, dgvItems.Columns[colIndex].Name);

        // Handle navigation keys
        if (e.KeyCode == Keys.Enter)
        {
            if (isInEditMode)
            {
                dgvItems.EndEdit();
            }

            if (currentColPosition >= 0 && currentColPosition < editableColsOrdered.Length - 1)
            {
                // Move to next column
                int nextColPosition = currentColPosition + 1;
                string nextColName = editableColsOrdered[nextColPosition];
                int nextColIndex = dgvItems.Columns[nextColName].Index;

                dgvItems.CurrentCell = dgvItems.Rows[rowIndex].Cells[nextColIndex];
                dgvItems.BeginEdit(true);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (currentColPosition == editableColsOrdered.Length - 1)
            {
                // Last column - go back to search for next item
                _isEditingGrid = false;
                txtSearch.Focus();
                txtSearch.Clear();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        else if (e.KeyCode == Keys.Tab)
        {
            if (isInEditMode)
            {
                dgvItems.EndEdit();
            }

            if (currentColPosition >= 0 && currentColPosition < editableColsOrdered.Length - 1)
            {
                int nextColPosition = currentColPosition + 1;
                string nextColName = editableColsOrdered[nextColPosition];
                int nextColIndex = dgvItems.Columns[nextColName].Index;

                dgvItems.CurrentCell = dgvItems.Rows[rowIndex].Cells[nextColIndex];
                dgvItems.BeginEdit(true);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (currentColPosition == editableColsOrdered.Length - 1)
            {
                _isEditingGrid = false;
                txtSearch.Focus();
                txtSearch.Clear();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        else if (e.KeyCode == Keys.Right && !isInEditMode)
        {
            if (currentColPosition >= 0 && currentColPosition < editableColsOrdered.Length - 1)
            {
                int nextColPosition = currentColPosition + 1;
                string nextColName = editableColsOrdered[nextColPosition];
                int nextColIndex = dgvItems.Columns[nextColName].Index;

                dgvItems.CurrentCell = dgvItems.Rows[rowIndex].Cells[nextColIndex];
                dgvItems.BeginEdit(true);
                e.Handled = true;
            }
        }
        else if (e.KeyCode == Keys.Left && !isInEditMode)
        {
            if (currentColPosition == 0)
            {
                _isEditingGrid = false;
                txtSearch.Focus();
                txtSearch.Clear();
                e.Handled = true;
            }
            else if (currentColPosition > 0)
            {
                int prevColPosition = currentColPosition - 1;
                string prevColName = editableColsOrdered[prevColPosition];
                int prevColIndex = dgvItems.Columns[prevColName].Index;

                dgvItems.CurrentCell = dgvItems.Rows[rowIndex].Cells[prevColIndex];
                dgvItems.BeginEdit(true);
                e.Handled = true;
            }
        }
        else if (e.KeyCode == Keys.Down && !isInEditMode)
        {
            if (rowIndex < dgvItems.Rows.Count - 1)
            {
                dgvItems.CurrentCell = dgvItems.Rows[rowIndex + 1].Cells[colIndex];
                dgvItems.BeginEdit(true);
                e.Handled = true;
            }
            else
            {
                _isEditingGrid = false;
                txtSearch.Focus();
                txtSearch.Clear();
                e.Handled = true;
            }
        }
        else if (e.KeyCode == Keys.Up && !isInEditMode)
        {
            if (rowIndex == 0)
            {
                _isEditingGrid = false;
                txtSearch.Focus();
                txtSearch.Clear();
                e.Handled = true;
            }
            else
            {
                dgvItems.CurrentCell = dgvItems.Rows[rowIndex - 1].Cells[colIndex];
                dgvItems.BeginEdit(true);
                e.Handled = true;
            }
        }
        else if (e.KeyCode == Keys.Escape)
        {
            if (isInEditMode)
            {
                dgvItems.CancelEdit();
            }
            _isEditingGrid = false;
            txtSearch.Focus();
            txtSearch.Clear();
            e.Handled = true;
        }
        // Quick add quantity shortcuts
        else if (e.KeyCode == Keys.Add || e.KeyCode == Keys.Oemplus)
        {
            // + key: increase quantity by 1
            if (!isInEditMode && currentColPosition == 0) // Only in Qty column
            {
                var displayItem = _displayItems[rowIndex];
                var cartItem = _cartItems[rowIndex];
                displayItem.Qty += 1;
                cartItem.Quantity += 1;
                cartItem.NetValue = (cartItem.Quantity * cartItem.UnitPrice) - cartItem.DiscountValue;
                displayItem.Net = cartItem.NetValue;
                dgvItems.InvalidateRow(rowIndex);
                CalculateTotals();
                e.Handled = true;
            }
        }
        else if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus)
        {
            // - key: decrease quantity by 1
            if (!isInEditMode && currentColPosition == 0) // Only in Qty column
            {
                var displayItem = _displayItems[rowIndex];
                var cartItem = _cartItems[rowIndex];
                if (displayItem.Qty > 1)
                {
                    displayItem.Qty -= 1;
                    cartItem.Quantity -= 1;
                    cartItem.NetValue = (cartItem.Quantity * cartItem.UnitPrice) - cartItem.DiscountValue;
                    displayItem.Net = cartItem.NetValue;
                    dgvItems.InvalidateRow(rowIndex);
                    CalculateTotals();
                }
                e.Handled = true;
            }
        }
    }

    private async void btnSave_Click(object sender, EventArgs e) => await SaveInvoiceAsync(false);
    private async void btnPrint_Click(object sender, EventArgs e) => await SaveInvoiceAsync(true);

    private async Task SaveInvoiceAsync(bool printAfterSave)
    {
        if (!_cartItems.Any())
        {
            MessageBox.Show("Please add items to the invoice.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Validate stock availability
        var storeId = (Guid)cboStore.SelectedValue;
        foreach (var cartItem in _cartItems)
        {
            var allItemData = _allItems.FirstOrDefault(i => i.Id == cartItem.ItemId);
            if (allItemData != null && allItemData.CurrentStock < cartItem.Quantity)
            {
                MessageBox.Show($"Insufficient stock for item '{cartItem.Item?.Name}'. Available: {allItemData.CurrentStock}, Requested: {cartItem.Quantity}",
                    "Stock Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        try
        {
            decimal subtotal = _cartItems.Sum(i => i.NetValue);
            decimal.TryParse(txtDiscount.Text, out decimal discount);
            decimal total = subtotal - discount;

            var customerId = cboCustomer.SelectedValue as Guid?;
            var employeeId = cboEmployee.SelectedValue as Guid?;
            if (employeeId == Guid.Empty) employeeId = null;

            string paymentStatus = "unpaid";
            var customer = _allCustomers.FirstOrDefault(c => c.Id == customerId);
            if (customer?.Name == "Walk-in") paymentStatus = "paid";

            using var conn = _db.GetConnection();
            await conn.OpenAsync();
            using var transaction = conn.BeginTransaction();

            try
            {
                var salesId = Guid.NewGuid();
                await Dapper.SqlMapper.ExecuteAsync(conn,
                    @"INSERT INTO SalesRetail 
                    (Id, InvoiceNumber, InvoiceDate, SaleDate, CustomerId, StoreId, EmployeeId, 
                     PaymentStatus, Subtotal, Discount, TotalAmount, Description, IsActive)
                    VALUES 
                    (@Id, @InvoiceNumber, @InvoiceDate, @SaleDate, @CustomerId, @StoreId, @EmployeeId,
                     @PaymentStatus, @Subtotal, @Discount, @TotalAmount, @Description, 1)",
                    new
                    {
                        Id = salesId,
                        InvoiceNumber = _currentInvoiceNumber,
                        InvoiceDate = DateTime.Now,
                        SaleDate = dtpDate.Value.Date,
                        CustomerId = customerId,
                        StoreId = storeId,
                        EmployeeId = employeeId,
                        PaymentStatus = paymentStatus,
                        Subtotal = subtotal,
                        Discount = discount,
                        TotalAmount = total,
                        Description = txtDescription.Text.Trim()
                    }, transaction);

                foreach (var item in _cartItems)
                {
                    await Dapper.SqlMapper.ExecuteAsync(conn,
                        @"INSERT INTO SalesRetailItems 
                        (Id, SalesRetailId, ItemId, BatchNo, Quantity, UnitPrice, DiscountPercent, DiscountValue, TaxValue, NetValue)
                        VALUES (@Id, @SalesRetailId, @ItemId, @BatchNo, @Quantity, @UnitPrice, @DiscountPercent, @DiscountValue, @TaxValue, @NetValue)",
                        new
                        {
                            Id = Guid.NewGuid(),
                            SalesRetailId = salesId,
                            item.ItemId,
                            item.BatchNo,
                            item.Quantity,
                            item.UnitPrice,
                            item.DiscountPercent,
                            item.DiscountValue,
                            item.TaxValue,
                            item.NetValue
                        }, transaction);

                    await Dapper.SqlMapper.ExecuteAsync(conn,
                        @"IF EXISTS (SELECT 1 FROM ItemStoreStock WHERE ItemId = @ItemId AND StoreId = @StoreId)
                            UPDATE ItemStoreStock SET QuantityOnHand = QuantityOnHand - @Quantity, UpdatedAt = GETDATE()
                            WHERE ItemId = @ItemId AND StoreId = @StoreId
                        ELSE
                            INSERT INTO ItemStoreStock (Id, ItemId, StoreId, QuantityOnHand) 
                            VALUES (NEWID(), @ItemId, @StoreId, -@Quantity)",
                        new { item.ItemId, StoreId = storeId, item.Quantity }, transaction);
                }

                transaction.Commit();
                MessageBox.Show($"Invoice {_currentInvoiceNumber} saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (printAfterSave)
                {
                    MessageBox.Show("Print functionality - implement your printer logic here", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await LoadDataAsync();
                await NewInvoiceAsync();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving invoice: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (dgvItems.CurrentRow == null) return;
        int index = dgvItems.CurrentRow.Index;
        if (index >= 0 && index < _cartItems.Count)
        {
            _cartItems.RemoveAt(index);
            RefreshCart();
        }
    }

    private async void btnCancel_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Cancel current invoice and start new?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            await NewInvoiceAsync();
    }

    private void btnExit_Click(object sender, EventArgs e) => this.Close();

    private void RetailSalesForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (_isEditingGrid) return; // Let grid handle keys when editing

        switch (e.KeyCode)
        {
            case Keys.Escape: btnExit_Click(sender!, e); e.Handled = true; break;
            case Keys.F8: btnSave_Click(sender!, e); e.Handled = true; break;
            case Keys.F9: btnDelete_Click(sender!, e); e.Handled = true; break;
            case Keys.F12: btnCancel_Click(sender!, e); e.Handled = true; break;
            case Keys.F2: btnPrint_Click(sender!, e); e.Handled = true; break;
        }
    }
}