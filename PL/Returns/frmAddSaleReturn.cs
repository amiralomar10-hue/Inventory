using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using BLL.Models;

namespace PL.Returns
{
    public partial class frmAddSaleReturn : Form
    {
        private readonly int? _presetBranchId;
        private int _loadedInvoiceBranchId;

        public frmAddSaleReturn(int? branchId = null)
        {
            _presetBranchId = branchId;
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += frmAddSaleReturn_Load;
            bLoadInvoice.Click += bLoadInvoice_Click;
            bSave.Click += bSave_Click;
            bCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private void frmAddSaleReturn_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.SalesReturnCreate, _presetBranchId);
                SetupGrid();
                LoadReturnReasons();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
        }

        private void LoadReturnReasons()
        {
            cmbReason.Items.Clear();
            cmbReason.Items.AddRange(new object[]
            {
                "Damaged or Defective Item",
                "Wrong Item Delivered",
                "Expired Product",
                "Customer Changed Mind",
                "Quantity Mismatch",
                "Duplicate Billing",
                "Not Matching Description",
                "Other"
            });
            cmbReason.SelectedIndex = 0;
        }

        private void SetupGrid()
        {
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductID", HeaderText = "Product ID", ReadOnly = true, Width = 90 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", HeaderText = "Product", ReadOnly = true, FillWeight = 220 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "SoldQty", HeaderText = "Sold Qty", ReadOnly = true, Width = 95 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "UnitPrice", HeaderText = "Unit Price", ReadOnly = true, Width = 100 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ReturnQty", HeaderText = "Return Qty", ReadOnly = false, Width = 110 });
        }

        private void bLoadInvoice_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInvoiceID.Text.Trim(), out int invoiceId) || invoiceId <= 0)
            {
                MessageBox.Show("Enter a valid Sale Invoice ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var invoice = clsSaleInvoices.GetSaleInvoiceByID(invoiceId);
            if (invoice == null)
            {
                MessageBox.Show("Invoice not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _loadedInvoiceBranchId = invoice.BranchID;
            dgvItems.Rows.Clear();

            // اربط مصدر بنود الفاتورة حسب دالة التفاصيل الموجودة في clsSaleInvoices لديك
            DataTable dtDetails = clsSaleInvoices.GetSaleInvoiceDetails(invoiceId);
            if (dtDetails == null || dtDetails.Rows.Count == 0)
            {
                MessageBox.Show("No items found for this invoice.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataRow row in dtDetails.Rows)
            {
                int productId = Convert.ToInt32(row["ProductID"]);
                string productName = dtDetails.Columns.Contains("ProductName") ? row["ProductName"].ToString() : productId.ToString();
                decimal soldQty = Convert.ToDecimal(row["Quantity"]);
                decimal unitPrice = Convert.ToDecimal(row["UnitPrice"]);

                dgvItems.Rows.Add(productId, productName, soldQty, unitPrice, 0m);
            }
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInvoiceID.Text.Trim(), out int invoiceId) || invoiceId <= 0)
            {
                MessageBox.Show("Please load a valid Sale Invoice first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = cmbReason.Text?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Please select a return reason.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbReason.Focus();
                return;
            }

            var saleReturn = new clsSaleReturn
            {
                SaleInvoiceID = invoiceId,
                BranchID = _loadedInvoiceBranchId > 0 ? _loadedInvoiceBranchId : (_presetBranchId ?? 0),
                Reason = reason
            };

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;

                if (!decimal.TryParse(Convert.ToString(row.Cells["ReturnQty"].Value), out decimal returnQty) || returnQty <= 0m)
                    continue;

                int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                decimal unitPrice = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                saleReturn.AddDetail(productId, returnQty, unitPrice);
            }

            if (saleReturn.Details.Count == 0)
            {
                MessageBox.Show("Enter a return quantity greater than 0 for at least one product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (saleReturn.Create(clsGlobalSession.UserID, out string errorMessage))
                {
                    MessageBox.Show(
                        $"Sale Return #{saleReturn.ReturnID} created successfully.\nTotal Refund: {saleReturn.TotalAmount:0.00}",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}