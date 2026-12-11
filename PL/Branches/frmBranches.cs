using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            dgvBranches.DataSource = BLL.clsBranches.GetAllBranches();
            tlbCount.Text = dgvBranches.Rows.Count.ToString();
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
