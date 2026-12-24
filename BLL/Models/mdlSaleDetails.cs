namespace BLL.Models
{
    public class mdlSaleDetails
    {
        public int SaleDetailID { get; set; }
        public int SaleInvoiceID { get; set; }
        public clsSaleInvoices SaleInvoices
        {
            get
            {
                return clsSaleInvoices.GetSaleInvoiceByID(SaleInvoiceID);
            }

        }
        public int ProductID { get; set; }
        public clsProducts Products => clsProducts.GetProductByID(ProductID);
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;

        public mdlSaleDetails()
        {
            SaleDetailID = 0;
            SaleInvoiceID = 0;
            ProductID = 0;
            Quantity = 0;
            UnitPrice = 0;
        }
    }
}