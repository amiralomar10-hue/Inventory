using System;
using System.Windows.Forms;
using BLL;
using BLL.Models;

namespace PL.Purchases
{
    public partial class frmShowPurchaseInvoice : Form
    {
        private readonly int _purchaseInvoiceId;

        public frmShowPurchaseInvoice(int purchaseInvoiceId)
        {
            InitializeComponent();
            _purchaseInvoiceId = purchaseInvoiceId;
        }

        private void frmShowPurchaseInvoice_Load(object sender, EventArgs e)
        {
            try
            {
                if (clsGlobalSession.RoleID == (int)RoleIds.SalesStaff)
                    throw new UnauthorizedAccessException("Sales staff are not allowed to view purchase invoices.");

                bool canView = clsGlobalSession.HasPermission(PermissionCodes.PurchasesCreate)
                            || clsGlobalSession.HasPermission(PermissionCodes.PurchasesApprove)
                            || clsGlobalSession.HasPermission(PermissionCodes.PurchasesReceive);

                if (!canView)
                    throw new UnauthorizedAccessException("You do not have permission to view purchase invoices.");

                var invoice = clsPurachaseInvoies.GetPurchaseInvoiceByID(_purchaseInvoiceId);
                if (invoice == null)
                {
                    MessageBox.Show("Purchase invoice not found.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BeginInvoke(new Action(this.Close));
                    return;
                }

                Text = $"Purchase Invoice #{_purchaseInvoiceId}";
                ibHeader.Text = $"Purchase Invoice #{_purchaseInvoiceId} Details";
                usePurchaseInvoiceInfo1.LoadPurchaseInvoice(_purchaseInvoiceId);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }

        private void bClose_Click(object sender, EventArgs e) => Close();

        private void hopeButton1_Click(object sender, EventArgs e) => this.Close();
    }
}