using BLL.Models;
using DAL;
using System;
using System.Data;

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

        public clsCategories(int categoryID, string categoryName)
        {
            CategoryID = categoryID;
            CategoryName = categoryName;
            this.mode = Mode.Update;
        }

        public static DataTable GetAllCategories()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogView);
            return clsCategoriesData.GetAllCategories();
        }

        public static clsCategories GetCategoryByID(int categoryID)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogView);

            string categoryName = string.Empty;
            if (clsCategoriesData.GetCategoryByCategoryID(categoryID, ref categoryName))
            {
                return new clsCategories(categoryID, categoryName);
            }

            return null;
        }

        public static clsCategories GetCategoryByName(string categoryName)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogView);

            int categoryID = 0;
            if (clsCategoriesData.GetCategoryByName(categoryName, ref categoryID))
            {
                return new clsCategories(categoryID, categoryName);
            }

            return null;
        }

        private bool AddNewCategory()
        {
            this.CategoryID = clsCategoriesData.AddNewCategory(this.CategoryName);
            return this.CategoryID > 0;
        }

        private bool UpdateCategory()
        {
            return clsCategoriesData.UpdateCategory(this.CategoryID, this.CategoryName);
        }

        public bool Save()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogManage);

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
            clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogManage);
            return clsCategoriesData.DeleteCategory(this.CategoryID);
        }
    }
}