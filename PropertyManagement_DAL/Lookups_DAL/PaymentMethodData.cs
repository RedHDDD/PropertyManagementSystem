using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class PaymentMethodData
    {
        public static int AddPaymentMethod(string PaymentMethodNameAr, string PaymentMethodNameEn)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[PaymentMethods]
                    ([PaymentMethodNameAr], [PaymentMethodNameEn])
                VALUES
                    (@PaymentMethodNameAr, @PaymentMethodNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentMethodNameArParameter = command.Parameters.Add(
                    "@PaymentMethodNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                paymentMethodNameArParameter.Value = PaymentMethodNameAr;

                SqlParameter paymentMethodNameEnParameter = command.Parameters.Add(
                    "@PaymentMethodNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                paymentMethodNameEnParameter.Value = PaymentMethodNameEn;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        newId = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return newId;
        }

        public static bool GetPaymentMethodByID(
            int PaymentMethodID,
            ref string PaymentMethodNameAr,
            ref string PaymentMethodNameEn
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [PaymentMethodID], [PaymentMethodNameAr], [PaymentMethodNameEn]
                FROM [dbo].[PaymentMethods]
                WHERE [PaymentMethodID] = @PaymentMethodID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            PaymentMethodNameAr = Convert.ToString(reader["PaymentMethodNameAr"]);
                            PaymentMethodNameEn = Convert.ToString(reader["PaymentMethodNameEn"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return isFound;
        }

        public static DataTable GetAllPaymentMethods()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [PaymentMethodID], [PaymentMethodNameAr], [PaymentMethodNameEn]
                FROM [dbo].[PaymentMethods];";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                try
                {
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return dataTable;
        }

        public static bool UpdatePaymentMethod(
            string PaymentMethodNameAr,
            string PaymentMethodNameEn,
            int PaymentMethodID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[PaymentMethods]
                SET [PaymentMethodNameAr] = @PaymentMethodNameAr,
                    [PaymentMethodNameEn] = @PaymentMethodNameEn
                WHERE [PaymentMethodID] = @PaymentMethodID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentMethodNameArParameter = command.Parameters.Add(
                    "@PaymentMethodNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                paymentMethodNameArParameter.Value = PaymentMethodNameAr;

                SqlParameter paymentMethodNameEnParameter = command.Parameters.Add(
                    "@PaymentMethodNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                paymentMethodNameEnParameter.Value = PaymentMethodNameEn;

                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeletePaymentMethod(int PaymentMethodID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[PaymentMethods]
                WHERE [PaymentMethodID] = @PaymentMethodID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return rowsAffected > 0;
        }

        public static bool IsPaymentMethodExists(int PaymentMethodID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[PaymentMethods]
                WHERE [PaymentMethodID] = @PaymentMethodID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

                try
                {
                    connection.Open();
                    return command.ExecuteScalar() != null;
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                    return false;
                }
            }
        }
    }
}
