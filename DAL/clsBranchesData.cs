using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsBranchesData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetAllBranches()
        {
            DataTable dtBranches = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllBranches", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtBranches.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetAllBranches while executing SP_GetAllBranches.");
                }
            }

            return dtBranches;
        }

        public static bool GetBranchByBranchID(int BranchID, ref string BranchName, ref string City, ref bool IsActive)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetBranchByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BranchID", SqlDbType.Int).Value = BranchID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            BranchName = reader["BranchName"] != DBNull.Value ? (string)reader["BranchName"] : string.Empty;
                            City = reader["City"] != DBNull.Value ? (string)reader["City"] : string.Empty;
                            IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsLogEvent.LogError(ex, $"Error in GetBranchByBranchID for BranchID = {BranchID}.");
                }
            }

            return isFound;
        }

        public static int AddNewBranch(string BranchName, string City)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewBranch", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BranchName", SqlDbType.NVarChar, 50).Value = BranchName;
                command.Parameters.Add("@City", SqlDbType.NVarChar, 40).Value = City;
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
                    clsLogEvent.LogError(ex, $"Error in AddNewBranch for BranchName = {BranchName}.");
                }
            }

            return ID;
        }

        public static bool UpdateBranch(int BranchID, string BranchName, string City, bool IsActive)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_UpdateBranch", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BranchID", SqlDbType.Int).Value = BranchID;
                command.Parameters.Add("@BranchName", SqlDbType.NVarChar, 50).Value = BranchName;
                command.Parameters.Add("@City", SqlDbType.NVarChar, 40).Value = City;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in UpdateBranch for BranchID = {BranchID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteBranch(int BranchID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_DeleteBranch", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BranchID", SqlDbType.Int).Value = BranchID;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in DeleteBranch for BranchID = {BranchID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool IsExistBranch(int BranchID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_IsExistBranch", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@BranchID", SqlDbType.Int).Value = BranchID;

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
                    clsLogEvent.LogError(ex, $"Error in IsExistBranch for BranchID = {BranchID}.");
                }
            }

            return isFound;
        }
    }
}