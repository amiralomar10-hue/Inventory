using System;

namespace BLL.Models
{
    public class mdlSaleReturnDetails
    {
        public int ReturnDetailID { get; set; }
        public int ReturnID { get; set; }
        public clsSaleReturn saleReturn => ReturnID > 0 ? clsSaleReturn.Find(ReturnID) : null;
        public int ProductID { get; set; }

        public clsProducts ProductInfo => ProductID > 0 ? clsProducts.GetProductByID(ProductID) : null;
 
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal LineTotal => Math.Round(Quantity * UnitPrice, 2);

        public mdlSaleReturnDetails() { }

        public mdlSaleReturnDetails(int productId, decimal quantity, decimal unitPrice = 0m)
        {
            ProductID = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        
        }
    }
}