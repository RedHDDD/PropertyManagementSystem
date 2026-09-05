using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class RentalContractData
    {
        public static int AddRentalContract(
            int? PropertyID,
            int? CommercialPropertyID,
            int? ResidentialPropertyID,
            int ClientID,
            string EjarContractNumber,
            DateTime StartDate,
            DateTime EndDate,
            decimal RentAmount,
            byte InstallmentsCount,
            decimal? SecurityDeposit,
            int ContractStatusID,
            string Notes,
            DateTime CreatedAt,
            int CreatedBy,
            DateTime[] InstallmentDueDates,
            decimal[] InstallmentAmounts
        )
        {
            if (
                InstallmentDueDates == null
                || InstallmentAmounts == null
                || InstallmentDueDates.Length != InstallmentsCount
                || InstallmentAmounts.Length != InstallmentsCount
            )
            {
                return -1;
            }

            string contractQuery =
                @"
        INSERT INTO [dbo].[RentalContracts]
        (
            [PropertyID],
            [CommercialPropertyID],
            [ResidentialPropertyID],
            [ClientID],
            [EjarContractNumber],
            [StartDate],
            [EndDate],
            [RentAmount],
            [InstallmentsCount],
            [SecurityDeposit],
            [ContractStatusID],
            [Notes],
            [CreatedAt],
            [CreatedBy]
        )
        VALUES
        (
            @PropertyID,
            @CommercialPropertyID,
            @ResidentialPropertyID,
            @ClientID,
            @EjarContractNumber,
            @StartDate,
            @EndDate,
            @RentAmount,
            @InstallmentsCount,
            @SecurityDeposit,
            @ContractStatusID,
            @Notes,
            @CreatedAt,
            @CreatedBy
        );

        SELECT CAST(SCOPE_IDENTITY() AS int);";

            string installmentQuery =
                @"
        INSERT INTO [dbo].[RentalInstallments]
        (
            [RentalContractID],
            [InstallmentNumber],
            [DueDate],
            [Amount]
        )
        VALUES
        (
            @RentalContractID,
            @InstallmentNumber,
            @DueDate,
            @Amount
        );";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            {
                try
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int newRentalContractID;

                            using (
                                SqlCommand command = new SqlCommand(
                                    contractQuery,
                                    connection,
                                    transaction
                                )
                            )
                            {
                                command.Parameters.Add("@PropertyID", SqlDbType.Int).Value =
                                    (object)PropertyID ?? DBNull.Value;

                                command
                                    .Parameters.Add("@CommercialPropertyID", SqlDbType.Int)
                                    .Value = (object)CommercialPropertyID ?? DBNull.Value;

                                command
                                    .Parameters.Add("@ResidentialPropertyID", SqlDbType.Int)
                                    .Value = (object)ResidentialPropertyID ?? DBNull.Value;

                                command.Parameters.Add("@ClientID", SqlDbType.Int).Value = ClientID;

                                command
                                    .Parameters.Add("@EjarContractNumber", SqlDbType.VarChar, 50)
                                    .Value = (object)EjarContractNumber ?? DBNull.Value;

                                command.Parameters.Add("@StartDate", SqlDbType.Date).Value =
                                    StartDate.Date;

                                command.Parameters.Add("@EndDate", SqlDbType.Date).Value =
                                    EndDate.Date;

                                SqlParameter rentAmountParameter = command.Parameters.Add(
                                    "@RentAmount",
                                    SqlDbType.Decimal
                                );

                                rentAmountParameter.Precision = 18;
                                rentAmountParameter.Scale = 2;
                                rentAmountParameter.Value = RentAmount;

                                command
                                    .Parameters.Add("@InstallmentsCount", SqlDbType.TinyInt)
                                    .Value = InstallmentsCount;

                                SqlParameter securityDepositParameter = command.Parameters.Add(
                                    "@SecurityDeposit",
                                    SqlDbType.Decimal
                                );

                                securityDepositParameter.Precision = 18;
                                securityDepositParameter.Scale = 2;
                                securityDepositParameter.Value =
                                    (object)SecurityDeposit ?? DBNull.Value;

                                command.Parameters.Add("@ContractStatusID", SqlDbType.Int).Value =
                                    ContractStatusID;

                                command.Parameters.Add("@Notes", SqlDbType.NVarChar, -1).Value =
                                    (object)Notes ?? DBNull.Value;

                                command.Parameters.Add("@CreatedAt", SqlDbType.DateTime2).Value =
                                    CreatedAt;

                                command.Parameters.Add("@CreatedBy", SqlDbType.Int).Value =
                                    CreatedBy;

                                object result = command.ExecuteScalar();

                                if (result == null || result == DBNull.Value)
                                {
                                    throw new InvalidOperationException(
                                        "Rental contract could not be created."
                                    );
                                }

                                newRentalContractID = Convert.ToInt32(result);
                            }

                            // =========================
                            // Installments
                            // =========================

                            for (int i = 0; i < InstallmentDueDates.Length; i++)
                            {
                                using (
                                    SqlCommand installmentCommand = new SqlCommand(
                                        installmentQuery,
                                        connection,
                                        transaction
                                    )
                                )
                                {
                                    installmentCommand
                                        .Parameters.Add("@RentalContractID", SqlDbType.Int)
                                        .Value = newRentalContractID;

                                    installmentCommand
                                        .Parameters.Add("@InstallmentNumber", SqlDbType.TinyInt)
                                        .Value = (byte)(i + 1);

                                    installmentCommand
                                        .Parameters.Add("@DueDate", SqlDbType.Date)
                                        .Value = InstallmentDueDates[i].Date;

                                    SqlParameter amountParameter =
                                        installmentCommand.Parameters.Add(
                                            "@Amount",
                                            SqlDbType.Decimal
                                        );

                                    amountParameter.Precision = 18;
                                    amountParameter.Scale = 2;
                                    amountParameter.Value = InstallmentAmounts[i];

                                    installmentCommand.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();

                            return newRentalContractID;
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch { }

                            Logs.LogException(ex);

                            return -1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);

                    return -1;
                }
            }
        }

        public static bool HasOverlappingRentalContract(
            int? propertyID,
            int? commercialPropertyID,
            int? residentialPropertyID,
            DateTime startDate,
            DateTime endDate,
            int? excludedRentalContractID
        )
        {
            string query =
                @"
        SELECT TOP (1) 1
        FROM RentalContracts rc

        INNER JOIN ContractStatuses cs
            ON rc.ContractStatusID = cs.ContractStatusID

        LEFT JOIN ResidentialPropertyDetails existingResidential
            ON rc.ResidentialPropertyID =
               existingResidential.ResidentialPropertyID

        LEFT JOIN CommercialPropertyDetails existingCommercial
            ON rc.CommercialPropertyID =
               existingCommercial.CommercialPropertyID

        WHERE
            (
                @ExcludedRentalContractID IS NULL
                OR rc.RentalContractID <> @ExcludedRentalContractID
            )

            AND cs.StatusNameEn NOT IN
            (
                'Completed',
                'Expired',
                'Canceled',
                'Cancelled'
            )

            AND rc.StartDate <= @EndDate
            AND rc.EndDate >= @StartDate

            AND
            (
                -- Complete Property selected
                (
                    @PropertyID IS NOT NULL
                    AND
                    (
                        rc.PropertyID = @PropertyID
                        OR existingResidential.PropertyID = @PropertyID
                        OR existingCommercial.PropertyID = @PropertyID
                    )
                )

                OR

                -- Residential Unit selected
                (
                    @ResidentialPropertyID IS NOT NULL
                    AND
                    (
                        rc.ResidentialPropertyID = @ResidentialPropertyID

                        OR rc.PropertyID =
                        (
                            SELECT PropertyID
                            FROM ResidentialPropertyDetails
                            WHERE ResidentialPropertyID =
                                  @ResidentialPropertyID
                        )
                    )
                )

                OR

                -- Commercial Unit selected
                (
                    @CommercialPropertyID IS NOT NULL
                    AND
                    (
                        rc.CommercialPropertyID = @CommercialPropertyID

                        OR rc.PropertyID =
                        (
                            SELECT PropertyID
                            FROM CommercialPropertyDetails
                            WHERE CommercialPropertyID =
                                  @CommercialPropertyID
                        )
                    )
                )
            );";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@PropertyID", SqlDbType.Int).Value =
                    (object)propertyID ?? DBNull.Value;

                command.Parameters.Add("@CommercialPropertyID", SqlDbType.Int).Value =
                    (object)commercialPropertyID ?? DBNull.Value;

                command.Parameters.Add("@ResidentialPropertyID", SqlDbType.Int).Value =
                    (object)residentialPropertyID ?? DBNull.Value;

                command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Date;

                command.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate.Date;

                command.Parameters.Add("@ExcludedRentalContractID", SqlDbType.Int).Value =
                    (object)excludedRentalContractID ?? DBNull.Value;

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

        public static bool HasConflictingSaleContract(
            int? propertyID,
            int? commercialPropertyID,
            int? residentialPropertyID,
            DateTime rentalEndDate
        )
        {
            string query =
                @"
        SELECT TOP (1) 1
        FROM SaleContracts sc

        INNER JOIN ContractStatuses cs
            ON sc.ContractStatusID = cs.ContractStatusID

        LEFT JOIN ResidentialPropertyDetails existingResidential
            ON sc.ResidentialPropertyID =
               existingResidential.ResidentialPropertyID

        LEFT JOIN CommercialPropertyDetails existingCommercial
            ON sc.CommercialPropertyID =
               existingCommercial.CommercialPropertyID

        WHERE
            cs.StatusNameEn NOT IN
            (
                'Expired',
                'Canceled',
                'Cancelled'
            )

            AND sc.SaleDate <= @RentalEndDate

            AND
            (
                (
                    @PropertyID IS NOT NULL
                    AND
                    (
                        sc.PropertyID = @PropertyID
                        OR existingResidential.PropertyID = @PropertyID
                        OR existingCommercial.PropertyID = @PropertyID
                    )
                )

                OR

                (
                    @ResidentialPropertyID IS NOT NULL
                    AND
                    (
                        sc.ResidentialPropertyID = @ResidentialPropertyID

                        OR sc.PropertyID =
                        (
                            SELECT PropertyID
                            FROM ResidentialPropertyDetails
                            WHERE ResidentialPropertyID =
                                  @ResidentialPropertyID
                        )
                    )
                )

                OR

                (
                    @CommercialPropertyID IS NOT NULL
                    AND
                    (
                        sc.CommercialPropertyID = @CommercialPropertyID

                        OR sc.PropertyID =
                        (
                            SELECT PropertyID
                            FROM CommercialPropertyDetails
                            WHERE CommercialPropertyID =
                                  @CommercialPropertyID
                        )
                    )
                )
            );";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@PropertyID", SqlDbType.Int).Value =
                    (object)propertyID ?? DBNull.Value;

                command.Parameters.Add("@CommercialPropertyID", SqlDbType.Int).Value =
                    (object)commercialPropertyID ?? DBNull.Value;

                command.Parameters.Add("@ResidentialPropertyID", SqlDbType.Int).Value =
                    (object)residentialPropertyID ?? DBNull.Value;

                command.Parameters.Add("@RentalEndDate", SqlDbType.Date).Value = rentalEndDate.Date;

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

        public static bool GetRentalContractByID(
            int RentalContractID,
            ref int? PropertyID,
            ref int? CommercialPropertyID,
            ref int? ResidentialPropertyID,
            ref int ClientID,
            ref string EjarContractNumber,
            ref DateTime StartDate,
            ref DateTime EndDate,
            ref decimal RentAmount,
            ref byte InstallmentsCount,
            ref decimal? SecurityDeposit,
            ref int ContractStatusID,
            ref string Notes,
            ref DateTime CreatedAt,
            ref DateTime? UpdatedAt,
            ref int CreatedBy
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [RentalContractID], [PropertyID], [CommercialPropertyID], [ResidentialPropertyID], [ClientID], [EjarContractNumber], [StartDate], [EndDate], [RentAmount], [InstallmentsCount], [SecurityDeposit], [ContractStatusID], [Notes], [CreatedAt], [UpdatedAt], [CreatedBy]
                FROM [dbo].[RentalContracts]
                WHERE [RentalContractID] = @RentalContractID;";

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

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            PropertyID =
                                reader["PropertyID"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["PropertyID"]);
                            CommercialPropertyID =
                                reader["CommercialPropertyID"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["CommercialPropertyID"]);
                            ResidentialPropertyID =
                                reader["ResidentialPropertyID"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["ResidentialPropertyID"]);
                            ClientID = Convert.ToInt32(reader["ClientID"]);
                            EjarContractNumber =
                                reader["EjarContractNumber"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["EjarContractNumber"]);
                            StartDate = Convert.ToDateTime(reader["StartDate"]);
                            EndDate = Convert.ToDateTime(reader["EndDate"]);
                            RentAmount = Convert.ToDecimal(reader["RentAmount"]);
                            InstallmentsCount = Convert.ToByte(reader["InstallmentsCount"]);
                            SecurityDeposit =
                                reader["SecurityDeposit"] == DBNull.Value
                                    ? (decimal?)null
                                    : Convert.ToDecimal(reader["SecurityDeposit"]);
                            ContractStatusID = Convert.ToInt32(reader["ContractStatusID"]);
                            Notes =
                                reader["Notes"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Notes"]);
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                            UpdatedAt =
                                reader["UpdatedAt"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["UpdatedAt"]);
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

        public static DataTable GetAllRentalContracts()
        {
            DataTable dataTable = new DataTable();

            string query =
                @"
SELECT
    rc.RentalContractID,
    rc.EjarContractNumber,

    rc.ClientID,

    LTRIM(RTRIM(
        CONCAT(
            c.FirstName,
            ' ',
            ISNULL(c.MiddleName + ' ', ''),
            c.LastName
        )
    )) AS ClientName,

    rc.PropertyID,
    rc.ResidentialPropertyID,
    rc.CommercialPropertyID,

    CASE
        WHEN rc.PropertyID IS NOT NULL
            THEN 'Complete Property'

        WHEN rc.ResidentialPropertyID IS NOT NULL
            THEN 'Residential'

        WHEN rc.CommercialPropertyID IS NOT NULL
            THEN 'Commercial'

        ELSE 'Unknown'
    END AS PropertyType,

    CASE
        WHEN rc.PropertyID IS NOT NULL
            THEN CONCAT(
                'Property #',
                rc.PropertyID,
                ' - ',
                ISNULL(p.Title, 'Untitled')
            )

        WHEN rc.ResidentialPropertyID IS NOT NULL
            THEN CONCAT(
                'Residential #',
                rc.ResidentialPropertyID,
                ' - ',
                ISNULL(rpd.Title, 'Untitled')
            )

        WHEN rc.CommercialPropertyID IS NOT NULL
            THEN CONCAT(
                'Commercial #',
                rc.CommercialPropertyID,
                ' - ',
                ISNULL(cpd.Title, 'Untitled')
            )

        ELSE 'Unknown'
    END AS PropertyReference,

    rc.StartDate,
    rc.EndDate,
    rc.RentAmount,
    rc.InstallmentsCount,
    rc.SecurityDeposit,

    rc.ContractStatusID,
    cs.StatusNameEn,

    rc.CreatedAt,
    creator.Username AS CreatedBy

FROM RentalContracts rc

INNER JOIN Clients c
    ON rc.ClientID = c.ClientID

INNER JOIN ContractStatuses cs
    ON rc.ContractStatusID = cs.ContractStatusID

LEFT JOIN Properties p
    ON rc.PropertyID = p.PropertyID

LEFT JOIN ResidentialPropertyDetails rpd
    ON rc.ResidentialPropertyID = rpd.ResidentialPropertyID

LEFT JOIN CommercialPropertyDetails cpd
    ON rc.CommercialPropertyID = cpd.CommercialPropertyID

LEFT JOIN Users creator
    ON rc.CreatedBy = creator.UserID

ORDER BY rc.RentalContractID DESC;";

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

        public static bool UpdateRentalContract(
            int? PropertyID,
            int? CommercialPropertyID,
            int? ResidentialPropertyID,
            int ClientID,
            string EjarContractNumber,
            DateTime StartDate,
            DateTime EndDate,
            decimal RentAmount,
            byte InstallmentsCount,
            decimal? SecurityDeposit,
            int ContractStatusID,
            string Notes,
            DateTime? UpdatedAt,
            int RentalContractID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[RentalContracts]
                SET [PropertyID] = @PropertyID,
                    [CommercialPropertyID] = @CommercialPropertyID,
                    [ResidentialPropertyID] = @ResidentialPropertyID,
                    [ClientID] = @ClientID,
                    [EjarContractNumber] = @EjarContractNumber,
                    [StartDate] = @StartDate,
                    [EndDate] = @EndDate,
                    [RentAmount] = @RentAmount,
                    [InstallmentsCount] = @InstallmentsCount,
                    [SecurityDeposit] = @SecurityDeposit,
                    [ContractStatusID] = @ContractStatusID,
                    [Notes] = @Notes,
                    [UpdatedAt] = @UpdatedAt
                WHERE [RentalContractID] = @RentalContractID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter propertyIDParameter = command.Parameters.Add(
                    "@PropertyID",
                    SqlDbType.Int
                );
                propertyIDParameter.Value = (object)PropertyID ?? DBNull.Value;

                SqlParameter commercialPropertyIDParameter = command.Parameters.Add(
                    "@CommercialPropertyID",
                    SqlDbType.Int
                );
                commercialPropertyIDParameter.Value = (object)CommercialPropertyID ?? DBNull.Value;

                SqlParameter residentialPropertyIDParameter = command.Parameters.Add(
                    "@ResidentialPropertyID",
                    SqlDbType.Int
                );
                residentialPropertyIDParameter.Value =
                    (object)ResidentialPropertyID ?? DBNull.Value;

                SqlParameter clientIDParameter = command.Parameters.Add("@ClientID", SqlDbType.Int);
                clientIDParameter.Value = ClientID;

                SqlParameter ejarContractNumberParameter = command.Parameters.Add(
                    "@EjarContractNumber",
                    SqlDbType.VarChar,
                    50
                );
                ejarContractNumberParameter.Value = (object)EjarContractNumber ?? DBNull.Value;

                SqlParameter startDateParameter = command.Parameters.Add(
                    "@StartDate",
                    SqlDbType.Date
                );
                startDateParameter.Value = StartDate;

                SqlParameter endDateParameter = command.Parameters.Add("@EndDate", SqlDbType.Date);
                endDateParameter.Value = EndDate;

                SqlParameter rentAmountParameter = command.Parameters.Add(
                    "@RentAmount",
                    SqlDbType.Decimal
                );
                rentAmountParameter.Precision = 18;
                rentAmountParameter.Scale = 2;
                rentAmountParameter.Value = RentAmount;

                SqlParameter installmentsCountParameter = command.Parameters.Add(
                    "@InstallmentsCount",
                    SqlDbType.TinyInt
                );
                installmentsCountParameter.Value = InstallmentsCount;

                SqlParameter securityDepositParameter = command.Parameters.Add(
                    "@SecurityDeposit",
                    SqlDbType.Decimal
                );
                securityDepositParameter.Precision = 18;
                securityDepositParameter.Scale = 2;
                securityDepositParameter.Value = (object)SecurityDeposit ?? DBNull.Value;

                SqlParameter contractStatusIDParameter = command.Parameters.Add(
                    "@ContractStatusID",
                    SqlDbType.Int
                );
                contractStatusIDParameter.Value = ContractStatusID;

                SqlParameter notesParameter = command.Parameters.Add(
                    "@Notes",
                    SqlDbType.NVarChar,
                    -1
                );
                notesParameter.Value = (object)Notes ?? DBNull.Value;

                SqlParameter updatedAtParameter = command.Parameters.Add(
                    "@UpdatedAt",
                    SqlDbType.DateTime2
                );
                updatedAtParameter.Value = (object)UpdatedAt ?? DBNull.Value;

                SqlParameter rentalContractIDParameter = command.Parameters.Add(
                    "@RentalContractID",
                    SqlDbType.Int
                );
                rentalContractIDParameter.Value = RentalContractID;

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

        public static bool DeleteRentalContract(int RentalContractID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[RentalContracts]
                WHERE [RentalContractID] = @RentalContractID;";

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

        public static bool IsRentalContractExists(int RentalContractID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[RentalContracts]
                WHERE [RentalContractID] = @RentalContractID;";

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

        public static DataTable GetRentalContractDisplayInfo(int rentalContractID)
        {
            DataTable table = new DataTable();

            string query =
                @"
        SELECT
            rc.RentalContractID,
            rc.RentAmount,
            rc.SecurityDeposit,
            rc.CreatedAt,
            rc.ContractStatusID,
            cs.StatusNameEn,

            LTRIM(RTRIM(
                CONCAT(
                    c.FirstName,
                    ' ',
                    ISNULL(c.MiddleName + ' ', ''),
                    c.LastName
                )
            )) AS ClientName,

            COALESCE(SUM(p.Amount), 0) AS TotalPaid

        FROM RentalContracts rc

        INNER JOIN Clients c
            ON rc.ClientID = c.ClientID

        INNER JOIN ContractStatuses cs
            ON rc.ContractStatusID = cs.ContractStatusID

        LEFT JOIN RentalInstallments ri
            ON rc.RentalContractID = ri.RentalContractID

        LEFT JOIN Payments p
            ON ri.InstallmentID = p.InstallmentID

        WHERE rc.RentalContractID = @RentalContractID

        GROUP BY
            rc.RentalContractID,
            rc.RentAmount,
            rc.SecurityDeposit,
            rc.CreatedAt,
            rc.ContractStatusID,
            cs.StatusNameEn,
            c.FirstName,
            c.MiddleName,
            c.LastName;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@RentalContractID", SqlDbType.Int).Value = rentalContractID;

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

        public static DataTable GetInstallmentsByRentalContract(int rentalContractID)
        {
            DataTable table = new DataTable();

            string query =
                @"
        SELECT
            ri.InstallmentID,
            ri.InstallmentNumber,
            ri.DueDate,
            ri.Amount,

            COALESCE(SUM(p.Amount), 0) AS Paid,

            CASE
                WHEN COALESCE(SUM(p.Amount), 0) >= ri.Amount
                    THEN 0
                ELSE ri.Amount - COALESCE(SUM(p.Amount), 0)
            END AS Remaining

        FROM RentalInstallments ri

        LEFT JOIN Payments p
            ON ri.InstallmentID = p.InstallmentID

        WHERE ri.RentalContractID = @RentalContractID

        GROUP BY
            ri.InstallmentID,
            ri.InstallmentNumber,
            ri.DueDate,
            ri.Amount

        ORDER BY ri.InstallmentNumber;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@RentalContractID", SqlDbType.Int).Value = rentalContractID;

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

        public static DataTable GetPaymentsByInstallment(int installmentID)
        {
            DataTable table = new DataTable();

            string query =
                @"
        SELECT
            p.PaymentID,
            p.Amount,
            p.PaymentDate,
            pm.PaymentMethodNameEn AS PaymentMethod

        FROM Payments p

        INNER JOIN PaymentMethods pm
            ON p.PaymentMethodID = pm.PaymentMethodID

        WHERE p.InstallmentID = @InstallmentID

        ORDER BY p.PaymentDate DESC;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@InstallmentID", SqlDbType.Int).Value = installmentID;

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
