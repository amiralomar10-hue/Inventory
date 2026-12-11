using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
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
            return clsRolesData.GetAllRoles(); 
        }
     

        public static clsRoles GetRoleByID(int roleID)
        {
            string roleName = string.Empty;
            bool isFound = clsRolesData.GetRolesByRoleID(roleID, ref roleName);
            if (isFound)
            {
                return new clsRoles(roleID, roleName);
            }
            else
            {
                return null; 
            }
        }

        
    }
}




