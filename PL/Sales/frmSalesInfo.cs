using BLL;
using BLL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace PL.Sales
{
    public partial class frmSalesInfo : Form
    {
        private readonly List<mdlSaleDetails> _items = new List<mdlSaleDetails>();

        public frmSalesInfo()
        {
            InitializeComponent();
        }

        private void frmSalesInfo_Load(object sender, EventArgs e)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesCreate);

            dtpInvoiceDate.Value = DateTime.Today;
            lbUserValue.Text = clsGlobalSession.CurrentUser.FullName;

            if (clsGlobalSession.IsGeneralManager)
            {
                DataTable dtBranches = clsBranches.GetAllBranches();
                cbBranch.DataSource = dtBranches;
                cbBranch.DisplayMember = "BranchName";
                cbBranch.ValueMember = "BranchID";
                cbBranch.Enabled = true;
            }
            else
            {
                int? branchId = clsGlobalSession.BranchID;
                if (!branchId.HasValue)
                    throw new InvalidOperationException("BranchManager session does not have a valid BranchID.");

                int branchIdValue = branchId.Value;
                clsBranches branch = clsBranches.GetBranchByID(branchIdValue);
                if (branch == null)
                    throw new InvalidOperationException($"Branch with ID {branchIdValue} was not found.");

                var branchItem = new[]
                {
                     new { BranchID = branch.BranchID, BranchName = branch.BranchName }
                };

                cbBranch.DataSource = branchItem;
                cbBranch.DisplayMember = "BranchName";
                cbBranch.ValueMember = "BranchID";
                cbBranch.SelectedValue = branch.BranchID;
                cbBranch.Enabled = false;
            }

            DataTable dtProducts = clsProducts.GetAllProducts();
            cbProduct.DataSource = dtProducts;
            cbProduct.DisplayMember = "ProductName";
            cbProduct.ValueMember = "ProductID";
        }
        private void cbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProduct.SelectedItem is DataRowView row)
                txtUnitPrice.Text = Convert.ToDecimal(row["Price"]).ToString("0.00");
        }

        private void bAddItem_Click(object sender, EventArgs e)
        {
            if (cbProduct.SelectedValue == null) return;

            int productId = Convert.ToInt32(cbProduct.SelectedValue);
            decimal qty = nudQuantity.Value;
            decimal price = decimal.TryParse(txtUnitPrice.Text, out decimal p) ? p : 0m;

            _items.Add(new mdlSaleDetails
            {
                ProductID = productId,
                Quantity = qty,
                UnitPrice = price
            });

            RefreshGrid();
        }

        private void bRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow == null) return;
            _items.RemoveAt(dgvDetails.CurrentRow.Index);
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvDetails.DataSource = null;
            dgvDetails.DataSource = new List<mdlSaleDetails>(_items);

            decimal total = 0m;
            foreach (var item in _items)
                total += item.Quantity * item.UnitPrice;

            tlbTotalAmount.Text = total.ToString("0.00");
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("Add at least one item.");
                return;
            }

            int branchId = clsGlobalSession.IsGeneralManager
                ? Convert.ToInt32(cbBranch.SelectedValue)
                : (int)clsGlobalSession.BranchID;

            clsSaleInvoices invoice = new clsSaleInvoices
            {
                BranchID = branchId,
                CreatedByUserID = clsGlobalSession.UserID,
                InvoiceDate = DateTime.Now,
                Status = enSaleInvoiceStatus.Completed, // أو Pending حسب منطقك
                SaleDetails = new List<mdlSaleDetails>(_items)
            };

            if (invoice.CreateSaleInvoice())
            {
                MessageBox.Show($"Sale invoice #{invoice.SaleInvoiceID} saved.");
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Failed to save sale invoice.");
            }
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}