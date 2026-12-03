using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using LogEvent;
namespace DAL
{

    public class clsRolesData
    {

       private static readonly string ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");
       public static DataTable GetAllRoles()
        {
            DataTable allRoles = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllRoles", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                allRoles.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsLogEvent.LogError(ex, "Error in GetAllRoles while executing SP_GetAllRoles");
                    }
                }
            }
            return allRoles;
        }

        public static bool GetRolesByRoleID(int RoleID, ref string RoleName)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {


                using (SqlCommand command = new SqlCommand("SP_GetRoleByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@RoleID", RoleID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                isFound = true;
                                RoleName = reader["RoleName"] != DBNull.Value ? (string)reader["BranchName"] : string.Empty;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                        clsLogEvent.LogError(ex, $"Error in GetRolesByRoleID for RoleID={RoleID}.");
                    }
                }
            }

            return isFound;
        }

    }
}
