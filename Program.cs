using HardwareShopPOS.Forms;
using HardwareShopPOS.Services;

namespace HardwareShopPOS;

static class Program
{
    public static AppSettings Settings { get; private set; } = null!;
    public static Employee? CurrentUser { get; set; }
    public static Store? CurrentStore { get; set; }

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        // Load settings
        Settings = AppSettings.Load();
        
        // Show login form first
        using (var loginForm = new LoginForm())
        {
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }
        }
    }
}
