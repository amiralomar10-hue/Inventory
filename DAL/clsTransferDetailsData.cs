using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsTransferDetailsData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetTransferDetailsByTransferID(int TransferID)
        {
            DataTable dtDetails = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetTransferDetailsByTransferID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TransferID", TransferID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtDetails.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in GetTransferDetailsByTransferID for TransferID = {TransferID}.");
                }
            }

            return dtDetails;
        }

        public static DataTable GetAllTransferDetails()
        {
            DataTable dtDetails = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllTransferDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtDetails.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetAllTransferDetails while executing SP_GetAllTransferDetails.");
                }
            }

            return dtDetails;
        }
        public static bool AddBranchTransferDetail(int transferId, int productId, decimal quantity)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddBranchTransferDetail", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TransferID", transferId);
                command.Parameters.AddWithValue("@ProductID", productId);
                command.Parameters.AddWithValue("@Quantity", quantity);

                try
                {
                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in AddBranchTransferDetail for TransferID = {transferId}, ProductID = {productId}.");
                    return false;
                }
            }

        }

        public static bool AddBranchTransferDetail(
            SqlConnection connection,
            SqlTransaction transaction,
            int transferId,
            int productId,
            decimal quantity,
            int? userId = null)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            using (SqlCommand command = new SqlCommand("SP_AddBranchTransferDetail", connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TransferID", SqlDbType.Int).Value = transferId;
                command.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;

                var qtyParam = command.Parameters.Add("@Quantity", SqlDbType.Decimal);
                qtyParam.Precision = 18;
                qtyParam.Scale = 3;
                qtyParam.Value = quantity;

                command.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)userId ?? DBNull.Value;

                // „·«ÕŸ…: ≈–« ﬂ«‰ SP Ì” Œœ„ SET NOCOUNT ON »œÊ‰ SELECT/OUTPUT°
                // ExecuteNonQuery ﬁœ Ì—Ã⁄ -1 Õ Ï ⁄‰œ ‰Ã«Õ «·≈œ—«Ã.
                command.ExecuteNonQuery();
                return true;
            }
        }
    }
}
