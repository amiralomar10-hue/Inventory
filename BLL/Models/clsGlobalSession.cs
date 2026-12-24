using System;
using System.Collections.Generic;

namespace BLL.Models
{
   
    public static class clsGlobalSession
    {
        public static clsUsers CurrentUser { get; private set; }

        private static HashSet<string> _permissions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static bool IsLoggedIn => CurrentUser != null && CurrentUser.UserID > 0;
        public static int UserID => CurrentUser?.UserID ?? 0;
        public static int RoleID => CurrentUser?.RoleID ?? 0;
        public static int? BranchID => CurrentUser?.BranchID;
        public static bool IsGeneralManager => RoleID == (int)RoleIds.GeneralManager;

        public static void SetSession(clsUsers user)
        {
            CurrentUser = user;
            _permissions = user != null
                ? new HashSet<string>(clsRolePermissions.GetByRoleId(user.RoleID), StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        public static void Clear()
        {
            CurrentUser = null;
            _permissions.Clear();
        }

        public static bool HasPermission(string permissionCode) =>
            IsLoggedIn && _permissions.Contains(permissionCode);

        public static int? GetEffectiveBranchID(int? selectedBranchId) =>
            IsGeneralManager ? selectedBranchId : BranchID;
    }

    public static class clsPermissionGuard
    {
        public static void EnsurePermission(string permissionCode, int? targetBranchId = null)
        {
            if (!clsGlobalSession.HasPermission(permissionCode))
                throw new UnauthorizedAccessException("You do not have permission to perform this action.");

            if (!clsGlobalSession.IsGeneralManager &&
                targetBranchId.HasValue &&
                clsGlobalSession.BranchID != targetBranchId.Value)
            {
                throw new UnauthorizedAccessException("You cannot perform this action outside your assigned branch.");
            }
        }
    }
}