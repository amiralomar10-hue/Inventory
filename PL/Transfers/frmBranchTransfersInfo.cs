using BLL;
using BLL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace PL.Transfers
{
    public partial class frmBranchTransfersInfo : Form
    {
        private readonly int _transferId = -1;
        private clsBranchTransfer _transfer;
        private readonly List<mdlTransferDetails> _items = new List<mdlTransferDetails>();

        public frmBranchTransfersInfo()
        {
            InitializeComponent();
            WireEvents();
        }

        public frmBranchTransfersInfo(int transferId) : this()
        {
            _transferId = transferId;
        }

        private void WireEvents()
        {
            this.Load += frmBranchTransfersInfo_Load;
            btnAddItem.Click += btnAddItem_Click;
            btnRemoveItem.Click += btnRemoveItem_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void ApplyPermissions()
        {
            bool canCreate = clsGlobalSession.HasPermission(PermissionCodes.TransfersCreate);
            bool isEditable = canCreate && (_transfer == null || _transfer.Status == enBranchTransferStatus.Pending);

            cmbTargetBranch.Enabled = isEditable;
            cmbProduct.Enabled = isEditable;
            numQuantity.Enabled = isEditable;
            btnAddItem.Enabled = isEditable;
            btnRemoveItem.Enabled = isEditable;
            btnSave.Enabled = isEditable;
            btnSave.Visible = canCreate;

            cmbSourceBranch.Enabled = isEditable && clsGlobalSession.IsGeneralManager;
        }

        private void frmBranchTransfersInfo_Load(object sender, EventArgs e)
        {
            try
            {
                if (_transferId > 0)
                    clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView);
                else
                    clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersCreate);

                dtpRequestDate.Value = DateTime.Today;
                lblCreatedByValue.Text = clsGlobalSession.CurrentUser.FullName;

                if (_transferId > 0)
                    _transfer = clsBranchTransfer.GetBranchTransferByID(_transferId);
                else
                    _transfer = new clsBranchTransfer();

                DataTable dtBranches = clsBranches.GetBranchesLookup();

                if (clsGlobalSession.IsGeneralManager)
                {
                    cmbSourceBranch.DisplayMember = "BranchName";
                    cmbSourceBranch.ValueMember = "BranchID";
                    cmbSourceBranch.DataSource = dtBranches.Copy();
                    cmbSourceBranch.Enabled = true;
                }
                else
                {
                    int branchIdValue = clsGlobalSession.BranchID.Value;
                    var sourceItem = new[]
                    {
        new { BranchID = branchIdValue, BranchName = clsGlobalSession.CurrentUser.Branch.BranchName }
    };

                    cmbSourceBranch.DisplayMember = "BranchName";
                    cmbSourceBranch.ValueMember = "BranchID";
                    cmbSourceBranch.DataSource = sourceItem;
                    cmbSourceBranch.SelectedValue = branchIdValue;
                    cmbSourceBranch.Enabled = false;
                }

                // تعبئة فرع الهدف بكل الفروع ما عدا فرع المصدر (لغير المدير العام)
                DataView dvTarget = new DataView(dtBranches);
                if (!clsGlobalSession.IsGeneralManager)
                    dvTarget.RowFilter = $"BranchID <> {clsGlobalSession.BranchID.Value}";

                cmbTargetBranch.DisplayMember = "BranchName";
                cmbTargetBranch.ValueMember = "BranchID";
                cmbTargetBranch.DataSource = dvTarget;
                cmbTargetBranch.SelectedIndex = -1;
                cmbTargetBranch.Enabled = true;
                DataTable dtProducts = clsProducts.GetAllProducts();
                cmbProduct.DataSource = dtProducts;
                cmbProduct.DisplayMember = "ProductName";
                cmbProduct.ValueMember = "ProductID";

                if (_transferId > 0 && _transfer != null)
                {
                    if (clsGlobalSession.IsGeneralManager)
                        cmbSourceBranch.SelectedValue = _transfer.SourceBranchID;

                    cmbTargetBranch.SelectedValue = _transfer.TargetBranchID;
                    dtpRequestDate.Value = _transfer.RequestDate;
                    lblBannerTitle.Text = $"Edit Transfer Request #{_transfer.TransferID}";
                }

                ApplyPermissions();
                BindItemsGrid();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(new Action(this.Close));
            }
        }

        private void BindTargetBranchesWithoutAdmin(int currentBranchId)
        {
            try
            {
                DataTable dtBranches = clsBranches.GetAllBranches();
                if (dtBranches != null && dtBranches.Columns.Contains("BranchID"))
                {
                    var targets = new List<object>();
                    foreach (DataRow row in dtBranches.Rows)
                    {
                        if (row["BranchID"] == DBNull.Value) continue;
                        int id = Convert.ToInt32(row["BranchID"]);
                        if (id == currentBranchId) continue;

                        string name = dtBranches.Columns.Contains("BranchName")
                            ? row["BranchName"]?.ToString() ?? $"Branch #{id}"
                            : $"Branch #{id}";

                        targets.Add(new { BranchID = id, BranchName = name });
                    }

                    cmbTargetBranch.DataSource = targets;
                    cmbTargetBranch.DisplayMember = "BranchName";
                    cmbTargetBranch.ValueMember = "BranchID";
                    cmbTargetBranch.Enabled = targets.Count > 0;
                    return;
                }
            }
            catch (UnauthorizedAccessException)
            {
                // لا تملك صلاحية قراءة كل الفروع: نكتفي بالفرع الهدف الحالي إن وُجد في وضع العرض/التعديل
            }

            if (_transferId > 0 && _transfer != null && _transfer.TargetBranchID > 0)
            {
                clsBranches target = clsBranches.GetBranchByID(_transfer.TargetBranchID);
                var targetItem = new[]
                {
            new
            {
                BranchID = _transfer.TargetBranchID,
                BranchName = target?.BranchName ?? $"Branch #{_transfer.TargetBranchID}"
            }
        };

                cmbTargetBranch.DataSource = targetItem;
                cmbTargetBranch.DisplayMember = "BranchName";
                cmbTargetBranch.ValueMember = "BranchID";
                cmbTargetBranch.SelectedValue = _transfer.TargetBranchID;
            }
            else
            {
                cmbTargetBranch.DataSource = null;
            }

            cmbTargetBranch.Enabled = false;
        }
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedValue == null) return;
            int productId = Convert.ToInt32(cmbProduct.SelectedValue);
            decimal qty = numQuantity.Value;
            if (qty <= 0m) return;

            var existing = _items.Find(x => x.ProductID == productId);
            if (existing != null)
                existing.Quantity += qty;
            else
                _items.Add(new mdlTransferDetails(productId, qty));

            BindItemsGrid();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;
            int idx = dgvItems.CurrentRow.Index;
            if (idx >= 0 && idx < _items.Count)
            {
                _items.RemoveAt(idx);
                BindItemsGrid();
            }
        }

        private void BindItemsGrid()
        {
            dgvItems.DataSource = null;
            dgvItems.DataSource = new List<mdlTransferDetails>(_items);

            if (dgvItems.Columns["TransferDetailsID"] != null)
                dgvItems.Columns["TransferDetailsID"].Visible = false;
            if (dgvItems.Columns["TransferID"] != null)
                dgvItems.Columns["TransferID"].Visible = false;

            lblTotalItemsValue.Text = _items.Count.ToString();
        }

        private bool _isSaving;

private void btnSave_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;

            if (!clsGlobalSession.HasPermission(PermissionCodes.TransfersCreate))
            {
                MessageBox.Show("You do not have permission to save transfer requests.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSourceBranch.SelectedValue == null || cmbTargetBranch.SelectedValue == null)
            {
                MessageBox.Show("Please select both source and target branches.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sourceId = Convert.ToInt32(cmbSourceBranch.SelectedValue);
            int targetId = Convert.ToInt32(cmbTargetBranch.SelectedValue);

            if (sourceId <= 0 || targetId <= 0)
            {
                MessageBox.Show("Invalid source or target branch.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sourceId == targetId)
            {
                MessageBox.Show("Source and target branches must be different.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_items.Count == 0)
            {
                MessageBox.Show("Please add at least one product.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _transfer.SourceBranchID = sourceId;
            _transfer.TargetBranchID = targetId;
            _transfer.RequestDate = dtpRequestDate.Value;
            _transfer.TransferDetails = new List<mdlTransferDetails>(_items);

            _isSaving = true;
            btnSave.Enabled = false;

            try
            {
                bool ok;
                if (_transferId > 0)
                {
                    ok = _transfer.UpdateTransferRequest(clsGlobalSession.UserID);
                }
                else
                {
                    _transfer.RequestedByUserID = clsGlobalSession.UserID;
                    ok = _transfer.CreateTransferRequest();
                }

                if (ok)
                {
                    MessageBox.Show($"Transfer request #{_transfer.TransferID} saved.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Failed to save transfer request.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed and changes were rolled back:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                if (!IsDisposed)
                    btnSave.Enabled = true;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}