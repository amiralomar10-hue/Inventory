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
    public partial class uscUserInfo_cs : UserControl
    {
        public uscUserInfo_cs()
        {
            InitializeComponent();
            
         this.Load += uscUserInfo_cs_Load;
        }

        public void FillUserInfo(int userID)
        {
            BLL.clsUsers user = BLL.clsUsers.GetUserByID(userID);
            if (user != null)
            {
                tlbID .Text = user.UserID.ToString();  
                tName.Text = user.FullName;
                tEmail.Text = user.Email;
                tRole.Text = user.Role.RoleName;
                tBranch.Text = (user.BranchID > 0) ? user.Branch.BranchName : "";
                tActive.Text = (user.IsActive) ? "Yes" : "No";
                tDate.Text = user.CreatedAt.ToString("yyyy-MM-dd");
            }
        }
        
        private void uscUserInfo_cs_Load(object sender, EventArgs e)
        {
        }
    }
}
