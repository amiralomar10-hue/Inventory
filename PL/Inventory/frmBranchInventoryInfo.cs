using BLL;
using BLL.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PL.Inventory
{
    public partial class frmBranchInventoryInfo : Form
    {
        int _branchInventoryId;
        clsBranchInventory branchInventory;

        public frmBranchInventoryInfo()
        {
            InitializeComponent();
            _branchInventoryId = -1;
            branchInventory = new clsBranchInventory();
        }

        public frmBranchInventoryInfo(int branchInventoryId)
        {
            InitializeComponent();
            _branchInventoryId = branchInventoryId;
            branchInventory = clsBranchInventory.GetBranchInventoryByID(_branchInventoryId);
            if (branchInventory == null) return;

            tlbInventoryID.Text = branchInventory.BranchInventoryID.ToString();
            tQuantity.Text = branchInventory.Quantity.ToString();
            tReorderLevel.Text = branchInventory.ReorderLimit.ToString();
        }

        private void FillBranchComboBox()
        {
            if (!clsGlobalSession.IsGeneralManager)
            {
                int? branchId = clsGlobalSession.CurrentUser?.BranchID;
                if (!branchId.HasValue)
                {
                    cbBranch.DataSource = null;
                    return;
                }

                var branch = clsBranches.GetBranchByID(branchId.Value);
                if (branch == null)
                {
                    cbBranch.DataSource = null;
                    return;
                }

                cbBranch.DataSource = new List<clsBranches> { branch };
                cbBranch.DisplayMember = "BranchName";
                cbBranch.ValueMember = "BranchID";
                cbBranch.SelectedValue = branchId.Value;
                cbBranch.Enabled = false;
                return;
            }

            cbBranch.DataSource = clsBranches.GetAllBranches();
            cbBranch.DisplayMember = "BranchName";
            cbBranch.ValueMember = "BranchID";
            cbBranch.Enabled = true;
        }

        private void FillProductComboBox()
        {
            cbProduct.DataSource = clsProducts.GetAllProducts();
            cbProduct.DisplayMember = "ProductName";
            cbProduct.ValueMember = "ProductID";
        }

        private void frmBranchInventoryInfo_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage);

                FillBranchComboBox();
                FillProductComboBox();

                if (branchInventory != null && branchInventory.mode == clsBranchInventory.Mode.Update)
                {
                    clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage, branchInventory.BranchID);
                    cbBranch.SelectedValue = branchInventory.BranchID;
                    cbProduct.SelectedValue = branchInventory.ProductID;
                    cbBranch.Enabled = false;
                    cbProduct.Enabled = false;
                }
                else if (!clsGlobalSession.IsGeneralManager)
                {
                    cbBranch.SelectedValue = clsGlobalSession.CurrentUser.BranchID;
                    cbBranch.Enabled = false;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }

        private void bClose_Click(object sender, EventArgs e) => Close();

        private void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(tQuantity.Text.Trim(), out decimal quantity))
                {
                    MessageBox.Show("Please enter a valid numeric quantity.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tQuantity.Focus();
                    return;
                }

                if (quantity == 0)
                {
                    MessageBox.Show("Quantity cannot be zero.", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tQuantity.Focus();
                    return;
                }

                if (!decimal.TryParse(tReorderLevel.Text.Trim(), out decimal reorderLimit))
                {
                    MessageBox.Show("Please enter a valid numeric reorder level.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tReorderLevel.Focus();
                    return;
                }

                int selectedBranchId = clsGlobalSession.IsGeneralManager
                    ? Convert.ToInt32(cbBranch.SelectedValue)
                    : (clsGlobalSession.BranchID ?? 0);

                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage, selectedBranchId);

                branchInventory.BranchID = selectedBranchId;
                branchInventory.ProductID = Convert.ToInt32(cbProduct.SelectedValue);
                branchInventory.Quantity = quantity;
                branchInventory.ReorderLimit = reorderLimit;

                if (branchInventory.mode != clsBranchInventory.Mode.Update)
                {
                    var existing = clsBranchInventory.GetBranchInventoryByBranchAndProduct(
                        branchInventory.BranchID, branchInventory.ProductID);

                    if (existing != null)
                    {
                        MessageBox.Show("This Product is already in this branch.", "Stop",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);

                        var result = MessageBox.Show(
                            "Do you want to update the existing inventory instead?",
                            "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            branchInventory.BranchInventoryID = existing.BranchInventoryID;
                            tlbInventoryID.Text = branchInventory.BranchInventoryID.ToString();
                            branchInventory.Quantity += existing.Quantity;
                            branchInventory.mode = clsBranchInventory.Mode.Update;
                        }
                        else
                        {
                            return;
                        }
                    }
                }

                if (branchInventory.Save())
                {
                    if (branchInventory.mode == clsBranchInventory.Mode.AddNew)
                    {
                        branchInventory.mode = clsBranchInventory.Mode.Update;
                        tlbInventoryID.Text = branchInventory.BranchInventoryID.ToString();
                    }

                    MessageBox.Show("Branch Inventory saved successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    MessageBox.Show("Data Save Failed.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}