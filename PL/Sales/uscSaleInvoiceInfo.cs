using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace PL.Sales
{
    public partial class uscSaleInvoiceInfo : UserControl
    {
        public uscSaleInvoiceInfo()
        {
            InitializeComponent();
        }
        public void LoadInvoice(int invoiceId)
        {
            var invoice = clsSaleInvoices.GetSaleInvoiceByID(invoiceId);
            if (invoice == null) return;

            lbInvoiceID.Text = $"Invoice #: {invoice.SaleInvoiceID}";
            lbBranch.Text = $"Branch: {invoice.Branches?.BranchName ?? invoice.BranchID.ToString()}";
            lbUser.Text = $"User: {invoice.CreatedByUser?.FullName ?? invoice.CreatedByUserID.ToString()}";
            lbDate.Text = $"Date: {invoice.InvoiceDate:yyyy-MM-dd}";
            lbStatus.Text = $"Status: {invoice.Status}";
            lbTotal.Text = $"Total: {invoice.TotalAmount:0.00}";

            DataTable dtDetails = clsSaleInvoices.GetSaleInvoiceDetails(invoiceId);
            dgvDetails.DataSource = dtDetails;
        }
    }
}