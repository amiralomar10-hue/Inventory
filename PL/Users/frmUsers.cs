using BLL;
using BLL.Models;
using FontAwesome.Sharp;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PL.Users
{
    public partial class frmUsers : Form
    {
        public frmUsers()
        {
            InitializeComponent();
            this.Load += frmUsers_Load;
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
        }
        private void RefreshData()
        {
            dgvUsers.DataSource = clsUsers.GetAllUsers();
            tlbCount.Text = $"Total Users: {dgvUsers.Rows.Count}";
        }
        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            var frmAddUser = new frmUserInfo();
            frmAddUser.ShowDialog();
            RefreshData();  
        }

        private void toolStripMenuItemShowUser_Click(object sender, EventArgs e)
        {
           int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value);
            var frmUserInfo = new frmShowUser(userID);
                frmUserInfo.ShowDialog();
            RefreshData();
        }

        private void toolStripMenuItemEditUser_Click(object sender, EventArgs e)
        {
            int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value);
            var frmUserInfo = new frmUserInfo(userID);
                frmUserInfo.ShowDialog();

                RefreshData();  
            
        }

        private void toolStripMenuItemDeleteUser_Click(object sender, EventArgs e)
        {
            int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value);
            try
            {
                bool isDeleted = clsUsers.DeleteUser(userID);
                if (isDeleted)
                {
                    MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to delete user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            RefreshData();
        }

        private void toolStripMenuItemChangePassword_Click(object sender, EventArgs e)
        {
           
                int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells[0].Value);
                 var frmChangePassword = new frmChangePassword(userID);
                 frmChangePassword.ShowDialog();
            RefreshData();
        }
    }   
}
