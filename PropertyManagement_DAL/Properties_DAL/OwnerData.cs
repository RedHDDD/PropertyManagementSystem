using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class OwnerData
    {
        public static int AddOwner(
            string FirstName,
            string MiddleName,
            string LastName,
            string NationalNo,
            byte? Gender,
            DateTime? DateOfBirth,
            string Email,
            string PhoneNumber,
            int NationalityCountryID,
            bool isActive,
            DateTime CreatedAt,
            int CreatedBy
        )
        {
            int newId = -1;

            string query =
                @"INSERT INTO [dbo].[Owners]
                    (
                        [FirstName],
                        [MiddleName],
                        [LastName],
                        [NationalNo],
                        [Gender],
                        [DateOfBirth],
                        [Email],
                        [PhoneNumber],
                        [NationalityCountryID],
                        [isActive],
                        [CreatedAt],
                        [CreatedBy]
                    )
                VALUES
                    (
                        @FirstName,
                        @MiddleName,
                        @LastName,
                        @NationalNo,
                        @Gender,
                        @DateOfBirth,
                        @Email,
                        @PhoneNumber,
                        @NationalityCountryID,
                        @isActive,
                        @CreatedAt,
                        @CreatedBy
                    );

                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = FirstName;

                command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value =
                    (object)MiddleName ?? DBNull.Value;

                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = LastName;

                command.Parameters.Add("@NationalNo", SqlDbType.VarChar, 20).Value = NationalNo;

                command.Parameters.Add("@Gender", SqlDbType.TinyInt).Value =
                    (object)Gender ?? DBNull.Value;

                command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value =
                    (object)DateOfBirth ?? DBNull.Value;

                command.Parameters.Add("@Email", SqlDbType.VarChar, 80).Value = Email;

                command.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 25).Value = PhoneNumber;

                command.Parameters.Add("@NationalityCountryID", SqlDbType.Int).Value =
                    NationalityCountryID;

                command.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;

                command.Parameters.Add("@CreatedAt", SqlDbType.DateTime2).Value = CreatedAt;

                command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = CreatedBy;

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

        public static bool GetOwnerByID(
            int OwnerID,
            ref string FirstName,
            ref string MiddleName,
            ref string LastName,
            ref string NationalNo,
            ref byte? Gender,
            ref DateTime? DateOfBirth,
            ref string Email,
            ref string PhoneNumber,
            ref int NationalityCountryID,
            ref bool isActive,
            ref DateTime CreatedAt,
            ref int CreatedBy
        )
        {
            bool isFound = false;

            string query =
                @"SELECT
                    [OwnerID],
                    [FirstName],
                    [MiddleName],
                    [LastName],
                    [NationalNo],
                    [Gender],
                    [DateOfBirth],
                    [Email],
                    [PhoneNumber],
                    [NationalityCountryID],
                    [isActive],
                    [CreatedAt],
                    [CreatedBy]
                FROM [dbo].[Owners]
                WHERE [OwnerID] = @OwnerID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@OwnerID", SqlDbType.Int).Value = OwnerID;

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

                            Email = Convert.ToString(reader["Email"]);

                            PhoneNumber = Convert.ToString(reader["PhoneNumber"]);

                            NationalityCountryID = Convert.ToInt32(reader["NationalityCountryID"]);

                            isActive = Convert.ToBoolean(reader["isActive"]);

                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);

                            CreatedBy = Convert.ToInt32(reader["CreatedBy"]);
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

        public static DataTable GetAllOwners()
        {
            DataTable dataTable = new DataTable();

            string query =
                @"SELECT
                    Owners.OwnerID,
                    Owners.FirstName,
                    Owners.MiddleName,
                    Owners.LastName,
                    Owners.NationalNo,
                    Owners.Gender,
                    Owners.DateOfBirth,
                    Owners.Email,
                    Owners.PhoneNumber,
                    Countries.CountryNameEn AS Country,
                    Owners.isActive,
                    Users.Username AS CreatedBy,
                    Owners.CreatedAt
                FROM Owners
                INNER JOIN Countries
                    ON Owners.NationalityCountryID = Countries.CountryID
                INNER JOIN Users
                    ON Owners.CreatedBy = Users.UserID;";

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

        public static bool UpdateOwner(
            string FirstName,
            string MiddleName,
            string LastName,
            string NationalNo,
            byte? Gender,
            DateTime? DateOfBirth,
            string Email,
            string PhoneNumber,
            int NationalityCountryID,
            bool isActive,
            int OwnerID
        )
        {
            int rowsAffected = 0;

            string query =
                @"UPDATE [dbo].[Owners]
                SET
                    [FirstName] = @FirstName,
                    [MiddleName] = @MiddleName,
                    [LastName] = @LastName,
                    [NationalNo] = @NationalNo,
                    [Gender] = @Gender,
                    [DateOfBirth] = @DateOfBirth,
                    [Email] = @Email,
                    [PhoneNumber] = @PhoneNumber,
                    [NationalityCountryID] = @NationalityCountryID,
                    [isActive] = @isActive
                WHERE [OwnerID] = @OwnerID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = FirstName;

                command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 50).Value =
                    (object)MiddleName ?? DBNull.Value;

                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = LastName;

                command.Parameters.Add("@NationalNo", SqlDbType.VarChar, 20).Value = NationalNo;

                command.Parameters.Add("@Gender", SqlDbType.TinyInt).Value =
                    (object)Gender ?? DBNull.Value;

                command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value =
                    (object)DateOfBirth ?? DBNull.Value;

                command.Parameters.Add("@Email", SqlDbType.VarChar, 80).Value = Email;

                command.Parameters.Add("@PhoneNumber", SqlDbType.VarChar, 25).Value = PhoneNumber;

                command.Parameters.Add("@NationalityCountryID", SqlDbType.Int).Value =
                    NationalityCountryID;

                command.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;

                command.Parameters.Add("@OwnerID", SqlDbType.Int).Value = OwnerID;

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

        public static bool DeleteOwner(int OwnerID)
        {
            int rowsAffected = 0;

            string query =
                @"DELETE FROM [dbo].[Owners]
                WHERE [OwnerID] = @OwnerID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@OwnerID", SqlDbType.Int).Value = OwnerID;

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

        public static bool IsOwnerExists(int OwnerID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Owners]
                WHERE [OwnerID] = @OwnerID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@OwnerID", SqlDbType.Int).Value = OwnerID;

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

        public static bool GetCountryCodeByCountryNameEn(
            string CountryNameEn,
            ref string CountryCode
        )
        {
            bool isFound = false;

            string query =
                @"SELECT
                    [CountryNameEn],
                    [CountryCode]
                FROM [dbo].[Countries]
                WHERE [CountryNameEn] = @CountryNameEn;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@CountryNameEn", SqlDbType.NVarChar).Value = CountryNameEn;

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            CountryCode = Convert.ToString(reader["CountryCode"]);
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

        public static int CountActiveContractsToOwner(int OwnerID)
        {
            string query =
                @"
                WITH AllContracts AS
                (
                    SELECT
                        rc.PropertyID,
                        rc.ResidentialPropertyID,
                        rc.CommercialPropertyID,
                        rc.ContractStatusID
                    FROM [dbo].[RentalContracts] rc

                    UNION ALL

                    SELECT
                        sc.PropertyID,
                        sc.ResidentialPropertyID,
                        sc.CommercialPropertyID,
                        sc.ContractStatusID
                    FROM [dbo].[SaleContracts] sc
                )

                SELECT COUNT(1)
                FROM AllContracts c

                LEFT JOIN [dbo].[ResidentialPropertyDetails] res
                    ON c.ResidentialPropertyID = res.ResidentialPropertyID

                LEFT JOIN [dbo].[CommercialPropertyDetails] com
                    ON c.CommercialPropertyID = com.CommercialPropertyID

                INNER JOIN [dbo].[Properties] p
                    ON p.PropertyID =
                        COALESCE(
                            c.PropertyID,
                            res.PropertyID,
                            com.PropertyID
                        )

                WHERE p.OwnerID = @OwnerID
                  AND c.ContractStatusID = 1;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@OwnerID", SqlDbType.Int).Value = OwnerID;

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
    }
}
