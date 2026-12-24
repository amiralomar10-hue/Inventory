using System;
using System.Windows.Forms;

namespace PL.Sales
{
    public partial class frmShowSaleInvoice : Form
    {
        private readonly int _invoiceId;

        public frmShowSaleInvoice(int invoiceId)
        {
            _invoiceId = invoiceId;
            InitializeComponent();
        }

        private void frmShowSaleInvoice_Load(object sender, EventArgs e)
        {
            uscInfo.LoadInvoice(_invoiceId);
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}