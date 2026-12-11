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

namespace PL.Suppliers
{
    public partial class frmSuppliers : Form
    {
        public frmSuppliers()
        {
            InitializeComponent();
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            dgvSuppliers.DataSource = clsSuppliers.GetAllSuppliers();
            tlbCount.Text = dgvSuppliers.Rows.Count.ToString();
        }
    }
}
