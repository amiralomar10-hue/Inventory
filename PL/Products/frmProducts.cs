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

namespace PL.Products
{
    public partial class frmProducts : Form
    {
        public frmProducts()
        {
            InitializeComponent();
        }

        private void bClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void RefreshData()
        {

            dgvProducts.DataSource = BLL.clsProducts.GetAllProducts();
            tlbCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void frmProducts_Load_1(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void bAdd_Click_1(object sender, EventArgs e)
        {
            var frm = new frmProductInfo();

            frm.ShowDialog();

            RefreshData();
        }

        private void tsmShowProduct_Click_1(object sender, EventArgs e)
        {
            var frm = new frmShowProduct(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void tsmEditProduct_Click_1(object sender, EventArgs e)
        {
            var frm = new frmProductInfo(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value));
            frm.ShowDialog();

            RefreshData();
        }

        private void tsmDeleteProduct_Click_1(object sender, EventArgs e)
        {
            int productID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value);
                       clsProducts.DeletePrdduct(productID);
            RefreshData();
        }
    }
}
