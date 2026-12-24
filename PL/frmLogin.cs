using BLL;
using BLL.Models;
using Microsoft.Win32;
using System;
using System.Windows.Forms;
using BLL.Models;

namespace PL
{
    public partial class frmLogin : Form
    {
        clsUsers User;

        // مسار ثابت ومتطابق للقراءة والكتابة والحذف
        private const string SubKeyPath = @"Software\Inventory";
        private const string ValueName = "Loggin Info";

        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnLogin;
            this.KeyPreview = true;
            FillTextBoxes();
        }

        private void frmLogin_VisibleChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string plainPassword = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(plainPassword))
            {
                MessageBox.Show("Please enter email and password.", "Missing Data",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. تحويل كلمة السر المدخلة إلى Hash لمطابقتها مع قاعدة البيانات
            string hashedPassword = clsSecurity.ComputeHash(plainPassword);

            // 2. البحث في قاعدة البيانات عن تطابق البريد وكلمة المرور
            User = clsUsers.GetUserByEmailAndPassword(email, hashedPassword);

            // 3. منع الدخول وإظهار رسالة خطأ إذا كانت البيانات غير صحيحة
            if (User == null)
            {
                MessageBox.Show("Invalid Email or Password! Access denied.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // 4. التحقق من أن الحساب نشط
            if (!User.IsActive)
            {
                MessageBox.Show("Your account is not active, please contact your admin.", "Inactive Account",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. التحقق من إجبار تغيير كلمة المرور (MustChangePassword == 1)
            if (User.MustChangePassword)
            {
                MessageBox.Show("You must change your password before continuing.", "Password Change Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                using (frmChangePassword frmChange = new frmChangePassword(User.UserID))
                {
                    if (frmChange.ShowDialog() != DialogResult.OK)
                    {
                        // إذا ألغى المستخدم تغيير كلمة المرور، نمنعه من الدخول
                        MessageBox.Show("Password change is required to access the system.", "Access Denied",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtPassword.Clear();
                        txtPassword.Focus();
                        return;
                    }
                }

                // إعادة تحميل بيانات المستخدم المحدّثة من قاعدة البيانات بعد تغيير كلمة المرور
                User = clsUsers.GetUserByID(User.UserID);
                if (User == null || User.MustChangePassword)
                {
                    return;
                }

                // مسح حقل كلمة المرور القديمة حتى لا تُحفظ في Registry عن طريق الخطأ
                txtPassword.Clear();
            }

            // 6. حفظ أو مسح بيانات الدخول حسب حالة chkRemember
            // (إذا تم تغيير كلمة المرور للتو، لا نحفظ كلمة المرور القديمة)
            if (chkRemember.Checked && !string.IsNullOrEmpty(txtPassword.Text))
            {
                SaveLogin(txtPassword.Text.Trim());
            }
            else if (!chkRemember.Checked)
            {
                ClearSavedLogin();
                txtEmail.Clear();
                txtPassword.Clear();
            }

            // 7. تهيئة الجلسة والصلاحيات ثم الدخول إلى الواجهة الرئيسية
            clsGlobalSession.SetSession(User);

            // إبقاء هذا السطر مؤقتاً حتى لا ينكسر أي كود قديم يعتمد على GolbalUser
            clsGolbal.GolbalUser.CurrentUser = User;

            string branchName = (User.BranchID > 0 && User.Branch != null) ? User.Branch.BranchName : "All Branches";
            string roleName = (User.Role != null) ? User.Role.RoleName : "User";

            this.Hide();
        
            using (var form = new frmMain(User.UserID, User.FullName, roleName, branchName))
            {
                form.ShowDialog();
            }

            // تنظيف الجلسة فور إغلاق frmMain (تسجيل خروج)
            clsGlobalSession.Clear();
            clsGolbal.GolbalUser.CurrentUser = null;

            if (!this.IsDisposed)
            {
                this.Show();
            }
        }

        private void FillTextBoxes()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(SubKeyPath))
                {
                    if (key == null) return;

                    string encryptedValue = key?.GetValue(ValueName) as string;

                    if (!string.IsNullOrEmpty(encryptedValue))
                    {
                        string decryptedValue = clsSecurity.DecryptText(encryptedValue);
                        clsUsers savedUser = clsUsers.ConvertLinetoUserObject(decryptedValue);

                        if (savedUser != null)
                        {
                            txtEmail.Text = savedUser.Email;
                            txtPassword.Text = savedUser.Password;
                            chkRemember.Checked = true;
                            return;
                        }
                        txtEmail.Clear();
                        txtPassword.Clear();
                        chkRemember.Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                txtEmail.Clear();
                txtPassword.Clear();
                chkRemember.Checked = false;
                MessageBox.Show(ex.ToString());
            }
        }

        private bool SaveLogin(string plainPassword)
        {
            try
            {
                User.Password = plainPassword;

                string lineData = clsUsers._ConverUserObjectToLine(User);
                string encryptedData = clsSecurity.EncryptText(lineData);

                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(SubKeyPath))
                {
                    key?.SetValue(ValueName, encryptedData, RegistryValueKind.String);
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save login info: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void ClearSavedLogin()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(SubKeyPath, writable: true))
                {
                    if (key != null && key.GetValue(ValueName) != null)
                    {
                        key.DeleteValue(ValueName);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ClearSavedLogin Error: " + ex.Message);
            }
        }

        private void lblTogglePassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }
    }
}