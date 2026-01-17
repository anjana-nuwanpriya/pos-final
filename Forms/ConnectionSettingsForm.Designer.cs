namespace HardwareShopPOS.Forms;

partial class ConnectionSettingsForm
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
        this.lblTitle = new Label();
        this.lblServer = new Label();
        this.txtServer = new TextBox();
        this.lblDatabase = new Label();
        this.txtDatabase = new TextBox();
        this.chkWindowsAuth = new CheckBox();
        this.lblUsername = new Label();
        this.txtUsername = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.btnTest = new Button();
        this.btnSave = new Button();
        this.btnCancel = new Button();
        this.lblStatus = new Label();
        this.groupBox1 = new GroupBox();
        this.lblHelp = new Label();
        this.groupBox1.SuspendLayout();
        this.SuspendLayout();
        // 
        // lblTitle
        // 
        this.lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.FromArgb(37, 99, 235);
        this.lblTitle.Location = new Point(20, 15);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(400, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Database Connection Settings";
        // 
        // groupBox1
        // 
        this.groupBox1.Controls.Add(this.lblHelp);
        this.groupBox1.Controls.Add(this.lblPassword);
        this.groupBox1.Controls.Add(this.txtPassword);
        this.groupBox1.Controls.Add(this.lblUsername);
        this.groupBox1.Controls.Add(this.txtUsername);
        this.groupBox1.Controls.Add(this.chkWindowsAuth);
        this.groupBox1.Controls.Add(this.txtDatabase);
        this.groupBox1.Controls.Add(this.lblDatabase);
        this.groupBox1.Controls.Add(this.txtServer);
        this.groupBox1.Controls.Add(this.lblServer);
        this.groupBox1.Font = new Font("Segoe UI", 10F);
        this.groupBox1.Location = new Point(20, 50);
        this.groupBox1.Name = "groupBox1";
        this.groupBox1.Size = new Size(400, 280);
        this.groupBox1.TabIndex = 1;
        this.groupBox1.TabStop = false;
        this.groupBox1.Text = "SQL Server Connection";
        // 
        // lblServer
        // 
        this.lblServer.AutoSize = true;
        this.lblServer.Location = new Point(15, 35);
        this.lblServer.Name = "lblServer";
        this.lblServer.Size = new Size(89, 19);
        this.lblServer.TabIndex = 0;
        this.lblServer.Text = "Server Name:";
        // 
        // txtServer
        // 
        this.txtServer.Location = new Point(15, 57);
        this.txtServer.Name = "txtServer";
        this.txtServer.Size = new Size(370, 25);
        this.txtServer.TabIndex = 1;
        this.txtServer.Text = "localhost";
        // 
        // lblDatabase
        // 
        this.lblDatabase.AutoSize = true;
        this.lblDatabase.Location = new Point(15, 90);
        this.lblDatabase.Name = "lblDatabase";
        this.lblDatabase.Size = new Size(107, 19);
        this.lblDatabase.TabIndex = 2;
        this.lblDatabase.Text = "Database Name:";
        // 
        // txtDatabase
        // 
        this.txtDatabase.Location = new Point(15, 112);
        this.txtDatabase.Name = "txtDatabase";
        this.txtDatabase.Size = new Size(370, 25);
        this.txtDatabase.TabIndex = 3;
        this.txtDatabase.Text = "HardwareShopDB";
        // 
        // chkWindowsAuth
        // 
        this.chkWindowsAuth.AutoSize = true;
        this.chkWindowsAuth.Location = new Point(15, 150);
        this.chkWindowsAuth.Name = "chkWindowsAuth";
        this.chkWindowsAuth.Size = new Size(197, 23);
        this.chkWindowsAuth.TabIndex = 4;
        this.chkWindowsAuth.Text = "Use Windows Authentication";
        this.chkWindowsAuth.UseVisualStyleBackColor = true;
        this.chkWindowsAuth.CheckedChanged += new EventHandler(this.chkWindowsAuth_CheckedChanged);
        // 
        // lblUsername
        // 
        this.lblUsername.AutoSize = true;
        this.lblUsername.Location = new Point(15, 180);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new Size(75, 19);
        this.lblUsername.TabIndex = 5;
        this.lblUsername.Text = "Username:";
        // 
        // txtUsername
        // 
        this.txtUsername.Location = new Point(15, 202);
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new Size(175, 25);
        this.txtUsername.TabIndex = 6;
        this.txtUsername.Text = "sa";
        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = true;
        this.lblPassword.Location = new Point(200, 180);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new Size(70, 19);
        this.lblPassword.TabIndex = 7;
        this.lblPassword.Text = "Password:";
        // 
        // txtPassword
        // 
        this.txtPassword.Location = new Point(200, 202);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '●';
        this.txtPassword.Size = new Size(185, 25);
        this.txtPassword.TabIndex = 8;
        // 
        // lblHelp
        // 
        this.lblHelp.Font = new Font("Segoe UI", 8F);
        this.lblHelp.ForeColor = Color.Gray;
        this.lblHelp.Location = new Point(15, 235);
        this.lblHelp.Name = "lblHelp";
        this.lblHelp.Size = new Size(370, 35);
        this.lblHelp.TabIndex = 9;
        this.lblHelp.Text = "For LAN: Use server PC's IP address (e.g., 192.168.1.100)\nFor local: Use localhost or (local) or .\\SQLEXPRESS";
        // 
        // btnTest
        // 
        this.btnTest.BackColor = Color.FromArgb(0, 122, 204);
        this.btnTest.FlatAppearance.BorderSize = 0;
        this.btnTest.FlatStyle = FlatStyle.Flat;
        this.btnTest.Font = new Font("Segoe UI", 10F);
        this.btnTest.ForeColor = Color.White;
        this.btnTest.Location = new Point(20, 340);
        this.btnTest.Name = "btnTest";
        this.btnTest.Size = new Size(130, 35);
        this.btnTest.TabIndex = 2;
        this.btnTest.Text = "Test Connection";
        this.btnTest.UseVisualStyleBackColor = false;
        this.btnTest.Click += new EventHandler(this.btnTest_Click);
        // 
        // btnSave
        // 
        this.btnSave.BackColor = Color.FromArgb(40, 167, 69);
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.FlatStyle = FlatStyle.Flat;
        this.btnSave.Font = new Font("Segoe UI", 10F);
        this.btnSave.ForeColor = Color.White;
        this.btnSave.Location = new Point(290, 340);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new Size(130, 35);
        this.btnSave.TabIndex = 3;
        this.btnSave.Text = "Save";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += new EventHandler(this.btnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.BackColor = Color.FromArgb(108, 117, 125);
        this.btnCancel.FlatAppearance.BorderSize = 0;
        this.btnCancel.FlatStyle = FlatStyle.Flat;
        this.btnCancel.Font = new Font("Segoe UI", 10F);
        this.btnCancel.ForeColor = Color.White;
        this.btnCancel.Location = new Point(155, 340);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new Size(130, 35);
        this.btnCancel.TabIndex = 4;
        this.btnCancel.Text = "Cancel";
        this.btnCancel.UseVisualStyleBackColor = false;
        this.btnCancel.Click += new EventHandler(this.btnCancel_Click);
        // 
        // lblStatus
        // 
        this.lblStatus.Font = new Font("Segoe UI", 9F);
        this.lblStatus.Location = new Point(20, 385);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(400, 25);
        this.lblStatus.TabIndex = 5;
        this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // ConnectionSettingsForm
        // 
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.BackColor = Color.White;
        this.ClientSize = new Size(440, 420);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnTest);
        this.Controls.Add(this.groupBox1);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ConnectionSettingsForm";
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Connection Settings";
        this.groupBox1.ResumeLayout(false);
        this.groupBox1.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private GroupBox groupBox1;
    private Label lblServer;
    private TextBox txtServer;
    private Label lblDatabase;
    private TextBox txtDatabase;
    private CheckBox chkWindowsAuth;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblHelp;
    private Button btnTest;
    private Button btnSave;
    private Button btnCancel;
    private Label lblStatus;
}
