using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FontAwesome.Sharp;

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
            RefreshData();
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
            var selectedRow = dgvUsers.CurrentRow;
            if (selectedRow != null) {
                int userID = Convert.ToInt32(selectedRow.Cells[0].Value);
                var result = MessageBox.Show($"Are you sure you want to delete user with ID {userID}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    bool isDeleted = clsUsers.DeleteUser(userID);
                    if (isDeleted)
                    {
                        MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgvUsers.DataSource = clsUsers.GetAllUsers();
                        tlbCount.Text = $"Total Users: {dgvUsers.Rows.Count}";
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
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
