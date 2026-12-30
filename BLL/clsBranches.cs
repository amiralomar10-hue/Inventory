using BLL.Models;
using DAL;
using System;
using System.Data;

namespace BLL
{
    public class clsBranches
    {
        public enum mode
        {
            AddNew = 1,
            Update = 2
        };

        public int BranchID { get; set; }
        public string BranchName { get; set; }
        public string City { get; set; }
        public bool IsActive { get; set; } = true;
        private mode CurrentMode { get; set; } = mode.AddNew;

        public clsBranches()
        {
            this.BranchID = 0;
            this.BranchName = string.Empty;
            this.City = string.Empty;
            this.IsActive = true;
            this.CurrentMode = mode.AddNew;
        }

        private clsBranches(int branchID, string branchName, string city, bool isActive)
        {
            this.BranchID = branchID;
            this.BranchName = branchName;
            this.City = city;
            this.IsActive = isActive;
            this.CurrentMode = mode.Update;
        }
        public static DataTable GetBranchesLookup()
        {
            return clsBranchesData.GetAllBranches();
        }

        public static DataTable GetAllBranches()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
            return clsBranchesData.GetAllBranches();
           
        }

        public static clsBranches GetBranchByID(int branchID)
        {
            // مفتوحة لعرض اسم الفرع في شاشات المخزون والفواتير وملف المستخدم
            string branchName = string.Empty;
            string city = string.Empty;
            bool isActive = false;
            bool isFound = clsBranchesData.GetBranchByBranchID(branchID, ref branchName, ref city, ref isActive);
            if (isFound)
            {
                return new clsBranches(branchID, branchName, city, isActive);
            }
            return null;
        }

        private bool AddNewBranch()
        {
            this.BranchID = clsBranchesData.AddNewBranch(this.BranchName, this.City);
            return (this.BranchID > 0);
        }

        private bool UpdateBranch()
        {
            return clsBranchesData.UpdateBranch(this.BranchID, this.BranchName, this.City, this.IsActive);
        }

        public bool SaveBranch()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);

            switch (CurrentMode)
            {
                case mode.AddNew:
                    return AddNewBranch();
                case mode.Update:
                    return UpdateBranch();
                default:
                    return false;
            }
        }

        public bool DeleteBranch()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
            return clsBranchesData.DeleteBranch(this.BranchID);
        }

        public static bool IsExistBranch(int branchID)
        {
            return clsBranchesData.IsExistBranch(branchID);
        }
    }
}