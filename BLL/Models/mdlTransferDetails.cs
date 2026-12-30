using System;

namespace BLL.Models
{
    public class mdlTransferDetails
    {
        public int TransferDetailsID { get; set; }
        public int TransferID { get; set; }
        public int ProductID { get; set; }
        public decimal Quantity { get; set; }

        public mdlTransferDetails()
        {
            TransferDetailsID = -1;
            TransferID = -1;
            ProductID = -1;
            Quantity = 0m;
        }

        public mdlTransferDetails(int productID, decimal quantity)
        {
            TransferDetailsID = -1;
            TransferID = -1;
            ProductID = productID;
            Quantity = quantity;
        }
    }
}