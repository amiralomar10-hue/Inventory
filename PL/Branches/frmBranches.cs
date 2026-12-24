using BLL;
using BLL.Models;
using System;
using System.Windows.Forms;

namespace PL.Branches
{
    public partial class frmBranches : Form
    {
        public frmBranches()
        {
            InitializeComponent();
            this.Load += FrmBranches_Load;
        }

        private void FrmBranches_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
                dgvBranches.DataSource = clsBranches.GetAllBranches();
                tlbCount.Text = dgvBranches.Rows.Count.ToString();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}