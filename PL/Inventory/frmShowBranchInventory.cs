using BLL;
using BLL.Models;
using PL.Products;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PL.Inventory
{
    public partial class frmShowBranchInventory : Form
    {
        int _ID;

        public frmShowBranchInventory(int id)
        {
            InitializeComponent();
            _ID = id;
        }

        private void bClose_Click(object sender, EventArgs e) => Close();

        private void frmShowBranchInventory_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);
                if (clsGlobalSession.RoleID == (int)RoleIds.SalesStaff)
                    throw new UnauthorizedAccessException("Access Denied.");

                // التحقق أن السجل يتبع فرع المستخدم (أو أنه المدير العام)
                var record = clsBranchInventory.GetBranchInventoryByID(_ID);
                if (record == null)
                {
                    Close();
                    return;
                }

                uscBranchInventoryInfo1.FillBranchInventoryInfo(_ID);
                linkLabelEditBranchInv.Visible = clsGlobalSession.HasPermission(PermissionCodes.InventoryManage);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }

        private void lilbShowProduct_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var record = clsBranchInventory.GetBranchInventoryByID(_ID);
            if (record == null) return;
            var frm = new frmShowProduct(record.ProductID);
            frm.ShowDialog();
        }

        private void linkLabelEditBranchInv_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage);
                var frm = new frmBranchInventoryInfo(_ID);
                frm.ShowDialog();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void linkLabelEditBranchInv_MouseHover(object sender, EventArgs e)
            => this.linkLabelEditBranchInv.LinkColor = Color.Red;

        private void linkLabelEditBranchInv_MouseLeave(object sender, EventArgs e)
            => this.linkLabelEditBranchInv.LinkColor = Color.Black;
    }
}