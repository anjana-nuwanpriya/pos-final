namespace HardwareShopPOS.Forms;

partial class LoginForm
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
        this.panelMain = new Panel();
        this.panelLeft = new Panel();
        this.lblWelcome = new Label();
        this.lblSubtitle = new Label();
        this.panelRight = new Panel();
        this.lblTitle = new Label();
        this.lblUsername = new Label();
        this.txtUsername = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.btnLogin = new Button();
        this.btnSettings = new Button();
        this.btnExit = new Button();
        this.lblStatus = new Label();
        this.panelMain.SuspendLayout();
        this.panelLeft.SuspendLayout();
        this.panelRight.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelMain
        // 
        this.panelMain.Controls.Add(this.panelRight);
        this.panelMain.Controls.Add(this.panelLeft);
        this.panelMain.Dock = DockStyle.Fill;
        this.panelMain.Location = new Point(0, 0);
        this.panelMain.Name = "panelMain";
        this.panelMain.Size = new Size(700, 400);
        this.panelMain.TabIndex = 0;
        // 
        // panelLeft
        // 
        this.panelLeft.BackColor = Color.FromArgb(37, 99, 235);
        this.panelLeft.Controls.Add(this.lblSubtitle);
        this.panelLeft.Controls.Add(this.lblWelcome);
        this.panelLeft.Dock = DockStyle.Left;
        this.panelLeft.Location = new Point(0, 0);
        this.panelLeft.Name = "panelLeft";
        this.panelLeft.Size = new Size(280, 400);
        this.panelLeft.TabIndex = 0;
        // 
        // lblWelcome
        // 
        this.lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        this.lblWelcome.ForeColor = Color.White;
        this.lblWelcome.Location = new Point(20, 130);
        this.lblWelcome.Name = "lblWelcome";
        this.lblWelcome.Size = new Size(240, 80);
        this.lblWelcome.TabIndex = 0;
        this.lblWelcome.Text = "Hardware Shop";
        this.lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSubtitle
        // 
        this.lblSubtitle.Font = new Font("Segoe UI", 11F);
        this.lblSubtitle.ForeColor = Color.FromArgb(200, 220, 255);
        this.lblSubtitle.Location = new Point(20, 200);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new Size(240, 30);
        this.lblSubtitle.TabIndex = 1;
        this.lblSubtitle.Text = "Management System";
        this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // panelRight
        // 
        this.panelRight.BackColor = Color.White;
        this.panelRight.Controls.Add(this.lblStatus);
        this.panelRight.Controls.Add(this.btnExit);
        this.panelRight.Controls.Add(this.btnSettings);
        this.panelRight.Controls.Add(this.btnLogin);
        this.panelRight.Controls.Add(this.txtPassword);
        this.panelRight.Controls.Add(this.lblPassword);
        this.panelRight.Controls.Add(this.txtUsername);
        this.panelRight.Controls.Add(this.lblUsername);
        this.panelRight.Controls.Add(this.lblTitle);
        this.panelRight.Dock = DockStyle.Fill;
        this.panelRight.Location = new Point(280, 0);
        this.panelRight.Name = "panelRight";
        this.panelRight.Padding = new Padding(40);
        this.panelRight.Size = new Size(420, 400);
        this.panelRight.TabIndex = 1;
        // 
        // lblTitle
        // 
        this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        this.lblTitle.ForeColor = Color.FromArgb(37, 99, 235);
        this.lblTitle.Location = new Point(40, 40);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new Size(340, 40);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Login";
        // 
        // lblUsername
        // 
        this.lblUsername.AutoSize = true;
        this.lblUsername.Font = new Font("Segoe UI", 10F);
        this.lblUsername.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblUsername.Location = new Point(40, 100);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new Size(75, 19);
        this.lblUsername.TabIndex = 1;
        this.lblUsername.Text = "Username";
        // 
        // txtUsername
        // 
        this.txtUsername.Font = new Font("Segoe UI", 11F);
        this.txtUsername.Location = new Point(40, 125);
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new Size(340, 27);
        this.txtUsername.TabIndex = 2;
        // 
        // lblPassword
        // 
        this.lblPassword.AutoSize = true;
        this.lblPassword.Font = new Font("Segoe UI", 10F);
        this.lblPassword.ForeColor = Color.FromArgb(60, 60, 60);
        this.lblPassword.Location = new Point(40, 170);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new Size(67, 19);
        this.lblPassword.TabIndex = 3;
        this.lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        this.txtPassword.Font = new Font("Segoe UI", 11F);
        this.txtPassword.Location = new Point(40, 195);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.PasswordChar = '●';
        this.txtPassword.Size = new Size(340, 27);
        this.txtPassword.TabIndex = 4;
        this.txtPassword.KeyPress += new KeyPressEventHandler(this.txtPassword_KeyPress);
        // 
        // btnLogin
        // 
        this.btnLogin.BackColor = Color.FromArgb(37, 99, 235);
        this.btnLogin.Cursor = Cursors.Hand;
        this.btnLogin.FlatAppearance.BorderSize = 0;
        this.btnLogin.FlatStyle = FlatStyle.Flat;
        this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.btnLogin.ForeColor = Color.White;
        this.btnLogin.Location = new Point(40, 250);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Size = new Size(340, 45);
        this.btnLogin.TabIndex = 5;
        this.btnLogin.Text = "Login";
        this.btnLogin.UseVisualStyleBackColor = false;
        this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
        // 
        // btnSettings
        // 
        this.btnSettings.BackColor = Color.FromArgb(100, 100, 100);
        this.btnSettings.Cursor = Cursors.Hand;
        this.btnSettings.FlatAppearance.BorderSize = 0;
        this.btnSettings.FlatStyle = FlatStyle.Flat;
        this.btnSettings.Font = new Font("Segoe UI", 9F);
        this.btnSettings.ForeColor = Color.White;
        this.btnSettings.Location = new Point(40, 310);
        this.btnSettings.Name = "btnSettings";
        this.btnSettings.Size = new Size(165, 35);
        this.btnSettings.TabIndex = 6;
        this.btnSettings.Text = "⚙ Connection Settings";
        this.btnSettings.UseVisualStyleBackColor = false;
        this.btnSettings.Click += new EventHandler(this.btnSettings_Click);
        // 
        // btnExit
        // 
        this.btnExit.BackColor = Color.FromArgb(220, 53, 69);
        this.btnExit.Cursor = Cursors.Hand;
        this.btnExit.FlatAppearance.BorderSize = 0;
        this.btnExit.FlatStyle = FlatStyle.Flat;
        this.btnExit.Font = new Font("Segoe UI", 9F);
        this.btnExit.ForeColor = Color.White;
        this.btnExit.Location = new Point(215, 310);
        this.btnExit.Name = "btnExit";
        this.btnExit.Size = new Size(165, 35);
        this.btnExit.TabIndex = 7;
        this.btnExit.Text = "Exit";
        this.btnExit.UseVisualStyleBackColor = false;
        this.btnExit.Click += new EventHandler(this.btnExit_Click);
        // 
        // lblStatus
        // 
        this.lblStatus.Font = new Font("Segoe UI", 9F);
        this.lblStatus.ForeColor = Color.Gray;
        this.lblStatus.Location = new Point(40, 355);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new Size(340, 25);
        this.lblStatus.TabIndex = 8;
        this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        this.AcceptButton = this.btnLogin;
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(700, 400);
        this.Controls.Add(this.panelMain);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "Hardware Shop - Login";
        this.panelMain.ResumeLayout(false);
        this.panelLeft.ResumeLayout(false);
        this.panelRight.ResumeLayout(false);
        this.panelRight.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private Panel panelMain;
    private Panel panelLeft;
    private Panel panelRight;
    private Label lblWelcome;
    private Label lblSubtitle;
    private Label lblTitle;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnSettings;
    private Button btnExit;
    private Label lblStatus;
}
