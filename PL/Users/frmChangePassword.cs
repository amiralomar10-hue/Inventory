using BLL;
using BLL.Models;
using System;
using System.Windows.Forms;

namespace PL
{
    public partial class frmChangePassword : Form
    {
        int _UserID;
        clsUsers User;

        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            User = clsUsers.GetUserByID(_UserID);
            this.Load += frmChangePassword_Load;
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
                uscUserInfo_cs1.FillUserInfo(_UserID);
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

        private void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);

                if (string.IsNullOrWhiteSpace(tPassword.Text))
                {
                    MessageBox.Show("Please enter a new password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (User == null || User.UserID <= 0)
                {
                    MessageBox.Show("User record was not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (User.ChangePassword(clsSecurity.ComputeHash(tPassword.Text)))
                {
                    tPassword.Clear();
                    MessageBox.Show("Password Changed Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Password Change Failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}