using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsBranchInventoryData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetAllBranchInventory()
        {
            DataTable dtInventory = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllBranchInventory", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtInventory.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetAllBranchInventory while executing SP_GetAllBranchInventory.");
                }
            }

            return dtInventory;
        }



        public static bool GetBranchInventoryByBranchID(int BranchID, ref int BranchInventoryID, ref int ProductID,
            ref decimal Quantity, ref decimal ReorderLimit, ref DateTime? LastUpdated)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetBranchInventoryByBranchID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", BranchID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            BranchInventoryID = (int)reader["BranchInventoryID"];
                            ProductID = (int)reader["ProductID"];
                            Quantity = reader["Quantity"] != DBNull.Value ? (decimal)reader["Quantity"] : 0m;
                            ReorderLimit = reader["ReorderLimit"] != DBNull.Value ? (decimal)reader["ReorderLimit"] : 0m;
                            LastUpdated = reader["LastUpdated"] != DBNull.Value ? (DateTime?)reader["LastUpdated"] : null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetBranchInventoryByBranchID for BranchID = {BranchID}.");
                }
            }

            return isFound;
        }

        public static bool GetBranchInventoryByID(int BranchInventoryID, ref int BranchID, ref int ProductID,
            ref decimal Quantity, ref decimal ReorderLimit, ref DateTime? LastUpdated)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetBranchInventoryByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchInventoryID", BranchInventoryID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            BranchID = (int)reader["BranchID"];
                            ProductID = (int)reader["ProductID"];
                            Quantity = reader["Quantity"] != DBNull.Value ? (decimal)reader["Quantity"] : 0m;
                            ReorderLimit = reader["ReorderLimit"] != DBNull.Value ? (decimal)reader["ReorderLimit"] : 0m;
                            LastUpdated = reader["LastUpdated"] != DBNull.Value ? (DateTime?)reader["LastUpdated"] : null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetBranchInventoryByID for BranchInventoryID = {BranchInventoryID}.");
                }
            }

            return isFound;
        }

        public static bool GetBranchInventoryByBranchAndProduct(int BranchID, int ProductID,
            ref int BranchInventoryID, ref decimal Quantity, ref decimal ReorderLimit, ref DateTime? LastUpdated)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetBranchInventoryByBranchAndProduct", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", BranchID);
                command.Parameters.AddWithValue("@ProductID", ProductID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            BranchInventoryID = (int)reader["BranchInventoryID"];
                            Quantity = reader["Quantity"] != DBNull.Value ? (decimal)reader["Quantity"] : 0m;
                            ReorderLimit = reader["ReorderLimit"] != DBNull.Value ? (decimal)reader["ReorderLimit"] : 0m;
                            LastUpdated = reader["LastUpdated"] != DBNull.Value ? (DateTime?)reader["LastUpdated"] : null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetBranchInventoryByBranchAndProduct for BranchID = {BranchID}, ProductID = {ProductID}.");
                }
            }

            return isFound;
        }

        public static int AddNewBranchInventory(int BranchID, int ProductID, decimal Quantity, decimal ReorderLimit)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewBranchInventory", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", BranchID);
                command.Parameters.AddWithValue("@ProductID", ProductID);

                command.Parameters.AddWithValue("@Quantity", Quantity);

                command.Parameters.AddWithValue("@ReorderLimit", ReorderLimit);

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
                    clsEventLogger.LogError(ex, $"Error in AddNewBranchInventory for BranchID = {BranchID}, ProductID = {ProductID}.");
                }
            }

            return ID;
        }

        public static bool UpdateBranchInventory(int BranchInventoryID, decimal Quantity, decimal ReorderLimit)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_UpdateBranchInventory", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchInventoryID", BranchInventoryID);

                command.Parameters.AddWithValue("@Quantity", Quantity);

                command.Parameters.AddWithValue("@ReorderLimit", ReorderLimit);
                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in UpdateBranchInventory for BranchInventoryID = {BranchInventoryID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteBranchInventory(int BranchInventoryID)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_DeleteBranchInventory", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchInventoryID", BranchInventoryID);

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in DeleteBranchInventory for BranchInventoryID = {BranchInventoryID}.");
                    return false;
                }
            }

            return rowsAffected > 0;
        }

        public static bool IsExistBranchInventory(int BranchInventoryID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_IsExistBranchInventory", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchInventoryID", BranchInventoryID);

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
                    clsEventLogger.LogError(ex, $"Error in IsExistBranchInventory for BranchInventoryID = {BranchInventoryID}.");
                }
            }

            return isFound;
        }

        public static bool IsExistBranchInventoryByBranchAndProduct(int BranchID, int ProductID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_IsExistBranchInventoryByBranchAndProduct", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", BranchID);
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
                    clsEventLogger.LogError(ex, $"Error in IsExistBranchInventoryByBranchAndProduct for BranchID = {BranchID}, ProductID = {ProductID}.");
                }
            }

            return isFound;
        }
          public static DataTable GetBranchLowStockProducts(int branchId)
            {
                var dt = new DataTable();

                using (var conn = new SqlConnection(ConnectionString))
                using (var cmd = new SqlCommand("dbo.sp_GetBranchLowStockProducts", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@BranchID", SqlDbType.Int).Value = branchId;

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }

                return dt;
            }
        }
    }

