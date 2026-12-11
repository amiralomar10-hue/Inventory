using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PL.Categories
{
    public partial class frmCategories : Form
    {
        public frmCategories()
        {
            InitializeComponent();
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmCategories_Load(object sender, EventArgs e)
        {
            dgvCategories.DataSource = BLL.clsCategories.GetAllCategories();
            tlbCount.Text = dgvCategories.Rows.Count.ToString();
        }
    }
}
