using HardwareShopPOS.Services;

namespace HardwareShopPOS.Forms;

public partial class ConnectionSettingsForm : Form
{
    public ConnectionSettingsForm()
    {
        InitializeComponent();
        LoadSettings();
    }

    private void LoadSettings()
    {
        // Parse connection string
        var connStr = Program.Settings.ConnectionString;
        if (!string.IsNullOrEmpty(connStr))
        {
            try
            {
                var parts = connStr.Split(';')
                    .Select(p => p.Split('='))
                    .Where(p => p.Length == 2)
                    .ToDictionary(p => p[0].Trim().ToLower(), p => p[1].Trim());

                if (parts.TryGetValue("server", out var server))
                    txtServer.Text = server;
                if (parts.TryGetValue("database", out var database))
                    txtDatabase.Text = database;
                if (parts.TryGetValue("user id", out var userId))
                    txtUsername.Text = userId;
                if (parts.TryGetValue("password", out var password))
                    txtPassword.Text = password;

                chkWindowsAuth.Checked = connStr.ToLower().Contains("trusted_connection=true") 
                    || connStr.ToLower().Contains("integrated security=true");
            }
            catch { }
        }

        UpdateAuthMode();
    }

    private void chkWindowsAuth_CheckedChanged(object sender, EventArgs e)
    {
        UpdateAuthMode();
    }

    private void UpdateAuthMode()
    {
        txtUsername.Enabled = !chkWindowsAuth.Checked;
        txtPassword.Enabled = !chkWindowsAuth.Checked;
        if (chkWindowsAuth.Checked)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }
    }

    private async void btnTest_Click(object sender, EventArgs e)
    {
        var connStr = BuildConnectionString();
        
        try
        {
            btnTest.Enabled = false;
            lblStatus.Text = "Testing connection...";
            lblStatus.ForeColor = Color.Blue;

            var db = new DatabaseService(connStr);
            if (await db.TestConnectionAsync())
            {
                lblStatus.Text = "✓ Connection successful!";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "✗ Connection failed";
                lblStatus.ForeColor = Color.Red;
            }
        }
        catch (Exception ex)
        {
            lblStatus.Text = $"✗ Error: {ex.Message}";
            lblStatus.ForeColor = Color.Red;
        }
        finally
        {
            btnTest.Enabled = true;
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        var connStr = BuildConnectionString();
        Program.Settings.ConnectionString = connStr;
        Program.Settings.Save();
        
        MessageBox.Show("Settings saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.Close();
    }

    private string BuildConnectionString()
    {
        var server = txtServer.Text.Trim();
        var database = txtDatabase.Text.Trim();

        if (chkWindowsAuth.Checked)
        {
            return $"Server={server};Database={database};Trusted_Connection=True;TrustServerCertificate=True;";
        }
        else
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;
            return $"Server={server};Database={database};User Id={username};Password={password};TrustServerCertificate=True;";
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
