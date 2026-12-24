using BLL;
using BLL.Models;
using clsGolbal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace PL
{
    public partial class frmPurchasesInfo : Form
    {
        private DataTable _detailsTable;

        public frmPurchasesInfo()
        {
            InitializeComponent();
            InitializeDetailsTable();
        }

        private void InitializeDetailsTable()
        {
            _detailsTable = new DataTable();
            _detailsTable.Columns.Add("ProductID", typeof(int));
            _detailsTable.Columns.Add("ProductName", typeof(string));
            _detailsTable.Columns.Add("Quantity", typeof(decimal));
            _detailsTable.Columns.Add("UnitCost", typeof(decimal));
            _detailsTable.Columns.Add("LineTotal", typeof(decimal), "Quantity * UnitCost");
        }

        private void ConfigureDetailsGridColumns()
        {
            dgvDetails.AutoGenerateColumns = false;
            dgvDetails.Columns.Clear();

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductID",
                DataPropertyName = "ProductID",
                HeaderText = "Product ID",
                Visible = false
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                DataPropertyName = "ProductName",
                HeaderText = "Product",
                FillWeight = 40
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                DataPropertyName = "Quantity",
                HeaderText = "Qty",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Format = "N0"
                }
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UnitCost",
                DataPropertyName = "UnitCost",
                HeaderText = "Unit Cost",
                FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N2"
                }
            });

            dgvDetails.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "LineTotal",
                DataPropertyName = "LineTotal",
                HeaderText = "Total",
                FillWeight = 25,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N2"
                }
            });
        }

        private void FillBranchComboBox()
        {
            if (clsGlobalSession.IsGeneralManager)
            {
                cbBranch.DataSource = clsBranches.GetAllBranches();
                cbBranch.DisplayMember = "BranchName";
                cbBranch.ValueMember = "BranchID";
                cbBranch.SelectedIndex = -1;
                cbBranch.Enabled = true;
            }
            else
            {
                int? branchId = clsGlobalSession.BranchID;
                if (!branchId.HasValue || branchId.Value <= 0)
                    throw new InvalidOperationException("Current user is not assigned to a valid branch.");

                clsBranches branch = clsBranches.GetBranchByID(branchId.Value);
                if (branch == null)
                    throw new InvalidOperationException($"Branch #{branchId.Value} was not found.");

                cbBranch.DataSource = new[]
                {
                    new { BranchID = branch.BranchID, BranchName = branch.BranchName }
                };
                cbBranch.DisplayMember = "BranchName";
                cbBranch.ValueMember = "BranchID";
                cbBranch.SelectedValue = branch.BranchID;
                cbBranch.Enabled = false;
            }
        }

        private void FillProductComboBox()
        {
            cbProduct.DataSource = clsProducts.GetAllProducts();
            cbProduct.DisplayMember = "ProductName";
            cbProduct.ValueMember = "ProductID";
            cbProduct.SelectedIndex = -1;
        }

        private void FillSuppliersComboBox()
        {
            cbSupplier.DataSource = clsSuppliers.GetAllSuppliers();
            cbSupplier.DisplayMember = "SupplierName";
            cbSupplier.ValueMember = "SupplierID";
            cbSupplier.SelectedIndex = -1;
        }
        private void frmPurchasesInfo_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.PurchasesCreate);

                ConfigureDetailsGridColumns();
                dgvDetails.DataSource = _detailsTable;

                FillSuppliersComboBox();
                FillBranchComboBox();
                FillProductComboBox();

                dtpInvoiceDate.Value = DateTime.Today;
                lbUserValue.Text = clsGlobalSession.CurrentUser != null
                    ? clsGlobalSession.CurrentUser.FullName
                    : (GolbalUser.CurrentUser != null ? GolbalUser.CurrentUser.FullName : string.Empty);

                nudQuantity.Value = 1;
                RecalculateTotal();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading purchase form:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                BeginInvoke(new Action(this.Close));
            }
        }

        private void RecalculateTotal()
        {
            decimal total = 0m;
            if (_detailsTable != null)
            {
                foreach (DataRow row in _detailsTable.Rows)
                {
                    total += Convert.ToDecimal(row["LineTotal"]);
                }
            }

            tlbTotalAmount.Text = total.ToString("N2", CultureInfo.CurrentCulture);
        }

        private void bAddItem_Click(object sender, EventArgs e)
        {
            if (cbProduct.SelectedValue == null || !int.TryParse(cbProduct.SelectedValue.ToString(), out int productId))
            {
                MessageBox.Show("Please select a valid product.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtUnitCost.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal unitCost) || unitCost <= 0)
            {
                MessageBox.Show("Please enter a valid unit cost greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal qty = nudQuantity.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow existingRow = _detailsTable.AsEnumerable()
                .FirstOrDefault(r => r.Field<int>("ProductID") == productId);

            if (existingRow != null)
            {
                existingRow["Quantity"] = existingRow.Field<decimal>("Quantity") + qty;
                existingRow["UnitCost"] = unitCost;
            }
            else
            {
                _detailsTable.Rows.Add(productId, cbProduct.Text, qty, unitCost);
            }

            RecalculateTotal();

            cbProduct.SelectedIndex = -1;
            nudQuantity.Value = 1;
            txtUnitCost.Clear();
            cbProduct.Focus();
        }

        private void bRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvDetails.CurrentRow == null || dgvDetails.CurrentRow.Index < 0)
                return;

            int rowIndex = dgvDetails.CurrentRow.Index;
            if (rowIndex < _detailsTable.Rows.Count)
            {
                _detailsTable.Rows.RemoveAt(rowIndex);
                RecalculateTotal();
            }
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            if (clsGlobalSession.CurrentUser == null && GolbalUser.CurrentUser == null && !clsGlobalSession.IsLoggedIn)
            {
                MessageBox.Show("Current user session is not initialized.", "Authentication",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbSupplier.SelectedValue == null || !int.TryParse(cbSupplier.SelectedValue.ToString(), out int supplierId))
            {
                MessageBox.Show("Please select a supplier.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int branchId;
            if (clsGlobalSession.IsGeneralManager)
            {
                if (cbBranch.SelectedValue == null || !int.TryParse(cbBranch.SelectedValue.ToString(), out branchId))
                {
                    MessageBox.Show("Please select a branch.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                branchId = clsGlobalSession.BranchID ?? 0;
                if (branchId <= 0)
                {
                    MessageBox.Show("Your account is not assigned to a valid branch.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (_detailsTable == null || _detailsTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one item to the invoice.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.PurchasesCreate, branchId);

                int createdByUserId = clsGlobalSession.UserID > 0
                    ? clsGlobalSession.UserID
                    : GolbalUser.CurrentUser.UserID;

                var invoice = new clsPurachaseInvoies
                {
                    SupplierID = supplierId,
                    BranchID = branchId,
                    CreatedByUserID = createdByUserId,
                    PurchaseDetails = new List<mdlPurchaseDetails>()
                };

                foreach (DataRow row in _detailsTable.Rows)
                {
                    invoice.PurchaseDetails.Add(new mdlPurchaseDetails
                    {
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        Quantity = Convert.ToInt32(row["Quantity"]),
                        UnitCost = Convert.ToDecimal(row["UnitCost"])
                    });
                }

                bool isSaved = invoice.CreatePurchaseInvoice();

                if (isSaved)
                {
                    MessageBox.Show($"Purchase invoice #{invoice.PurchaseInvoiceID} saved successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to save purchase invoice.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving invoice:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bClose_Click(object sender, EventArgs e) => this.Close();
    }
}