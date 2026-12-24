using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValidationAttributes;

namespace BLL.Models
{
    public class mdlPurchaseDetails
    {
        public int PurchaseDetailsID { get; set; }

        public int PurchaseInvoiceID { get; set; }

        public clsPurachaseInvoies PurchaseInvoice
        {
            get
            {
                return clsPurachaseInvoies.GetPurchaseInvoiceByID(PurchaseInvoiceID);
            }
        }
        [Required("Product ID is required!")]
        public int ProductID { get; set; }

        public clsProducts Products
        {
            get
            {
                return clsProducts.GetProductByID(ProductID);
            }
        }
        
        public decimal Quantity { get; set; }

        public decimal UnitCost { get; set; }

        public mdlPurchaseDetails()
        {
            this.PurchaseDetailsID = 0;
            this.PurchaseInvoiceID = 0;
            this.ProductID = 0;
            this.Quantity = 0m;
            this.UnitCost = 0m;
        }
        private mdlPurchaseDetails(int purchaseDetailsID, int purchaseInvoiceID, int productID, decimal quantity, decimal unitCost)
        {
            this.PurchaseDetailsID = purchaseDetailsID;
            this.PurchaseInvoiceID = purchaseInvoiceID;
            this.ProductID = productID;
            this.Quantity = quantity;
            this.UnitCost = unitCost;
        }
    }
}
