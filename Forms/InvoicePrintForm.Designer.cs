namespace HardwareShopPOS.Forms
{
    partial class InvoicePrintForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblInvoiceInfo;
        private System.Windows.Forms.Button btnPrint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblInvoiceInfo = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblInvoiceInfo
            // 
            this.lblInvoiceInfo.AutoSize = true;
            this.lblInvoiceInfo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblInvoiceInfo.Location = new System.Drawing.Point(30, 30);
            this.lblInvoiceInfo.Name = "lblInvoiceInfo";
            this.lblInvoiceInfo.Size = new System.Drawing.Size(140, 21);
            this.lblInvoiceInfo.TabIndex = 0;
            this.lblInvoiceInfo.Text = "Invoice Preview";
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(30, 120);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(120, 40);
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "Print Invoice";
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // InvoicePrintForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.lblInvoiceInfo);
            this.Name = "InvoicePrintForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Invoice Print";
            this.Load += new System.EventHandler(this.InvoicePrintForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
