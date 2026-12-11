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
    public partial class frmShowProduct : Form
    {
        int _productId;
        public frmShowProduct(int Id)
        {
            InitializeComponent();
            _productId = Id;
        }

        private void bClose_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void frmShowProduct_Load_1(object sender, EventArgs e)
        {
            uscProductInfo1.FillProductInfo(_productId);
        }
    }
}
