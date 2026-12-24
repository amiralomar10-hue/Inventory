using BLL;
using BLL.Models;
using System;
using System.Windows.Forms;

namespace PL.Suppliers
{
    public partial class frmSuppliers : Form
    {
        public frmSuppliers()
        {
            InitializeComponent();
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogView);
                dgvSuppliers.DataSource = clsSuppliers.GetAllSuppliers();
                tlbCount.Text = dgvSuppliers.Rows.Count.ToString();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }
    }
}