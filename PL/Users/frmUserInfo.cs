using BLL;
using Microsoft.VisualBasic.ApplicationServices;
using MyValidationLibrary;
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
            tPassword.Text = _User.Password;
            tRoleID.Text = _User.RoleID.ToString();
            tBranchID.Text = _User.BranchID.ToString();
            dateTimePicker1.Value = _User.CreatedAt;
            if (_User.IsActive)
            {
                rbActive.Checked = true;
            }
            else
            {
                rbnonActive.Checked = true;
            }
            if (_User.MustChangePassword)
            {
                rbTrue.Checked = true;
            }
            else
            {
                rbFalse.Checked = true;
            }
        }   




        private void frmUserInfo_Load(object sender, EventArgs e)
        {
            dateTimePicker1.MaxDate = DateTime.Today.AddYears(-18);
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void FillUserInfo( ref clsUsers _User)
        {
            
            _User.FirstName = (!string.IsNullOrEmpty(tFirstName.Text)) ? tFirstName.Text : null;
            
            _User.LastName =  (!string.IsNullOrEmpty(tLastName.Text)) ? tLastName.Text : null;
            _User.Email =  (!string.IsNullOrEmpty(tEmail.Text)) ? tEmail.Text : null;
            _User.Password = (!string.IsNullOrEmpty(tPassword.Text)) ? clsSecurity.ComputeHash(tPassword.Text) : null;
            _User.RoleID = (!string.IsNullOrEmpty(tRoleID.Text)) ? Convert.ToInt32(tRoleID.Text) : -1;
            if (!string.IsNullOrEmpty(tBranchID.Text))
            {
                _User.BranchID = Convert.ToInt32(tBranchID.Text);
            }
            _User.IsActive = (rbActive.Checked) ? true : false;
            _User.CreatedAt = dateTimePicker1.Value;
            _User.MustChangePassword = (rbTrue.Checked )?  true : false;

           

        }
        private void bSave_Click(object sender, EventArgs e)
        {
            FillUserInfo(ref _User);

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
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Data Save Failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void rbActive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbActive.Checked)
            {
                _User.IsActive = true;
            }
        }

        private void rbnonActive_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnonActive.Checked)
            {
                _User.IsActive = false;
            }
        }

        private void rbTrue_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbTrue.Checked)
            {
                _User.MustChangePassword = true;
            }

        }

        private void rbFalse_CheckedChanged(object sender, EventArgs e)
        {
            if(rbFalse.Checked)
            {
                _User.MustChangePassword = false;
            }
        }

        
    }
}
