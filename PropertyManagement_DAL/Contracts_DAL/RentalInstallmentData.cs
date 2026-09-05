using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class RentalInstallmentData
    {
        public static int AddRentalInstallment(
            int RentalContractID,
            byte InstallmentNumber,
            DateTime DueDate,
            decimal Amount
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[RentalInstallments]
                    ([RentalContractID], [InstallmentNumber], [DueDate], [Amount])
                VALUES
                    (@RentalContractID, @InstallmentNumber, @DueDate, @Amount);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter rentalContractIDParameter = command.Parameters.Add(
                    "@RentalContractID",
                    SqlDbType.Int
                );
                rentalContractIDParameter.Value = RentalContractID;

                SqlParameter installmentNumberParameter = command.Parameters.Add(
                    "@InstallmentNumber",
                    SqlDbType.TinyInt
                );
                installmentNumberParameter.Value = InstallmentNumber;

                SqlParameter dueDateParameter = command.Parameters.Add("@DueDate", SqlDbType.Date);
                dueDateParameter.Value = DueDate;

                SqlParameter amountParameter = command.Parameters.Add("@Amount", SqlDbType.Decimal);
                amountParameter.Precision = 18;
                amountParameter.Scale = 2;
                amountParameter.Value = Amount;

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

        public static bool GetRentalInstallmentByID(
            int InstallmentID,
            ref int RentalContractID,
            ref byte InstallmentNumber,
            ref DateTime DueDate,
            ref decimal Amount
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [InstallmentID], [RentalContractID], [InstallmentNumber], [DueDate], [Amount]
                FROM [dbo].[RentalInstallments]
                WHERE [InstallmentID] = @InstallmentID;";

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

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            RentalContractID = Convert.ToInt32(reader["RentalContractID"]);
                            InstallmentNumber = Convert.ToByte(reader["InstallmentNumber"]);
                            DueDate = Convert.ToDateTime(reader["DueDate"]);
                            Amount = Convert.ToDecimal(reader["Amount"]);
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

        public static DataTable GetAllRentalInstallments()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [InstallmentID], [RentalContractID], [InstallmentNumber], [DueDate], [Amount]
                FROM [dbo].[RentalInstallments];";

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

        public static bool UpdateRentalInstallment(
            int RentalContractID,
            byte InstallmentNumber,
            DateTime DueDate,
            decimal Amount,
            int InstallmentID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[RentalInstallments]
                SET [RentalContractID] = @RentalContractID,
                    [InstallmentNumber] = @InstallmentNumber,
                    [DueDate] = @DueDate,
                    [Amount] = @Amount
                WHERE [InstallmentID] = @InstallmentID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter rentalContractIDParameter = command.Parameters.Add(
                    "@RentalContractID",
                    SqlDbType.Int
                );
                rentalContractIDParameter.Value = RentalContractID;

                SqlParameter installmentNumberParameter = command.Parameters.Add(
                    "@InstallmentNumber",
                    SqlDbType.TinyInt
                );
                installmentNumberParameter.Value = InstallmentNumber;

                SqlParameter dueDateParameter = command.Parameters.Add("@DueDate", SqlDbType.Date);
                dueDateParameter.Value = DueDate;

                SqlParameter amountParameter = command.Parameters.Add("@Amount", SqlDbType.Decimal);
                amountParameter.Precision = 18;
                amountParameter.Scale = 2;
                amountParameter.Value = Amount;

                SqlParameter installmentIDParameter = command.Parameters.Add(
                    "@InstallmentID",
                    SqlDbType.Int
                );
                installmentIDParameter.Value = InstallmentID;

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

        public static bool DeleteRentalInstallment(int InstallmentID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[RentalInstallments]
                WHERE [InstallmentID] = @InstallmentID;";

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

        public static bool IsRentalInstallmentExists(int InstallmentID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[RentalInstallments]
                WHERE [InstallmentID] = @InstallmentID;";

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
