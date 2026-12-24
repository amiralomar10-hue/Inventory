using BLL.Models;
using DAL;
using System;
using System.Data;

namespace BLL
{
    public class clsRoles
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }

        public clsRoles()
        {
            this.RoleID = 0;
            this.RoleName = string.Empty;
        }

        private clsRoles(int roleID, string roleName)
        {
            this.RoleID = roleID;
            this.RoleName = roleName;
        }

        public static DataTable GetAllRoles()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
            return clsRolesData.GetAllRoles();
        }

        public static clsRoles GetRoleByID(int roleID)
        {
            // مفتوحة لعرض اسم الدور الوظيفي في بيانات المستخدم والجلسة
            string roleName = string.Empty;
            bool isFound = clsRolesData.GetRolesByRoleID(roleID, ref roleName);
            if (isFound)
            {
                return new clsRoles(roleID, roleName);
            }
            return null;
        }
    }
}