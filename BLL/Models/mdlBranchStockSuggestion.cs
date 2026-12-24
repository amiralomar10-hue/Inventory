using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Models
{
    public class mdlBranchStockSuggestion
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal ReorderLimit { get; set; }
        public bool IsLowStock { get; set; }
        public decimal SuggestedQty { get; set; }
    }
}
