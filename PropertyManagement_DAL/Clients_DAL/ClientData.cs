using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace Project.DataAccess
{
    public static class ClientData
    {
        public static int AddClient(
            string FirstName,
            string MiddleName,
            string LastName,
            string NationalNo,
            byte? Gender,
            DateTime? DateOfBirth,
            int NationalityCountryID,
            string PhoneNumber,
            string Email,
            bool IsActive,
            int CreatedBy,
            DateTime CreatedAt
        )
        {
            int newId = -1;

            string query =
                @"INSERT INTO [dbo].[Clients]
                    ([FirstName], [MiddleName], [LastName], [NationalNo], [Gender], [DateOfBirth],
                     [NationalityCountryID], [PhoneNumber], [Email], [IsActive], [CreatedBy], [CreatedAt])
                VALUES
                    (@FirstName, @MiddleName, @LastName, @NationalNo, @Gender, @DateOfBirth,
                     @NationalityCountryID, @PhoneNumber, @Email, @IsActive, @CreatedBy, @CreatedAt);

                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 30).Value = FirstName;
                command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 30).Value =
                    (object)MiddleName ?? DBNull.Value;
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 30).Value = LastName;
                command.Parameters.Add("@NationalNo", SqlDbType.VarChar, 20).Value = NationalNo;
                command.Parameters.Add("@Gender", SqlDbType.TinyInt).Value =
                    (object)Gender ?? DBNull.Value;
                command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value =
                    (object)DateOfBirth ?? DBNull.Value;
                command.Parameters.Add("@NationalityCountryID", SqlDbType.Int).Value =
                    NationalityCountryID;
                command.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 25).Value = PhoneNumber;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value =
                    (object)Email ?? DBNull.Value;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = CreatedBy;
                command.Parameters.Add("@CreatedAt", SqlDbType.DateTime2).Value = CreatedAt;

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

        public static bool GetClientByID(
            int ClientID,
            ref string FirstName,
            ref string MiddleName,
            ref string LastName,
            ref string NationalNo,
            ref byte? Gender,
            ref DateTime? DateOfBirth,
            ref int NationalityCountryID,
            ref string PhoneNumber,
            ref string Email,
            ref bool IsActive,
            ref int CreatedBy,
            ref DateTime CreatedAt
        )
        {
            bool isFound = false;

            string query =
                @"SELECT
                    [ClientID],
                    [FirstName],
                    [MiddleName],
                    [LastName],
                    [NationalNo],
                    [Gender],
                    [DateOfBirth],
                    [NationalityCountryID],
                    [PhoneNumber],
                    [Email],
                    [IsActive],
                    [CreatedBy],
                    [CreatedAt]
                FROM [dbo].[Clients]
                WHERE [ClientID] = @ClientID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = ClientID;

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            FirstName = Convert.ToString(reader["FirstName"]);

                            MiddleName =
                                reader["MiddleName"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["MiddleName"]);

                            LastName = Convert.ToString(reader["LastName"]);

                            NationalNo =
                                reader["NationalNo"] == DBNull.Value
                                    ? string.Empty
                                    : Convert.ToString(reader["NationalNo"]);

                            Gender =
                                reader["Gender"] == DBNull.Value
                                    ? (byte?)null
                                    : Convert.ToByte(reader["Gender"]);

                            DateOfBirth =
                                reader["DateOfBirth"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["DateOfBirth"]);

                            NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);

                            PhoneNumber = Convert.ToString(reader["PhoneNumber"]);

                            Email =
                                reader["Email"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Email"]);

                            IsActive = Convert.ToBoolean(reader["IsActive"]);
                            CreatedBy = Convert.ToInt32(reader["CreatedBy"]);
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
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

        public static DataTable GetAllClients()
        {
            DataTable dataTable = new DataTable();

            string query =
                @"SELECT
                    Clients.ClientID,
                    Clients.FirstName,
                    Clients.MiddleName,
                    Clients.LastName,
                    Clients.NationalNo,
                    Clients.Gender,
                    Clients.DateOfBirth,
                    Clients.PhoneNumber,
                    Clients.Email,
                    Clients.IsActive,
                    Clients.CreatedAt,
                    Users.Username AS CreatedBy
                FROM Clients
                INNER JOIN Users
                    ON Clients.CreatedBy = Users.UserID;";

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

        public static bool UpdateClient(
            string FirstName,
            string MiddleName,
            string LastName,
            string NationalNo,
            byte? Gender,
            DateTime? DateOfBirth,
            int NationalityCountryID,
            string PhoneNumber,
            string Email,
            bool IsActive,
            int ClientID
        )
        {
            int rowsAffected = 0;

            string query =
                @"UPDATE [dbo].[Clients]
                SET
                    [FirstName] = @FirstName,
                    [MiddleName] = @MiddleName,
                    [LastName] = @LastName,
                    [NationalNo] = @NationalNo,
                    [Gender] = @Gender,
                    [DateOfBirth] = @DateOfBirth,
                    [NationalityCountryID] = @NationalityCountryID,
                    [PhoneNumber] = @PhoneNumber,
                    [Email] = @Email,
                    [IsActive] = @IsActive
                WHERE [ClientID] = @ClientID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 30).Value = FirstName;
                command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 30).Value =
                    (object)MiddleName ?? DBNull.Value;
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 30).Value = LastName;
                command.Parameters.Add("@NationalNo", SqlDbType.VarChar, 20).Value = NationalNo;
                command.Parameters.Add("@Gender", SqlDbType.TinyInt).Value =
                    (object)Gender ?? DBNull.Value;
                command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value =
                    (object)DateOfBirth ?? DBNull.Value;
                command.Parameters.Add("@NationalityCountryID", SqlDbType.Int).Value =
                    NationalityCountryID;
                command.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 25).Value = PhoneNumber;
                command.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value =
                    (object)Email ?? DBNull.Value;
                command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = IsActive;
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = ClientID;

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

        public static bool DeleteClient(int ClientID)
        {
            int rowsAffected = 0;

            string query =
                @"DELETE FROM [dbo].[Clients]
                WHERE [ClientID] = @ClientID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = ClientID;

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

        public static bool IsClientExists(int ClientID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Clients]
                WHERE [ClientID] = @ClientID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = ClientID;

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

        public static int CountActiveRentalContractsToClient(int clientID)
        {
            string query =
                @"
                SELECT COUNT(1)
                FROM RentalContracts
                WHERE ClientID = @ClientID
                  AND ContractStatusID = 1;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = clientID;

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                    return 0;
                }
            }
        }

        public static int CountActiveSaleContractsToClient(int clientID)
        {
            string query =
                @"
                SELECT COUNT(1)
                FROM SaleContracts
                WHERE ClientID = @ClientID
                  AND ContractStatusID = 1;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = clientID;

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                    return 0;
                }
            }
        }

        public static decimal GetTotalRentalPaidToClient(int clientID)
        {
            string query =
                @"
                SELECT COALESCE(SUM(p.Amount), 0)
                FROM Payments p
                INNER JOIN RentalInstallments ri
                    ON p.InstallmentID = ri.InstallmentID
                INNER JOIN RentalContracts rc
                    ON ri.RentalContractID = rc.RentalContractID
                WHERE rc.ClientID = @ClientID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = clientID;

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null && result != DBNull.Value
                        ? Convert.ToDecimal(result)
                        : 0m;
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                    return 0m;
                }
            }
        }

        public static decimal GetRentalOutstandingToClient(int clientID)
        {
            string query =
                @"
                SELECT
                    COALESCE((
                        SELECT SUM(ri.Amount)
                        FROM RentalInstallments ri
                        INNER JOIN RentalContracts rc
                            ON ri.RentalContractID = rc.RentalContractID
                        WHERE rc.ClientID = @ClientID
                    ), 0)
                    -
                    COALESCE((
                        SELECT SUM(p.Amount)
                        FROM Payments p
                        INNER JOIN RentalInstallments ri
                            ON p.InstallmentID = ri.InstallmentID
                        INNER JOIN RentalContracts rc
                            ON ri.RentalContractID = rc.RentalContractID
                        WHERE rc.ClientID = @ClientID
                    ), 0);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = clientID;

                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null && result != DBNull.Value
                        ? Convert.ToDecimal(result)
                        : 0m;
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                    return 0m;
                }
            }
        }

        public static DataTable GetAllContractsToClient(int clientID)
        {
            DataTable table = new DataTable();

            string query =
                @"
                SELECT
                    rc.RentalContractID AS ContractID,
                    'Rental' AS ContractType,
                    rc.StartDate AS ContractDate,
                    rc.EndDate,
                    rc.RentAmount AS Amount,
                    cs.StatusNameEn
                FROM RentalContracts rc
                INNER JOIN ContractStatuses cs
                    ON rc.ContractStatusID = cs.ContractStatusID
                WHERE rc.ClientID = @ClientID

                UNION ALL

                SELECT
                    sc.SaleContractID AS ContractID,
                    'Sale' AS ContractType,
                    sc.SaleDate AS ContractDate,
                    CAST(NULL AS date) AS EndDate,
                    sc.SalePrice AS Amount,
                    cs.StatusNameEn
                FROM SaleContracts sc
                INNER JOIN ContractStatuses cs
                    ON sc.ContractStatusID = cs.ContractStatusID
                WHERE sc.ClientID = @ClientID

                ORDER BY ContractDate DESC;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = clientID;

                try
                {
                    adapter.Fill(table);
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return table;
        }
    }
}
