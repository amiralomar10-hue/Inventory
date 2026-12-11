using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BLL
{
    public class clsSuppliers
    {
        public enum Mode
        {
            AddNew = 1,
            Update = 2
        };

        public int SupplierID { get; set; }
        public string SupplierName { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public Mode mode { get; set; }
        public clsSuppliers()
        {
            this.SupplierID = 0;
            this.SupplierName = string.Empty;
            this.Phone = string.Empty;
            this.IsActive = false;
            this.mode = Mode.AddNew;
        }

        public clsSuppliers(int SupplierID, string SupplierName, string Phone, bool IsActive)
        {
            this.SupplierID = SupplierID;
            this.SupplierName = SupplierName;
            this.Phone = Phone;
            this.IsActive = IsActive;
            this.mode = Mode.Update;
        }

        public static DataTable GetAllSuppliers()
        {
            return clsSuppliersData.GetAllSuppliers();
        }

        public static clsSuppliers GetSupplierByID(int SupplierID)
        {
            string SupplierName = string.Empty;
            string Phone = string.Empty;
            bool IsActive = false;

            if (clsSuppliersData.GetSupplierBySupplierID(SupplierID, ref SupplierName, ref Phone, ref IsActive))
            {
                return new clsSuppliers(SupplierID, SupplierName, Phone, IsActive);
            }

            return null;
        }



        private bool AddNewSupplier()
        {
            int ID = clsSuppliersData.AddNewSupplier(this.SupplierName, this.Phone);

            return ID > 0;
        }

        private bool UpdateSupplier()
        {
            return clsSuppliersData.UpdateSupplier(this.SupplierID, this.SupplierName, this.Phone, this.IsActive);
        }

        public bool Save()
        {
            switch (mode)
            {
                case Mode.AddNew:
                    return AddNewSupplier();
                case Mode.Update:
                    return UpdateSupplier();
                default:
                    return false;
            }
        }

        public bool DeleteSupplier()
        {
            return clsSuppliersData.DeleteSupplier(this.SupplierID);
        }
    }
}
