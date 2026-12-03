using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsProductsData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetAllProducts()
        {
            DataTable dtProducts = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllProducts", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtProducts.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetAllProducts while executing SP_GetAllProducts.");
                }
            }

            return dtProducts;
        }

        public static bool GetProductByProductID(int ProductID, ref string ProductName, ref string SKU,
            ref DateTime? ProductionDate, ref DateTime? ExpiryDate, ref decimal Price,
            ref int? CategoryID, ref int SupplierID, ref bool IsActive)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetProductByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductID", ProductID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            ProductName = reader["ProductName"] != DBNull.Value ? (string)reader["ProductName"] : string.Empty;
                            SKU = reader["SKU"] != DBNull.Value ? (string)reader["SKU"] : string.Empty;
                            ProductionDate = reader["ProductionDate"] != DBNull.Value ? (DateTime?)reader["ProductionDate"] : null;
                            ExpiryDate = reader["ExpiryDate"] != DBNull.Value ? (DateTime?)reader["ExpiryDate"] : null;
                            Price = reader["Price"] != DBNull.Value ? (decimal)reader["Price"] : 0m;
                            CategoryID = reader["CategoryID"] != DBNull.Value ? (int?)reader["CategoryID"] : null;
                            SupplierID = (int)reader["SupplierID"];
                            IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsLogEvent.LogError(ex, $"Error in GetProductByProductID for ProductID = {ProductID}.");
                }
            }

            return isFound;
        }

        public static bool GetProductBySKU(string SKU, ref int ProductID, ref string ProductName,
            ref DateTime? ProductionDate, ref DateTime? ExpiryDate, ref decimal Price,
            ref int? CategoryID, ref int SupplierID, ref bool IsActive)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetProductBySKU", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SKU", SKU);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            ProductID = (int)reader["ProductID"];
                            ProductName = reader["ProductName"] != DBNull.Value ? (string)reader["ProductName"] : string.Empty;
                            ProductionDate = reader["ProductionDate"] != DBNull.Value ? (DateTime?)reader["ProductionDate"] : null;
                            ExpiryDate = reader["ExpiryDate"] != DBNull.Value ? (DateTime?)reader["ExpiryDate"] : null;
                            Price = reader["Price"] != DBNull.Value ? (decimal)reader["Price"] : 0m;
                            CategoryID = reader["CategoryID"] != DBNull.Value ? (int?)reader["CategoryID"] : null;
                            SupplierID = (int)reader["SupplierID"];
                            IsActive = reader["IsActive"] != DBNull.Value && (bool)reader["IsActive"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsLogEvent.LogError(ex, $"Error in GetProductBySKU for SKU = {SKU}.");
                }
            }

            return isFound;
        }

        public static int AddNewProduct(string ProductName, string SKU, DateTime? ProductionDate,
            DateTime? ExpiryDate, decimal Price, int? CategoryID, int SupplierID)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewProduct", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductName", ProductName);
                command.Parameters.AddWithValue("@SKU", SKU);
                command.Parameters.AddWithValue("@ProductionDate", (object)ProductionDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ExpiryDate", (object)ExpiryDate ?? DBNull.Value);

                command.Parameters.AddWithValue("@Price", Price);

                command.Parameters.AddWithValue("@CategoryID", (object)CategoryID ?? DBNull.Value);
                command.Parameters.AddWithValue("@SupplierID", SupplierID);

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
                    clsLogEvent.LogError(ex, $"Error in AddNewProduct for SKU = {SKU}.");
                }
            }

            return ID;
        }

        public static bool UpdateProduct(int ProductID, string ProductName, string SKU, DateTime? ProductionDate,
            DateTime? ExpiryDate, decimal Price, int? CategoryID, int SupplierID, bool IsActive)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_UpdateProduct", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductID", ProductID);
                command.Parameters.AddWithValue("@ProductName", ProductName);
                command.Parameters.AddWithValue("@SKU", SKU);
                command.Parameters.AddWithValue("@ProductionDate", (object)ProductionDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ExpiryDate", (object)ExpiryDate ?? DBNull.Value);

                command.Parameters.AddWithValue("@Price", Price);

                command.Parameters.AddWithValue("@CategoryID", (object)CategoryID ?? DBNull.Value);
                command.Parameters.AddWithValue("@SupplierID", SupplierID);
                command.Parameters.AddWithValue("@IsActive", IsActive);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in UpdateProduct for ProductID = {ProductID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteProduct(int ProductID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_DeleteProduct", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductID", ProductID);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in DeleteProduct for ProductID = {ProductID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool IsExistProduct(int ProductID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_IsExistProduct", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ProductID", ProductID);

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
                    clsLogEvent.LogError(ex, $"Error in IsExistProduct for ProductID = {ProductID}.");
                }
            }

            return isFound;
        }

        public static bool IsExistProductBySKU(string SKU)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_IsExistProductBySKU", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SKU", SKU);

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
                    clsLogEvent.LogError(ex, $"Error in IsExistProductBySKU for SKU = {SKU}.");
                }
            }

            return isFound;
        }
    }
}