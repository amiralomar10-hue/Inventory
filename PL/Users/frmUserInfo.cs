using BLL;
using BLL.Models;
using MyValidationLibrary;
using System;
using System.Windows.Forms;

namespace PL
{
    public partial class frmUserInfo : Form
    {
        clsUsers _User;
        int ID = 0;

        public frmUserInfo()
        {
            InitializeComponent();
            this.Load += frmUserInfo_Load;
            _User = new clsUsers();
        }

        public frmUserInfo(int userID)
        {
            InitializeComponent();
            this.Load += frmUserInfo_Load;
            _User = clsUsers.GetUserByID(userID);
            ID = userID;
            tlbID.Text = ID.ToString();
            tFirstName.Text = _User.FirstName;
            tLastName.Text = _User.LastName;
            tEmail.Text = _User.Email;
            // لا تعبئ الهاش المخزن داخل حقل كلمة المرور حتى لا يُعاد تشفيره عند التعديل
            tPassword.Text = string.Empty;
            tRoleID.Text = _User.RoleID.ToString();
            tBranchID.Text = _User.BranchID.ToString();
            dateTimePicker1.Value = _User.CreatedAt;

            if (_User.IsActive)
                rbActive.Checked = true;
            else
                rbnonActive.Checked = true;

            if (_User.MustChangePassword)
                rbTrue.Checked = true;
            else
                rbFalse.Checked = true;
        }

        private void frmUserInfo_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
                dateTimePicker1.MaxDate = DateTime.Today.AddYears(-18);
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

        private void FillUserInfo(ref clsUsers user)
        {
            user.FirstName = !string.IsNullOrWhiteSpace(tFirstName.Text) ? tFirstName.Text.Trim() : null;
            user.LastName = !string.IsNullOrWhiteSpace(tLastName.Text) ? tLastName.Text.Trim() : null;
            user.Email = !string.IsNullOrWhiteSpace(tEmail.Text) ? tEmail.Text.Trim() : null;

            // في الإضافة الجديدة نُشفّر كلمة المرور؛ في التعديل لا نغيّرها إلا إذا أُدخلت قيمة جديدة
            if (user.mode == clsUsers.Mode.AddNew)
            {
                user.Password = !string.IsNullOrEmpty(tPassword.Text)
                    ? clsSecurity.ComputeHash(tPassword.Text)
                    : null;
            }
            else if (!string.IsNullOrEmpty(tPassword.Text))
            {
                user.Password = clsSecurity.ComputeHash(tPassword.Text);
            }

            user.RoleID = int.TryParse(tRoleID.Text, out int roleId) ? roleId : -1;
            if (int.TryParse(tBranchID.Text, out int branchId))
            {
                user.BranchID = branchId;
            }

            user.IsActive = rbActive.Checked;
            user.CreatedAt = dateTimePicker1.Value;
            user.MustChangePassword = rbTrue.Checked;
        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email.Trim());
                return addr.Address == email.Trim() && addr.Host.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        private bool ValidateEmailField()
        {
            string email = tEmail.Text.Trim();
            if (!IsValidEmail(email))
            {
                errorProvider.SetError(tEmail, "Please enter a valid email address.");
                return false;
            }

            errorProvider.SetError(tEmail, string.Empty);
            return true;
        }
        private void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);

                FillUserInfo(ref _User);
                if (!ValidateEmailField())
                {
                    MessageBox.Show("Invalid email format. Please enter a valid email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tEmail.Focus();
                    return;
                }
                if (!clsValidating.ValidateFormWithAttributes(this, _User, errorProvider))
                {
                    MessageBox.Show("Some fields are not valid! Please check the red icon error messages.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_User.SaveUser())
                {
                    if (_User.mode == clsUsers.Mode.AddNew)
                    {
                        ID = _User.UserID;
                        tlbID.Text = ID.ToString();
                        _User.mode = clsUsers.Mode.Update;
                    }
                    tPassword.Clear();
                    MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Data Save Failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void rbActive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbActive.Checked)
                _User.IsActive = true;
        }

        private void rbnonActive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnonActive.Checked)
                _User.IsActive = false;
        }

        private void rbTrue_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTrue.Checked)
                _User.MustChangePassword = true;
        }

        private void rbFalse_CheckedChanged(object sender, EventArgs e)
        {
            if (rbFalse.Checked)
                _User.MustChangePassword = false;
        }
    }
}