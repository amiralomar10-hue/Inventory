using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsSuppliersData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetAllSuppliers()
        {
            DataTable dtSuppliers = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllSuppliers", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtSuppliers.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetAllSuppliers while executing SP_GetAllSuppliers.");
                }
            }

            return dtSuppliers;
        }

        public static bool GetSupplierBySupplierID(int SupplierID, ref string SupplierName, ref string Phone, ref bool IsActive)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetSupplierByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", SupplierID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            SupplierName = reader["SupplierName"] != DBNull.Value ? (string)reader["SupplierName"] : string.Empty;
                            Phone = reader["Phone"] != DBNull.Value ? (string)reader["Phone"] : string.Empty;
                            IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsLogEvent.LogError(ex, $"Error in GetSupplierBySupplierID for SupplierID = {SupplierID}.");
                }
            }

            return isFound;
        }

        public static int AddNewSupplier(string SupplierName, string Phone)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewSupplier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierName", SupplierName);
                command.Parameters.AddWithValue("@Phone", Phone);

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
                    clsLogEvent.LogError(ex, $"Error in AddNewSupplier for SupplierName = {SupplierName}.");
                }
            }

            return ID;
        }

        public static bool UpdateSupplier(int SupplierID, string SupplierName, string Phone, bool IsActive)
        {
            int rowsAffected = 0; using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_UpdateSupplier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", SupplierID);
                command.Parameters.AddWithValue("@SupplierName", SupplierName);
                command.Parameters.AddWithValue("@Phone", Phone);
                command.Parameters.AddWithValue("@IsActive", IsActive);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in UpdateSupplier for SupplierID = {SupplierID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteSupplier(int SupplierID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_DeleteSupplier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", SupplierID);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in DeleteSupplier for SupplierID = {SupplierID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool IsExistSupplier(int SupplierID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_IsExistSupplier", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", SupplierID);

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
                    clsLogEvent.LogError(ex, $"Error in IsExistSupplier for SupplierID = {SupplierID}.");
                }
            }

            return isFound;
        }
    }
}