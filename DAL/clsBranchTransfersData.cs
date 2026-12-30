using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsBranchTransfersData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetAllBranchTransfers()
        {
            DataTable dtTransfers = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllBranchTransfers", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {

                        dtTransfers.Load(reader);

                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetAllBranchTransfers while executing SP_GetAllBranchTransfers.");
                }
            }

            return dtTransfers;
        }

        public static bool GetBranchTransferByID(int TransferID, ref int SourceBranchID, ref int TargetBranchID,
            ref int RequestedByUserID, ref DateTime RequestDate, ref int? ApprovedByUserID,
            ref DateTime? ApprovedDate, ref int? ExecutedByUserID, ref DateTime? ExecutedDate, ref byte Status)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetBranchTransferByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TransferID", TransferID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            SourceBranchID = (int)reader["SourceBranchID"];
                            TargetBranchID = (int)reader["TargetBranchID"];
                            RequestedByUserID = (int)reader["RequestedByUserID"];
                            RequestDate = (DateTime)reader["RequestDate"];
                            ApprovedByUserID = reader["ApprovedByUserID"] != DBNull.Value ? (int?)reader["ApprovedByUserID"] : null;
                            ApprovedDate = reader["ApprovedDate"] != DBNull.Value ? (DateTime?)reader["ApprovedDate"] : null;
                            ExecutedByUserID = reader["ExecutedByUserID"] != DBNull.Value ? (int?)reader["ExecutedByUserID"] : null;
                            ExecutedDate = reader["ExecutedDate"] != DBNull.Value ? (DateTime?)reader["ExecutedDate"] : null;
                            Status = (byte)reader["Status"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetBranchTransferByID for TransferID = {TransferID}.");
                }
            }

            return isFound;
        }

        // SP_AddBranchTransfer returns the new ID through an OUTPUT parameter (@NewTransferID).
        // @Status is not passed, so it takes the SP default (1 = Pending).
        public static int AddBranchTransfer(int SourceBranchID, int TargetBranchID, int RequestedByUserID)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddBranchTransfer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SourceBranchID", SourceBranchID);
                command.Parameters.AddWithValue("@TargetBranchID", TargetBranchID);
                command.Parameters.AddWithValue("@RequestedByUserID", RequestedByUserID);

                SqlParameter newIDParam = new SqlParameter("@NewTransferID", SqlDbType.Int);
                newIDParam.Direction = ParameterDirection.Output;
                command.Parameters.Add(newIDParam);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    if (newIDParam.Value != null && newIDParam.Value != DBNull.Value)
                    {
                        ID = Convert.ToInt32(newIDParam.Value);
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in AddBranchTransfer from BranchID = {SourceBranchID} to BranchID = {TargetBranchID}.");
                }
            }

            return ID;
        }

        // The next three SPs use SET NOCOUNT ON, so ExecuteNonQuery cannot be used to detect success.
        // On any failure the SP rolls back and raises an error, which lands in the catch below.
        public static bool UpdateBranchTransfer(int TransferID, int SourceBranchID, int TargetBranchID,
            byte Status, int? UserID = null)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_UpdateBranchTransfer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TransferID", TransferID);
                command.Parameters.AddWithValue("@SourceBranchID", SourceBranchID);
                command.Parameters.AddWithValue("@TargetBranchID", TargetBranchID);
                command.Parameters.AddWithValue("@Status", Status);
                command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in UpdateBranchTransfer for TransferID = {TransferID}.");
                    return false;
                }
            }

            return true;
        }

        // @ApprovedStatus is not passed, so it takes the SP default (2 = Approved).
        public static bool ApproveBranchTransfer(int TransferID, int ApprovedByUserID)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_ApproveBranchTransfer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@TransferID", TransferID);
                command.Parameters.AddWithValue("@ApprovedByUserID", ApprovedByUserID);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in ApproveBranchTransfer for TransferID = {TransferID}.");
                    return false;
                }
            }

            return true;
        }

        // Moves ONE product between two branches (SP_Transfer works one product per call).
        public static bool TransferProduct(int FromBranchID, int ToBranchID, decimal Quantity,
            int TransferID, int ProductID, int UserID)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_Transfer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromBranchID", FromBranchID);
                command.Parameters.AddWithValue("@ToBranchID", ToBranchID);
                command.Parameters.AddWithValue("@Quantity", Quantity);
                command.Parameters.AddWithValue("@Transfer", TransferID);
                command.Parameters.AddWithValue("@ProductID", ProductID);
                command.Parameters.AddWithValue("@UserID", UserID);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in TransferProduct for TransferID = {TransferID}, ProductID = {ProductID}.");
                    return false;
                }
            }

            return true;
        }
        public static int AddBranchTransferWithDetails(
            int sourceBranchId,
            int targetBranchId,
            int requestedByUserId,
            int? userId,
            IEnumerable<(int ProductID, decimal Quantity)> details)
        {
            if (details == null)
                throw new ArgumentNullException(nameof(details));

            var detailList = new List<(int ProductID, decimal Quantity)>(details);
            if (detailList.Count == 0)
                throw new ArgumentException("Transfer details cannot be empty.", nameof(details));

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int transferId;

                        using (SqlCommand cmdHeader = new SqlCommand("SP_AddBranchTransfer", connection, transaction))
                        {
                            cmdHeader.CommandType = CommandType.StoredProcedure;
                            cmdHeader.Parameters.Add("@SourceBranchID", SqlDbType.Int).Value = sourceBranchId;
                            cmdHeader.Parameters.Add("@TargetBranchID", SqlDbType.Int).Value = targetBranchId;
                            cmdHeader.Parameters.Add("@RequestedByUserID", SqlDbType.Int).Value = requestedByUserId;

                            SqlParameter outId = new SqlParameter("@NewTransferID", SqlDbType.Int)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmdHeader.Parameters.Add(outId);

                            cmdHeader.ExecuteNonQuery();

                            transferId = (outId.Value != null && outId.Value != DBNull.Value)
                                ? Convert.ToInt32(outId.Value)
                                : -1;
                        }

                        if (transferId <= 0)
                            throw new InvalidOperationException("Failed to create branch transfer header.");

                        foreach (var item in detailList)
                        {
                            if (item.ProductID <= 0 || item.Quantity <= 0m)
                                throw new ArgumentException($"Invalid detail item: ProductID={item.ProductID}, Quantity={item.Quantity}.");

                            bool saved = clsTransferDetailsData.AddBranchTransferDetail(
                                connection,
                                transaction,
                                transferId,
                                item.ProductID,
                                item.Quantity,
                                userId);

                            if (!saved)
                                throw new InvalidOperationException($"Failed to save transfer detail for ProductID={item.ProductID}.");
                        }

                        transaction.Commit();
                        return transferId;
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // ÊÌÇåá ÎØÃ ÇáÊÑÇÌÚ ÇáËÇäæí ááÍÝÇÙ Úáì ÇáÇÓÊËäÇÁ ÇáÃÕáí
                        }

                        clsEventLogger.LogError(
                            ex,
                            $"Rollback in AddBranchTransferWithDetails ({sourceBranchId} -> {targetBranchId}).");
                        throw;
                    }

                }
            }
        }
        public static bool ExecuteTransferItem(
      int transferId,
      int productId,
      decimal quantity,
      int executedByUserId)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_ExecuteTransferItem", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TransferID", SqlDbType.Int).Value = transferId;
                command.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;

                SqlParameter qtyParam = new SqlParameter("@Quantity", SqlDbType.Decimal)
                {
                    Precision = 18,
                    Scale = 3,
                    Value = quantity
                };
                command.Parameters.Add(qtyParam);

                command.Parameters.Add("@ExecutedByID", SqlDbType.Int).Value = executedByUserId;

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(
                        ex,
                        $"Error in ExecuteTransferItem for TransferID = {transferId}, ProductID = {productId}.");
                    return false;
                }
            }
        }

        public static bool MarkBranchTransferExecuted(int transferId, int executedByUserId)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_MarkBranchTransferExecuted", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@TransferID", SqlDbType.Int).Value = transferId;
                command.Parameters.Add("@ExecutedByID", SqlDbType.Int).Value = executedByUserId;

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(
                        ex,
                        $"Error in MarkBranchTransferExecuted for TransferID = {transferId}, ExecutedByID = {executedByUserId}.");
                    return false;
                }
            }
        }
    }
 }
