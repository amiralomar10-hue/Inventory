using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using BLL;

namespace PL.Purchases
{
    public partial class usePurchaseInvoiceInfo : UserControl
    {
        private int _purchaseInvoiceId = -1;

        public usePurchaseInvoiceInfo()
        {
            InitializeComponent();
        }

        public void ClearInfo()
        {
            _purchaseInvoiceId = -1;
            lbInvoiceIdValue.Text = "-";
            lbSupplierValue.Text = "-";
            lbBranchValue.Text = "-";
            lbDateValue.Text = "-";
            lbCreatedByValue.Text = "-";
            lbTotalValue.Text = "0.00";
            dgvItems.DataSource = null;
        }

        public void LoadPurchaseInvoice(int purchaseInvoiceId)
        {
            _purchaseInvoiceId = purchaseInvoiceId;

            if (_purchaseInvoiceId <= 0)
            {
                ClearInfo();
                return;
            }

            try
            {
                clsPurachaseInvoies invoice = clsPurachaseInvoies.GetPurchaseInvoiceByID(_purchaseInvoiceId);
                if (invoice == null)
                {
                    ClearInfo();
                    return;
                }

                lbInvoiceIdValue.Text = invoice.PurchaseInvoiceID.ToString();
                lbSupplierValue.Text = invoice.Supplier?.SupplierName ?? invoice.SupplierID.ToString();
                lbBranchValue.Text = invoice.Branch?.BranchName ?? invoice.BranchID.ToString();
                lbCreatedByValue.Text = invoice.CreatedByUser?.FullName ?? invoice.CreatedByUserID.ToString();
                lbDateValue.Text = invoice.InvoiceDate != DateTime.MinValue
                    ? invoice.InvoiceDate.ToString("yyyy/MM/dd", CultureInfo.CurrentCulture)
                    : "-";

                DataTable dtDetails = clsPurachaseInvoies.GetPurchaseDetailsByInvoiceID(_purchaseInvoiceId);
                ConfigureItemsGrid(dtDetails);
                dgvItems.DataSource = dtDetails;

                decimal total = 0m;
                if (dtDetails != null && dtDetails.Rows.Count > 0)
                {
                    foreach (DataRow row in dtDetails.Rows)
                    {
                        decimal qty = dtDetails.Columns.Contains("Quantity") && row["Quantity"] != DBNull.Value
                            ? Convert.ToDecimal(row["Quantity"])
                            : 0m;
                        decimal cost = dtDetails.Columns.Contains("UnitCost") && row["UnitCost"] != DBNull.Value
                            ? Convert.ToDecimal(row["UnitCost"])
                            : 0m;

                        if (dtDetails.Columns.Contains("LineTotal") && row["LineTotal"] != DBNull.Value)
                            total += Convert.ToDecimal(row["LineTotal"]);
                        else if (dtDetails.Columns.Contains("TotalPrice") && row["TotalPrice"] != DBNull.Value)
                            total += Convert.ToDecimal(row["TotalPrice"]);
                        else
                            total += qty * cost;
                    }
                }
                else
                {
                    total = invoice.TotalAmount;
                }

                lbTotalValue.Text = total.ToString("N2", CultureInfo.CurrentCulture);
                PositionFooterLabels();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load invoice details:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureItemsGrid(DataTable dtDetails)
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Clear();

            string productProp = (dtDetails != null && dtDetails.Columns.Contains("ProductName"))
                ? "ProductName"
                : "ProductID";

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Product",
                DataPropertyName = productProp,
                HeaderText = productProp == "ProductName" ? "Product" : "Product ID",
                FillWeight = 45
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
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

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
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

            if (dtDetails != null && (dtDetails.Columns.Contains("LineTotal") || dtDetails.Columns.Contains("TotalPrice")))
            {
                string totalProp = dtDetails.Columns.Contains("LineTotal") ? "LineTotal" : "TotalPrice";
                dgvItems.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Total",
                    DataPropertyName = totalProp,
                    HeaderText = "Total",
                    FillWeight = 20,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "N2"
                    }
                });
            }
        }

        private void PositionFooterLabels()
        {
            if (pnlFooter == null) return;

            lbTotalValue.Location = new System.Drawing.Point(
                Math.Max(16, pnlFooter.Width - lbTotalValue.PreferredWidth - 24), 16);
            lbTotalTitle.Location = new System.Drawing.Point(
                Math.Max(16, lbTotalValue.Left - lbTotalTitle.PreferredWidth - 12), 16);
            lbTotalTitle.BringToFront();
            lbTotalValue.BringToFront();
        }
    }
}