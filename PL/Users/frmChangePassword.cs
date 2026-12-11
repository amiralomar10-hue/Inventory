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
            uscUserInfo_cs1.FillUserInfo(_UserID);
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bSave_Click(object sender, EventArgs e)
        {

            if (User.ChangePassword(clsSecurity.ComputeHash(tPassword.Text)))
            {
                MessageBox.Show("Password Changed Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Password Change Failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
