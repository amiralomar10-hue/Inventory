using BLL.Models;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValidationAttributes;
namespace BLL
{
    public class clsUsers
    {
        public enum Mode
        {
            AddNew = 1,
            Update = 2
        };



        public int UserID { get; set; }
        [Required("First Name is required!")]
        public string FirstName { get; set; }
        [Required("last Name is required!")]
        public string LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}".Trim();
        [Required("Email is required!")]
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$", "Invalid Email Address Format.")]

        public string Email { get; set; }
        [Required("Password is requied!")]

        public string Password { get; set; }
        [Required("Role ID is required")]
        public int RoleID { get; set; }

        public clsRoles Role
        {
            get
            {
                return clsRoles.GetRoleByID(RoleID);

            }
        }

        public int BranchID { get; set; }

        public clsBranches Branch
        {
            get
            {
                return clsBranches.GetBranchByID(BranchID);
            }
        }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool MustChangePassword { get; set; } = false;
        public Mode mode { get; set; } = Mode.AddNew;

        public clsUsers()
        {
            this.UserID = -1;
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
            this.Email = string.Empty;
            this.Password = string.Empty;
            this.RoleID = -1;
            this.BranchID = -1;
            this.IsActive = true;
            this.CreatedAt = DateTime.Now;
            this.MustChangePassword = false;
            this.mode = Mode.AddNew;
        }

        private clsUsers(int UserID, string FirstName, string LastName, string Email, string Password, int RoleID, int BranchID, bool IsActive, DateTime CreatedAt, bool MustChangePassword)
        {
            this.UserID = UserID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Password = Password;
            this.RoleID = RoleID;
            this.BranchID = BranchID;
            this.IsActive = IsActive;
            this.CreatedAt = CreatedAt;
            this.MustChangePassword = MustChangePassword;
            this.mode = Mode.Update;
        }

        public static DataTable GetAllUsers()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
            return clsUsersData.GetAllUsers();
        }

        public static clsUsers GetUserByID(int UserID)
        {
            string FirstName = string.Empty;
            string LastName = string.Empty;
            string Email = string.Empty;
            string Password = string.Empty;
            int RoleID = -1;
            int BranchID = -1;
            bool IsActive = false;
            DateTime CreatedAt = DateTime.MinValue;
            bool MustChangePassword = false;

            if (clsUsersData.GetUserByUserID(UserID, ref FirstName, ref LastName, ref Email, ref Password, ref RoleID, ref BranchID, ref IsActive, ref CreatedAt, ref MustChangePassword))
            {
                return new clsUsers(UserID, FirstName, LastName, Email, Password, RoleID, BranchID, IsActive, CreatedAt, MustChangePassword);
            }

            return new clsUsers();
        }
        public static clsUsers GetUserByName(string FirstName, string LastName)
        {
            int UserID = -1;
            string Email = string.Empty;
            string Password = string.Empty;
            int RoleID = -1;
            int BranchID = -1;
            bool IsActive = false;
            DateTime CreatedAt = DateTime.MinValue;
            bool MustChangePassword = false;
            if (clsUsersData.GetUserByName(FirstName, LastName, ref UserID, ref Email, ref Password, ref RoleID, ref BranchID, ref IsActive, ref CreatedAt, ref MustChangePassword))
            {
                return new clsUsers(UserID, FirstName, LastName, Email, Password, RoleID, BranchID, IsActive, CreatedAt, MustChangePassword);
            }
            return new clsUsers();

        }

        public static clsUsers GetUserByEmailAndPassword(string Email, string Password)
        {
            int UserID = -1;
            string FirstName = "";
            string LastName = "";
            int RoleID = -1;
            int BranchID = -1;
            bool IsActive = false;
            DateTime CreatedAt = DateTime.MinValue;
            bool MustChangePassword = false;
            if (clsUsersData.GetUserByEmailAndPassword(Email, Password, ref UserID, ref FirstName, ref LastName, ref RoleID, ref BranchID, ref IsActive, ref CreatedAt, ref MustChangePassword))
            {
                return new clsUsers(UserID, FirstName, LastName, Email, Password, RoleID, BranchID, IsActive, CreatedAt, MustChangePassword);
            }
            return null;
        }

        private bool AddNewUser()
        {
            this.UserID = clsUsersData.AddNewUser(
                this.FirstName,
                this.LastName,
                this.Email,
                this.Password,
                this.RoleID,
                this.BranchID,
                this.CreatedAt,
                this.MustChangePassword,
                clsGlobalSession.UserID);
            return (UserID != -1);
        }

        private bool UpdateUser()
        {
            return clsUsersData.UpdateUser(
                this.UserID,
                this.FirstName,
                this.LastName,
                this.Email,
                this.RoleID,
                this.BranchID,
                this.IsActive,
                this.CreatedAt,
                this.MustChangePassword,
                clsGlobalSession.UserID);
        }

        public bool SaveUser()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);

            if (mode == Mode.Update && this.UserID == clsGlobalSession.UserID && !this.IsActive)
            {
                throw new InvalidOperationException("You cannot deactivate your own active account.");
            }

            switch (mode)
            {
                case Mode.AddNew:
                    return AddNewUser();
                case Mode.Update:
                    return UpdateUser();
                default:
                    return false;
            }
        }

        public static bool DeleteUser(int UserID)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);

            if (UserID == clsGlobalSession.UserID)
            {
                throw new InvalidOperationException("You cannot delete the currently logged-in user.");
            }

            return clsUsersData.DeleteUser(UserID, clsGlobalSession.UserID);
        }

        public bool ChangePassword(string Password)
        {
            if (this.UserID != clsGlobalSession.UserID)
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.AdminManage);
            }

            return clsUsersData.ChangePassword(this.UserID, Password);
        }

        public static clsUsers ConvertLinetoUserObject(string line, string separator = "#//#")
        {
            clsUsers user = new clsUsers();

            if (string.IsNullOrEmpty(line)) return null;

            string[] result = line.Split(new string[] { separator }, StringSplitOptions.None);

            if (result.Length < 2) return null;


            user.Email = result[0];
            user.Password = result[1]; // كلمة السر الصريحة المفرغة من الـ Registry



            return user;
        }

        public static string _ConverUserObjectToLine(clsUsers user, string separator = "#//#")
        {
            if (user == null) return "";
            return $"{user.Email}{separator}{user.Password}";
        }
    }
}