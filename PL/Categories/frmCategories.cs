using BLL;
using BLL.Models;
using System;
using System.Windows.Forms;

namespace PL.Categories
{
    public partial class frmCategories : Form
    {
        public frmCategories()
        {
            InitializeComponent();
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmCategories_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogView);
                dgvCategories.DataSource = clsCategories.GetAllCategories();
                tlbCount.Text = dgvCategories.Rows.Count.ToString();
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