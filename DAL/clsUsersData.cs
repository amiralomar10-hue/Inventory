using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsUsersData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetAllUsers()
        {
            DataTable dtUsers = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllUsers", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtUsers.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetAllUsers while executing SP_GetAllUsers.");
                }
            }

            return dtUsers;
        }

        public static bool GetUserByUserID(int UserID, ref string FirstName, ref string LastName,
            ref string Email, ref string PasswordHash, ref int RoleID, ref int BranchID,
            ref bool IsActive, ref DateTime CreatedAt, ref bool MustChangePassword)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetUserByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            FirstName = reader["FirstName"] != DBNull.Value ? (string)reader["FirstName"] : string.Empty;
                            LastName = reader["LastName"] != DBNull.Value ? (string)reader["LastName"] : string.Empty;
                            Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : string.Empty;
                            PasswordHash = reader["PasswordHash"] != DBNull.Value ? (string)reader["PasswordHash"] : string.Empty;
                            RoleID = reader["RoleID"] != DBNull.Value ? (int)reader["RoleID"] : 0;
                            BranchID = reader["BranchID"] != DBNull.Value ? (int)reader["BranchID"] : 0;
                            IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                            CreatedAt = reader["CreatedAt"] != DBNull.Value ? (DateTime)reader["CreatedAt"] : DateTime.MinValue;
                            MustChangePassword = reader["MustChangePassword"] != DBNull.Value && (bool)reader["MustChangePassword"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetUserByUserID for UserID = {UserID}.");
                }
            }

            return isFound;
        }

        public static bool GetUserByName(string FirstName, string LastName, ref int UserID,
            ref string Email, ref string PasswordHash, ref int RoleID, ref int BranchID,
            ref bool IsActive, ref DateTime CreatedAt, ref bool MustChangePassword)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetUserByName", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FirstName", FirstName);
                command.Parameters.AddWithValue("@LastName", LastName);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            UserID = (int)reader["UserID"];
                            Email = reader["Email"] != DBNull.Value ? (string)reader["Email"] : string.Empty;
                            PasswordHash = reader["PasswordHash"] != DBNull.Value ? (string)reader["PasswordHash"] : string.Empty;
                            RoleID = reader["RoleID"] != DBNull.Value ? (int)reader["RoleID"] : 0;
                            BranchID = reader["BranchID"] != DBNull.Value ? (int)reader["BranchID"] : 0;
                            IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                            CreatedAt = reader["CreatedAt"] != DBNull.Value ? (DateTime)reader["CreatedAt"] : DateTime.MinValue;
                            MustChangePassword = reader["MustChangePassword"] != DBNull.Value && (bool)reader["MustChangePassword"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetUserByName for FirstName = {FirstName}, LastName = {LastName}.");
                }
            }

            return isFound;
        }

        public static int AddNewUser(string FirstName, string LastName, string Email, string PasswordHash,
            int RoleID, int BranchID, DateTime CreatedAt, bool MustChangePassword, int ActorUserID = 0)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FirstName", FirstName);
                command.Parameters.AddWithValue("@LastName", LastName);
                command.Parameters.AddWithValue("@Email", Email);
                command.Parameters.AddWithValue("@PasswordHash", PasswordHash);
                command.Parameters.AddWithValue("@RoleID", RoleID);
                command.Parameters.Add("@BranchID", SqlDbType.Int).Value =
                    BranchID > 0 ? (object)BranchID : DBNull.Value;
                command.Parameters.AddWithValue("@CreatedAt", CreatedAt);
                command.Parameters.AddWithValue("@MustChangePassword", MustChangePassword);
                command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value =
                    ActorUserID > 0 ? (object)ActorUserID : DBNull.Value;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        ID = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in AddNewUser for Email = {Email}.");
                }
            }

            return ID;
        }

        public static bool UpdateUser(int UserID, string FirstName, string LastName, string Email,
            int RoleID, int BranchID, bool IsActive, DateTime CreatedAt,
            bool MustChangePassword, int ActorUserID = 0)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_UpdateUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@FirstName", FirstName);
                command.Parameters.AddWithValue("@LastName", LastName);
                command.Parameters.AddWithValue("@Email", Email);
                command.Parameters.AddWithValue("@RoleID", RoleID);
                command.Parameters.Add("@BranchID", SqlDbType.Int).Value =
                    BranchID > 0 ? (object)BranchID : DBNull.Value;
                command.Parameters.AddWithValue("@IsActive", IsActive);
                command.Parameters.AddWithValue("@CreatedAt", CreatedAt);
                command.Parameters.AddWithValue("@MustChangePassword", MustChangePassword);
                command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value =
                    ActorUserID > 0 ? (object)ActorUserID : DBNull.Value;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in UpdateUser for UserID = {UserID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteUser(int UserID, int ActorUserID = 0)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_DeleteUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.Add("@ActorUserID", SqlDbType.Int).Value =
                    ActorUserID > 0 ? (object)ActorUserID : DBNull.Value;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in DeleteUser for UserID = {UserID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool IsExistUser(int UserID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_IsExistUser", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        isFound = reader.HasRows;
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in IsExistUser for UserID = {UserID}.");
                }
            }

            return isFound;
        }

        public static bool GetUserByEmailAndPassword(string email, string Password, ref int UserID, ref string FirstName, ref string LastName
            , ref int RoleID, ref int BranchID,
            ref bool IsActive, ref DateTime CreatedAt, ref bool MustChangePassword)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetUserByEmailAndPassword", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", Password);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            UserID = (int)reader["UserID"];
                            FirstName = reader["FirstName"] != DBNull.Value ? (string)reader["FirstName"] : string.Empty;
                            LastName = reader["LastName"] != DBNull.Value ? (string)reader["LastName"] : string.Empty;
                            RoleID = reader["RoleID"] != DBNull.Value ? (int)reader["RoleID"] : 0;
                            BranchID = reader["BranchID"] != DBNull.Value ? (int)reader["BranchID"] : 0;
                            IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                            CreatedAt = reader["CreatedAt"] != DBNull.Value ? (DateTime)reader["CreatedAt"] : DateTime.MinValue;
                            MustChangePassword = reader["MustChangePassword"] != DBNull.Value && (bool)reader["MustChangePassword"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetUserByEmailAndPassword for Email = {email}, Password = {Password}.");
                }
            }

            return isFound;
        }

        public static bool ChangePassword(int UserID, string Password)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_ChangePassword", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@PasswordHash", Password);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in ChangePassword for UserID = {UserID}.");
                    return false;
                }
            }
            return (rowsAffected > 0);
        }
    }
}