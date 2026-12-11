using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
namespace BLL
{
    public class clsCategories
    {
        public enum Mode
        {
            AddNew = 1,
            Update = 2
        };

        public int CategoryID { get; set; }

        public string CategoryName { get; set; }

          public Mode mode { get; set; }
       public clsCategories() 
        {
         this.CategoryID = 0;
         this.CategoryName = string.Empty;
            this.mode = Mode.AddNew;
        }

        public clsCategories(int categoryID , string categoryName)
        {
            CategoryID = categoryID;
            CategoryName = categoryName;
            this.mode = Mode.Update;
        }
    
      public static DataTable GetAllCategories()
        {
            return clsCategoriesData.GetAllCategories();
        }

        public static clsCategories GetCategoryByID(int categoryID)
        {
            string categoryName = string.Empty;

            if (clsCategoriesData.GetCategoryByCategoryID(categoryID , ref categoryName))
            {
                return new clsCategories(categoryID, categoryName);
            }

            return null;
        }

        public static clsCategories GetCategoryByName(string categoryName)
        {
            int categoryID = 0;

            if (clsCategoriesData.GetCategoryByName(categoryName, ref categoryID))
            { 
                return new clsCategories(categoryID, categoryName);            
            }

            return null;
        }

        private bool AddNewCategory()
        {
            int ID = clsCategoriesData.AddNewCategory(this.CategoryName);

            return ID > 0;
        }

        private bool UpdateCategory()
        {
            return clsCategoriesData.UpdateCategory(this.CategoryID , this.CategoryName);
        }

        public bool Save()
        {
            switch (mode)
            {
                case Mode.AddNew:
                    return AddNewCategory();
                case Mode.Update:
                    return UpdateCategory();
                default:
                    return false;
            }
        }

        public bool DeleteCategory()
        {
            return clsCategoriesData.DeleteCategory(this.CategoryID);
        }
    }


 }
