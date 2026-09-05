using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class PaymentData
    {
        public static int AddPayment(
            int InstallmentID,
            int PaymentMethodID,
            decimal Amount,
            DateTime PaymentDate,
            string ReferenceNumber,
            int CreatedBy,
            string Notes
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Payments]
                    ([InstallmentID], [PaymentMethodID], [Amount], [PaymentDate], [ReferenceNumber], [CreatedBy], [Notes])
                VALUES
                    (@InstallmentID, @PaymentMethodID, @Amount, @PaymentDate, @ReferenceNumber, @CreatedBy, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter installmentIDParameter = command.Parameters.Add(
                    "@InstallmentID",
                    SqlDbType.Int
                );
                installmentIDParameter.Value = InstallmentID;

                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

                SqlParameter amountParameter = command.Parameters.Add("@Amount", SqlDbType.Decimal);
                amountParameter.Precision = 18;
                amountParameter.Scale = 2;
                amountParameter.Value = Amount;

                SqlParameter paymentDateParameter = command.Parameters.Add(
                    "@PaymentDate",
                    SqlDbType.DateTime2
                );
                paymentDateParameter.Value = PaymentDate;

                SqlParameter referenceNumberParameter = command.Parameters.Add(
                    "@ReferenceNumber",
                    SqlDbType.VarChar,
                    50
                );
                referenceNumberParameter.Value = (object)ReferenceNumber ?? DBNull.Value;

                SqlParameter createdByParameter = command.Parameters.Add(
                    "@CreatedBy",
                    SqlDbType.Int
                );
                createdByParameter.Value = CreatedBy;

                SqlParameter notesParameter = command.Parameters.Add(
                    "@Notes",
                    SqlDbType.NVarChar,
                    -1
                );
                notesParameter.Value = (object)Notes ?? DBNull.Value;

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

        public static bool GetPaymentByID(
            int PaymentID,
            ref int InstallmentID,
            ref int PaymentMethodID,
            ref decimal Amount,
            ref DateTime PaymentDate,
            ref string ReferenceNumber,
            ref int CreatedBy,
            ref string Notes
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [PaymentID], [InstallmentID], [PaymentMethodID], [Amount], [PaymentDate], [ReferenceNumber], [CreatedBy], [Notes]
                FROM [dbo].[Payments]
                WHERE [PaymentID] = @PaymentID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentIDParameter = command.Parameters.Add(
                    "@PaymentID",
                    SqlDbType.Int
                );
                paymentIDParameter.Value = PaymentID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            InstallmentID = Convert.ToInt32(reader["InstallmentID"]);
                            PaymentMethodID = Convert.ToInt32(reader["PaymentMethodID"]);
                            Amount = Convert.ToDecimal(reader["Amount"]);
                            PaymentDate = Convert.ToDateTime(reader["PaymentDate"]);
                            ReferenceNumber =
                                reader["ReferenceNumber"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["ReferenceNumber"]);
                            CreatedBy = Convert.ToInt32(reader["CreatedBy"]);
                            Notes =
                                reader["Notes"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Notes"]);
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

        public static bool CanApplyPayment(
            int installmentID,
            decimal amount,
            int? excludedPaymentID
        )
        {
            string query =
                @"
        SELECT
            CASE
                WHEN @Amount <=
                (
                    ri.Amount
                    -
                    COALESCE(
                        (
                            SELECT SUM(p.Amount)
                            FROM Payments p
                            WHERE p.InstallmentID = ri.InstallmentID
                              AND
                              (
                                  @ExcludedPaymentID IS NULL
                                  OR p.PaymentID <> @ExcludedPaymentID
                              )
                        ),
                        0
                    )
                )
                THEN 1
                ELSE 0
            END

        FROM RentalInstallments ri

        WHERE ri.InstallmentID = @InstallmentID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@InstallmentID", SqlDbType.Int).Value = installmentID;

                SqlParameter amountParameter = command.Parameters.Add("@Amount", SqlDbType.Decimal);

                amountParameter.Precision = 18;
                amountParameter.Scale = 2;
                amountParameter.Value = amount;

                command.Parameters.Add("@ExcludedPaymentID", SqlDbType.Int).Value =
                    (object)excludedPaymentID ?? DBNull.Value;

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);

                    return false;
                }
            }
        }

        public static DataTable GetAllPayments()
        {
            DataTable dataTable = new DataTable();

            string query =
                @"SELECT
            P.PaymentDate AS [Payment Date],

            CONCAT_WS(' ', C.FirstName, NULLIF(C.MiddleName, ''), C.LastName) AS [Client],

            COALESCE(
                NULLIF(RC.EjarContractNumber, ''),
                CAST(RC.RentalContractID AS varchar(20))
            ) AS [Contract],

            RI.InstallmentNumber AS [Installment],

            P.Amount AS [Amount],

            PM.PaymentMethodNameEn AS [Payment Method],

            P.ReferenceNumber AS [Reference No.],

            U.Username AS [Recorded By],

            P.Notes AS [Notes],

            P.PaymentID AS [Payment ID]

        FROM Payments P

        INNER JOIN RentalInstallments RI
            ON P.InstallmentID = RI.InstallmentID

        INNER JOIN RentalContracts RC
            ON RI.RentalContractID = RC.RentalContractID

        INNER JOIN Clients C
            ON RC.ClientID = C.ClientID

        INNER JOIN PaymentMethods PM
            ON P.PaymentMethodID = PM.PaymentMethodID

        INNER JOIN Users U
            ON P.CreatedBy = U.UserID

        ORDER BY P.PaymentDate DESC, P.PaymentID DESC;";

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

        public static bool UpdatePayment(
            int InstallmentID,
            int PaymentMethodID,
            decimal Amount,
            DateTime PaymentDate,
            string ReferenceNumber,
            string Notes,
            int PaymentID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Payments]
                SET [InstallmentID] = @InstallmentID,
                    [PaymentMethodID] = @PaymentMethodID,
                    [Amount] = @Amount,
                    [PaymentDate] = @PaymentDate,
                    [ReferenceNumber] = @ReferenceNumber,
                    [Notes] = @Notes
                WHERE [PaymentID] = @PaymentID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter installmentIDParameter = command.Parameters.Add(
                    "@InstallmentID",
                    SqlDbType.Int
                );
                installmentIDParameter.Value = InstallmentID;

                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

                SqlParameter amountParameter = command.Parameters.Add("@Amount", SqlDbType.Decimal);
                amountParameter.Precision = 18;
                amountParameter.Scale = 2;
                amountParameter.Value = Amount;

                SqlParameter paymentDateParameter = command.Parameters.Add(
                    "@PaymentDate",
                    SqlDbType.DateTime2
                );
                paymentDateParameter.Value = PaymentDate;

                SqlParameter referenceNumberParameter = command.Parameters.Add(
                    "@ReferenceNumber",
                    SqlDbType.VarChar,
                    50
                );
                referenceNumberParameter.Value = (object)ReferenceNumber ?? DBNull.Value;

                SqlParameter notesParameter = command.Parameters.Add(
                    "@Notes",
                    SqlDbType.NVarChar,
                    -1
                );
                notesParameter.Value = (object)Notes ?? DBNull.Value;

                SqlParameter paymentIDParameter = command.Parameters.Add(
                    "@PaymentID",
                    SqlDbType.Int
                );
                paymentIDParameter.Value = PaymentID;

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

        public static bool DeletePayment(int PaymentID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Payments]
                WHERE [PaymentID] = @PaymentID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentIDParameter = command.Parameters.Add(
                    "@PaymentID",
                    SqlDbType.Int
                );
                paymentIDParameter.Value = PaymentID;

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

        public static bool IsPaymentExists(int PaymentID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Payments]
                WHERE [PaymentID] = @PaymentID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter paymentIDParameter = command.Parameters.Add(
                    "@PaymentID",
                    SqlDbType.Int
                );
                paymentIDParameter.Value = PaymentID;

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
