using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using BLL.Models;

namespace PL.Adjustments
{
    public partial class frmAddStockAdjustment : Form
    {
        private readonly int? _presetBranchId;

        public frmAddStockAdjustment(int? branchId = null)
        {
            _presetBranchId = branchId;
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += frmAddStockAdjustment_Load;
            bSave.Click += bSave_Click;
            bCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        private int? ResolveScopedBranchId()
        {
            bool isGeneralManager = clsGlobalSession.IsGeneralManager
                                    || clsGlobalSession.RoleID == (int)RoleIds.GeneralManager;

            if (!isGeneralManager)
            {
                int? sessionBranchId = clsGlobalSession.CurrentUser?.BranchID ?? clsGlobalSession.BranchID;
                if (sessionBranchId.HasValue && sessionBranchId.Value > 0)
                    return sessionBranchId.Value;
            }

            return (_presetBranchId.HasValue && _presetBranchId.Value > 0) ? _presetBranchId : null;
        }

        private void frmAddStockAdjustment_Load(object sender, EventArgs e)
        {
            try
            {
                int? scopedBranchId = ResolveScopedBranchId();
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryAdjust, scopedBranchId);

                LoadBranches(scopedBranchId);
                LoadProducts();
                LoadTypes();
                LoadReasons();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
        }

        private void LoadBranches(int? scopedBranchId)
        {
            DataTable dtBranches = clsBranches.GetBranchesLookup();
            cmbBranch.DataSource = dtBranches;
            cmbBranch.DisplayMember = "BranchName";
            cmbBranch.ValueMember = "BranchID";

            bool isGeneralManager = clsGlobalSession.IsGeneralManager
                                    || clsGlobalSession.RoleID == (int)RoleIds.GeneralManager;

            if (!isGeneralManager && scopedBranchId.HasValue)
            {
                cmbBranch.SelectedValue = scopedBranchId.Value;
                cmbBranch.Enabled = false;
                return;
            }

            cmbBranch.Enabled = true;
            if (scopedBranchId.HasValue)
            {
                cmbBranch.SelectedValue = scopedBranchId.Value;
            }
        }

        private void LoadProducts()
        {
            DataTable dtProducts = clsProducts.GetAllProducts();
            cmbProduct.DataSource = dtProducts;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
        }

        private void LoadTypes()
        {
            cmbType.Items.Clear();
            cmbType.Items.Add(new ComboBoxItem("Increase (+)", enAdjustmentType.Increase));
            cmbType.Items.Add(new ComboBoxItem("Decrease (-)", enAdjustmentType.Decrease));
            cmbType.SelectedIndex = 0;
        }

        private void LoadReasons()
        {
            cmbReason.Items.Clear();
            cmbReason.Items.AddRange(new object[]
            {
                "Physical Inventory Count Variance",
                "Damaged Goods",
                "Expired Stock",
                "Lost or Missing Items",
                "Theft / Shrinkage",
                "Supplier Bonus / Free Samples",
                "Data Entry Correction",
                "Internal Consumption / Sample Use",
                "Other"
            });
            cmbReason.SelectedIndex = 0;
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            if (cmbBranch.SelectedValue == null || cmbProduct.SelectedValue == null || cmbType.SelectedItem == null)
            {
                MessageBox.Show("Please select branch, product, and adjustment type.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numQuantity.Value <= 0m)
            {
                MessageBox.Show("Quantity must be greater than zero.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string reason = cmbReason.Text?.Trim();
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Please select an adjustment reason.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbReason.Focus();
                return;
            }

            int branchId = Convert.ToInt32(cmbBranch.SelectedValue);
            int productId = Convert.ToInt32(cmbProduct.SelectedValue);
            enAdjustmentType adjType = ((ComboBoxItem)cmbType.SelectedItem).Value;

            var confirm = MessageBox.Show(
                $"Execute {adjType} adjustment of {numQuantity.Value:0.###} for this branch?",
                "Confirm Stock Adjustment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            var adjustment = new clsStockAdjustment
            {
                BranchID = branchId,
                ProductID = productId,
                AdjustmentType = adjType,
                Reason = reason
            };

            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryAdjust, branchId);

                if (adjustment.Create(numQuantity.Value, clsGlobalSession.UserID, out string errorMessage))
                {
                    MessageBox.Show($"Stock adjustment #{adjustment.AdjustmentID} created successfully.",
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

        private sealed class ComboBoxItem
        {
            public string Text { get; }
            public enAdjustmentType Value { get; }
            public ComboBoxItem(string text, enAdjustmentType value) { Text = text; Value = value; }
            public override string ToString() => Text;
        }
    }
}