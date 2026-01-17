using System;
using System.Windows.Forms;

namespace HardwareShopPOS.Forms
{
    public partial class InvoicePrintForm : Form
    {
        private readonly Guid _salesId;
        private readonly string _salesType;

        public InvoicePrintForm(Guid salesId, string salesType)
        {
            _salesId = salesId;
            _salesType = salesType;
            InitializeComponent();
        }

        private void InvoicePrintForm_Load(object sender, EventArgs e)
        {
            lblInvoiceInfo.Text =
                "Invoice Preview\n\n" +
                $"Sales ID   : {_salesId}\n" +
                $"Sales Type : {_salesType}";
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Printer integration goes here",
                "Print",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
