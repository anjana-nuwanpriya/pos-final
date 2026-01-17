using HardwareShopPOS.Services;

namespace HardwareShopPOS.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text))
        {
            MessageBox.Show("Please enter username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUsername.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("Please enter password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        try
        {
            btnLogin.Enabled = false;
            lblStatus.Text = "Connecting to database...";
            lblStatus.ForeColor = Color.Blue;

            var db = new DatabaseService();
            
            // Test connection first
            if (!await db.TestConnectionAsync())
            {
                lblStatus.Text = "Cannot connect to database. Check connection settings.";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            lblStatus.Text = "Authenticating...";

            // Check credentials
            var sql = @"SELECT e.*, s.Name as StoreName, s.Code as StoreCode 
                        FROM Employees e 
                        LEFT JOIN Stores s ON e.StoreId = s.Id
                        WHERE e.EmployeeCode = @Username 
                        AND e.PasswordHash = @Password 
                        AND e.IsActive = 1";

            var employee = await db.QueryFirstOrDefaultAsync<Employee>(sql, new 
            { 
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            });

            if (employee == null)
            {
                lblStatus.Text = "Invalid username or password.";
                lblStatus.ForeColor = Color.Red;
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Get store info
            if (employee.StoreId.HasValue)
            {
                var store = await db.QueryFirstOrDefaultAsync<Store>(
                    "SELECT * FROM Stores WHERE Id = @Id", 
                    new { Id = employee.StoreId });
                Program.CurrentStore = store;
            }
            else
            {
                // Get first active store
                var store = await db.QueryFirstOrDefaultAsync<Store>(
                    "SELECT TOP 1 * FROM Stores WHERE IsActive = 1 ORDER BY CreatedAt");
                Program.CurrentStore = store;
            }

            // Update last login
            await db.ExecuteAsync(
                "UPDATE Employees SET LastLoginAt = GETDATE() WHERE Id = @Id",
                new { employee.Id });

            Program.CurrentUser = employee;
            
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"Error: {ex.Message}";
            lblStatus.ForeColor = Color.Red;
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }

    private void btnSettings_Click(object sender, EventArgs e)
    {
        using var settingsForm = new ConnectionSettingsForm();
        settingsForm.ShowDialog();
    }

    private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Enter)
        {
            btnLogin_Click(sender, e);
            e.Handled = true;
        }
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }
}
