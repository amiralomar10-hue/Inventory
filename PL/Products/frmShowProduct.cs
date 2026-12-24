using BLL.Models;
using System;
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

        private void bClose_Click_1(object sender, EventArgs e) => Close();
        
        private void frmShowProduct_Load_1(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogView);
                uscProductInfo1.FillProductInfo(_productId);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }
    }
}