using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HardwareShopPOS.Services;

public class AppSettings
{
    public string ConnectionString { get; set; } = "";
    public string CompanyName { get; set; } = "Hardware Shop";
    public string CompanyAddress { get; set; } = "";
    public string CompanyPhone { get; set; } = "";
    public string CompanyEmail { get; set; } = "";
    public string CurrencySymbol { get; set; } = "Rs.";
    public string RetailInvoicePrefix { get; set; } = "RET";
    public string WholesaleInvoicePrefix { get; set; } = "WHS";
    public string QuotationPrefix { get; set; } = "QUO";
    public string PurchaseOrderPrefix { get; set; } = "PO";
    public string GRNPrefix { get; set; } = "GRN";
    public string PaymentReceiptPrefix { get; set; } = "PAY";
    public string AdjustmentPrefix { get; set; } = "ADJ";
    public string DispatchPrefix { get; set; } = "DSP";
    public decimal DefaultTaxRate { get; set; } = 0;
    public bool AllowNegativeStock { get; set; } = true;
    public string PrinterName { get; set; } = "";

    private static readonly string SettingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

    public static AppSettings Load()
    {
        var settings = new AppSettings();
        
        if (File.Exists(SettingsPath))
        {
            try
            {
                var json = File.ReadAllText(SettingsPath);
                var obj = JObject.Parse(json);
                
                settings.ConnectionString = obj["ConnectionStrings"]?["DefaultConnection"]?.ToString() ?? "";
                
                var appSettings = obj["AppSettings"];
                if (appSettings != null)
                {
                    settings.CompanyName = appSettings["CompanyName"]?.ToString() ?? "Hardware Shop";
                    settings.CompanyAddress = appSettings["CompanyAddress"]?.ToString() ?? "";
                    settings.CompanyPhone = appSettings["CompanyPhone"]?.ToString() ?? "";
                    settings.CompanyEmail = appSettings["CompanyEmail"]?.ToString() ?? "";
                    settings.CurrencySymbol = appSettings["CurrencySymbol"]?.ToString() ?? "Rs.";
                    settings.RetailInvoicePrefix = appSettings["RetailInvoicePrefix"]?.ToString() ?? "RET";
                    settings.WholesaleInvoicePrefix = appSettings["WholesaleInvoicePrefix"]?.ToString() ?? "WHS";
                    settings.QuotationPrefix = appSettings["QuotationPrefix"]?.ToString() ?? "QUO";
                    settings.PurchaseOrderPrefix = appSettings["PurchaseOrderPrefix"]?.ToString() ?? "PO";
                    settings.GRNPrefix = appSettings["GRNPrefix"]?.ToString() ?? "GRN";
                    settings.PaymentReceiptPrefix = appSettings["PaymentReceiptPrefix"]?.ToString() ?? "PAY";
                    settings.AdjustmentPrefix = appSettings["AdjustmentPrefix"]?.ToString() ?? "ADJ";
                    settings.DispatchPrefix = appSettings["DispatchPrefix"]?.ToString() ?? "DSP";
                    settings.DefaultTaxRate = decimal.Parse(appSettings["DefaultTaxRate"]?.ToString() ?? "0");
                    settings.AllowNegativeStock = bool.Parse(appSettings["AllowNegativeStock"]?.ToString() ?? "true");
                    settings.PrinterName = appSettings["PrinterName"]?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading settings: {ex.Message}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        
        return settings;
    }

    public void Save()
    {
        var obj = new JObject
        {
            ["ConnectionStrings"] = new JObject
            {
                ["DefaultConnection"] = ConnectionString
            },
            ["AppSettings"] = new JObject
            {
                ["CompanyName"] = CompanyName,
                ["CompanyAddress"] = CompanyAddress,
                ["CompanyPhone"] = CompanyPhone,
                ["CompanyEmail"] = CompanyEmail,
                ["CurrencySymbol"] = CurrencySymbol,
                ["RetailInvoicePrefix"] = RetailInvoicePrefix,
                ["WholesaleInvoicePrefix"] = WholesaleInvoicePrefix,
                ["QuotationPrefix"] = QuotationPrefix,
                ["PurchaseOrderPrefix"] = PurchaseOrderPrefix,
                ["GRNPrefix"] = GRNPrefix,
                ["PaymentReceiptPrefix"] = PaymentReceiptPrefix,
                ["AdjustmentPrefix"] = AdjustmentPrefix,
                ["DispatchPrefix"] = DispatchPrefix,
                ["DefaultTaxRate"] = DefaultTaxRate,
                ["AllowNegativeStock"] = AllowNegativeStock,
                ["PrinterName"] = PrinterName
            }
        };

        File.WriteAllText(SettingsPath, obj.ToString(Formatting.Indented));
    }
}
