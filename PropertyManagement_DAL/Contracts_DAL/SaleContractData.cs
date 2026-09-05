using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class SaleContractData
    {
        public static int AddSaleContract(
            int? PropertyID,
            int? CommercialPropertyID,
            int? ResidentialPropertyID,
            int ClientID,
            string BrokerageContractNumber,
            string TransferReferenceNumber,
            DateTime SaleDate,
            decimal SalePrice,
            decimal? DownPayment,
            int PaymentMethodID,
            int ContractStatusID,
            string Notes,
            DateTime CreatedAt,
            int CreatedBy
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[SaleContracts]
                    ([PropertyID], [CommercialPropertyID], [ResidentialPropertyID], [ClientID], [BrokerageContractNumber], [TransferReferenceNumber], [SaleDate], [SalePrice], [DownPayment], [PaymentMethodID], [ContractStatusID], [Notes], [CreatedAt], [CreatedBy])
                VALUES
                    (@PropertyID, @CommercialPropertyID, @ResidentialPropertyID, @ClientID, @BrokerageContractNumber, @TransferReferenceNumber, @SaleDate, @SalePrice, @DownPayment, @PaymentMethodID, @ContractStatusID, @Notes, @CreatedAt, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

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

                SqlParameter brokerageContractNumberParameter = command.Parameters.Add(
                    "@BrokerageContractNumber",
                    SqlDbType.VarChar,
                    50
                );
                brokerageContractNumberParameter.Value =
                    (object)BrokerageContractNumber ?? DBNull.Value;

                SqlParameter transferReferenceNumberParameter = command.Parameters.Add(
                    "@TransferReferenceNumber",
                    SqlDbType.VarChar,
                    50
                );
                transferReferenceNumberParameter.Value =
                    (object)TransferReferenceNumber ?? DBNull.Value;

                SqlParameter saleDateParameter = command.Parameters.Add(
                    "@SaleDate",
                    SqlDbType.Date
                );
                saleDateParameter.Value = SaleDate;

                SqlParameter salePriceParameter = command.Parameters.Add(
                    "@SalePrice",
                    SqlDbType.Decimal
                );
                salePriceParameter.Precision = 18;
                salePriceParameter.Scale = 2;
                salePriceParameter.Value = SalePrice;

                SqlParameter downPaymentParameter = command.Parameters.Add(
                    "@DownPayment",
                    SqlDbType.Decimal
                );
                downPaymentParameter.Precision = 18;
                downPaymentParameter.Scale = 2;
                downPaymentParameter.Value = (object)DownPayment ?? DBNull.Value;

                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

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

                SqlParameter createdAtParameter = command.Parameters.Add(
                    "@CreatedAt",
                    SqlDbType.DateTime2
                );
                createdAtParameter.Value = CreatedAt;

                SqlParameter createdByParameter = command.Parameters.Add(
                    "@CreatedBy",
                    SqlDbType.Int
                );
                createdByParameter.Value = CreatedBy;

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

        public static bool HasBlockingSaleContract(
            int? propertyID,
            int? commercialPropertyID,
            int? residentialPropertyID,
            int? excludedSaleContractID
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
            (
                @ExcludedSaleContractID IS NULL
                OR sc.SaleContractID <> @ExcludedSaleContractID
            )

            AND cs.StatusNameEn NOT IN
            (
                'Expired',
                'Canceled',
                'Cancelled'
            )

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

                command.Parameters.Add("@ExcludedSaleContractID", SqlDbType.Int).Value =
                    (object)excludedSaleContractID ?? DBNull.Value;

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

        public static bool HasConflictingRentalContract(
            int? propertyID,
            int? commercialPropertyID,
            int? residentialPropertyID,
            DateTime saleDate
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
            cs.StatusNameEn NOT IN
            (
                'Completed',
                'Expired',
                'Canceled',
                'Cancelled'
            )

            AND rc.EndDate >= @SaleDate

            AND
            (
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

                command.Parameters.Add("@SaleDate", SqlDbType.Date).Value = saleDate.Date;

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

        public static bool GetSaleContractByID(
            int SaleContractID,
            ref int? PropertyID,
            ref int? CommercialPropertyID,
            ref int? ResidentialPropertyID,
            ref int ClientID,
            ref string BrokerageContractNumber,
            ref string TransferReferenceNumber,
            ref DateTime SaleDate,
            ref decimal SalePrice,
            ref decimal? DownPayment,
            ref int PaymentMethodID,
            ref int ContractStatusID,
            ref string Notes,
            ref DateTime CreatedAt,
            ref DateTime? UpdatedAt,
            ref int CreatedBy
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [SaleContractID], [PropertyID], [CommercialPropertyID], [ResidentialPropertyID], [ClientID], [BrokerageContractNumber], [TransferReferenceNumber], [SaleDate], [SalePrice], [DownPayment], [PaymentMethodID], [ContractStatusID], [Notes], [CreatedAt], [UpdatedAt], [CreatedBy]
                FROM [dbo].[SaleContracts]
                WHERE [SaleContractID] = @SaleContractID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter saleContractIDParameter = command.Parameters.Add(
                    "@SaleContractID",
                    SqlDbType.Int
                );
                saleContractIDParameter.Value = SaleContractID;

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
                            BrokerageContractNumber =
                                reader["BrokerageContractNumber"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["BrokerageContractNumber"]);
                            TransferReferenceNumber =
                                reader["TransferReferenceNumber"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["TransferReferenceNumber"]);
                            SaleDate = Convert.ToDateTime(reader["SaleDate"]);
                            SalePrice = Convert.ToDecimal(reader["SalePrice"]);
                            DownPayment =
                                reader["DownPayment"] == DBNull.Value
                                    ? (decimal?)null
                                    : Convert.ToDecimal(reader["DownPayment"]);
                            PaymentMethodID = Convert.ToInt32(reader["PaymentMethodID"]);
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

        public static DataTable GetAllSaleContracts()
        {
            DataTable dataTable = new DataTable();

            string query =
                @"
        SELECT
            sc.SaleContractID,
            sc.BrokerageContractNumber,
            sc.TransferReferenceNumber,

            sc.ClientID,

            LTRIM(RTRIM(
                CONCAT(
                    c.FirstName,
                    ' ',
                    ISNULL(c.MiddleName + ' ', ''),
                    c.LastName
                )
            )) AS ClientName,

            CASE
                WHEN sc.PropertyID IS NOT NULL
                    THEN 'Complete Property'

                WHEN sc.ResidentialPropertyID IS NOT NULL
                    THEN 'Residential'

                WHEN sc.CommercialPropertyID IS NOT NULL
                    THEN 'Commercial'

                ELSE 'Unknown'
            END AS PropertyType,

            CASE
                WHEN sc.PropertyID IS NOT NULL
                    THEN CONCAT(
                        '#',
                        p.PropertyID,
                        ' - ',
                        ISNULL(p.Title, 'Property')
                    )

                WHEN sc.ResidentialPropertyID IS NOT NULL
                    THEN CONCAT(
                        'Residential #',
                        sc.ResidentialPropertyID,
                        ' - ',
                        ISNULL(p.Title, 'Property')
                    )

                WHEN sc.CommercialPropertyID IS NOT NULL
                    THEN CONCAT(
                        'Commercial #',
                        sc.CommercialPropertyID,
                        ' - ',
                        ISNULL(p.Title, 'Property')
                    )

                ELSE 'Unknown'
            END AS PropertyReference,

            sc.SaleDate,
            sc.SalePrice,
            sc.DownPayment,

            sc.PaymentMethodID,
            pm.PaymentMethodNameEn,

            sc.ContractStatusID,
            cs.StatusNameEn,

            sc.CreatedAt,
            sc.UpdatedAt

        FROM SaleContracts sc

        INNER JOIN Clients c
            ON sc.ClientID = c.ClientID

        INNER JOIN PaymentMethods pm
            ON sc.PaymentMethodID = pm.PaymentMethodID

        INNER JOIN ContractStatuses cs
            ON sc.ContractStatusID = cs.ContractStatusID

        LEFT JOIN ResidentialPropertyDetails rp
            ON sc.ResidentialPropertyID =
               rp.ResidentialPropertyID

        LEFT JOIN CommercialPropertyDetails cp
            ON sc.CommercialPropertyID =
               cp.CommercialPropertyID

        LEFT JOIN Properties p
            ON p.PropertyID =
                COALESCE(
                    sc.PropertyID,
                    rp.PropertyID,
                    cp.PropertyID
                )

        ORDER BY sc.SaleContractID DESC;";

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

        public static DataTable GetSaleContractDisplayInfo(int saleContractID)
        {
            DataTable dataTable = new DataTable();

            string query =
                @"
        SELECT
            sc.SaleContractID,

            sc.BrokerageContractNumber,
            sc.TransferReferenceNumber,

            sc.SaleDate,
            sc.SalePrice,
            sc.DownPayment,

            sc.Notes,

            sc.CreatedAt,
            sc.UpdatedAt,

            sc.ContractStatusID,
            cs.StatusNameEn,

            sc.PaymentMethodID,
            pm.PaymentMethodNameEn,

            sc.ClientID,

            LTRIM(RTRIM(
                CONCAT(
                    c.FirstName,
                    ' ',
                    ISNULL(c.MiddleName + ' ', ''),
                    c.LastName
                )
            )) AS ClientName,

            p.PropertyID,

            CASE
                WHEN sc.PropertyID IS NOT NULL
                    THEN 'Complete Property'

                WHEN sc.ResidentialPropertyID IS NOT NULL
                    THEN 'Residential Unit'

                WHEN sc.CommercialPropertyID IS NOT NULL
                    THEN 'Commercial Unit'

                ELSE 'Unknown'
            END AS PropertyType,

            CASE
                WHEN sc.PropertyID IS NOT NULL
                    THEN CONCAT(
                        '#',
                        p.PropertyID,
                        ' - ',
                        ISNULL(p.Title, 'Property')
                    )

                WHEN sc.ResidentialPropertyID IS NOT NULL
                    THEN CONCAT(
                        '#',
                        p.PropertyID,
                        ' / Residential #',
                        sc.ResidentialPropertyID
                    )

                WHEN sc.CommercialPropertyID IS NOT NULL
                    THEN CONCAT(
                        '#',
                        p.PropertyID,
                        ' / Commercial #',
                        sc.CommercialPropertyID
                    )

                ELSE 'Unknown'
            END AS PropertyReference,

            o.OwnerID,

            LTRIM(RTRIM(
                CONCAT(
                    o.FirstName,
                    ' ',
                    ISNULL(o.MiddleName + ' ', ''),
                    o.LastName
                )
            )) AS OwnerName

        FROM SaleContracts sc

        INNER JOIN Clients c
            ON sc.ClientID = c.ClientID

        INNER JOIN PaymentMethods pm
            ON sc.PaymentMethodID = pm.PaymentMethodID

        INNER JOIN ContractStatuses cs
            ON sc.ContractStatusID = cs.ContractStatusID

        LEFT JOIN ResidentialPropertyDetails rp
            ON sc.ResidentialPropertyID =
               rp.ResidentialPropertyID

        LEFT JOIN CommercialPropertyDetails cp
            ON sc.CommercialPropertyID =
               cp.CommercialPropertyID

        LEFT JOIN Properties p
            ON p.PropertyID =
                COALESCE(
                    sc.PropertyID,
                    rp.PropertyID,
                    cp.PropertyID
                )

        LEFT JOIN Owners o
            ON p.OwnerID = o.OwnerID

        WHERE sc.SaleContractID =
              @SaleContractID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@SaleContractID", SqlDbType.Int).Value = saleContractID;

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

        public static bool UpdateSaleContract(
            int? PropertyID,
            int? CommercialPropertyID,
            int? ResidentialPropertyID,
            int ClientID,
            string BrokerageContractNumber,
            string TransferReferenceNumber,
            DateTime SaleDate,
            decimal SalePrice,
            decimal? DownPayment,
            int PaymentMethodID,
            int ContractStatusID,
            string Notes,
            DateTime? UpdatedAt,
            int SaleContractID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[SaleContracts]
                SET [PropertyID] = @PropertyID,
                    [CommercialPropertyID] = @CommercialPropertyID,
                    [ResidentialPropertyID] = @ResidentialPropertyID,
                    [ClientID] = @ClientID,
                    [BrokerageContractNumber] = @BrokerageContractNumber,
                    [TransferReferenceNumber] = @TransferReferenceNumber,
                    [SaleDate] = @SaleDate,
                    [SalePrice] = @SalePrice,
                    [DownPayment] = @DownPayment,
                    [PaymentMethodID] = @PaymentMethodID,
                    [ContractStatusID] = @ContractStatusID,
                    [Notes] = @Notes,
                    [UpdatedAt] = @UpdatedAt
                WHERE [SaleContractID] = @SaleContractID;";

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

                SqlParameter brokerageContractNumberParameter = command.Parameters.Add(
                    "@BrokerageContractNumber",
                    SqlDbType.VarChar,
                    50
                );
                brokerageContractNumberParameter.Value =
                    (object)BrokerageContractNumber ?? DBNull.Value;

                SqlParameter transferReferenceNumberParameter = command.Parameters.Add(
                    "@TransferReferenceNumber",
                    SqlDbType.VarChar,
                    50
                );
                transferReferenceNumberParameter.Value =
                    (object)TransferReferenceNumber ?? DBNull.Value;

                SqlParameter saleDateParameter = command.Parameters.Add(
                    "@SaleDate",
                    SqlDbType.Date
                );
                saleDateParameter.Value = SaleDate;

                SqlParameter salePriceParameter = command.Parameters.Add(
                    "@SalePrice",
                    SqlDbType.Decimal
                );
                salePriceParameter.Precision = 18;
                salePriceParameter.Scale = 2;
                salePriceParameter.Value = SalePrice;

                SqlParameter downPaymentParameter = command.Parameters.Add(
                    "@DownPayment",
                    SqlDbType.Decimal
                );
                downPaymentParameter.Precision = 18;
                downPaymentParameter.Scale = 2;
                downPaymentParameter.Value = (object)DownPayment ?? DBNull.Value;

                SqlParameter paymentMethodIDParameter = command.Parameters.Add(
                    "@PaymentMethodID",
                    SqlDbType.Int
                );
                paymentMethodIDParameter.Value = PaymentMethodID;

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

                SqlParameter saleContractIDParameter = command.Parameters.Add(
                    "@SaleContractID",
                    SqlDbType.Int
                );
                saleContractIDParameter.Value = SaleContractID;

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

        public static bool DeleteSaleContract(int SaleContractID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[SaleContracts]
                WHERE [SaleContractID] = @SaleContractID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter saleContractIDParameter = command.Parameters.Add(
                    "@SaleContractID",
                    SqlDbType.Int
                );
                saleContractIDParameter.Value = SaleContractID;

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

        public static bool IsSaleContractExists(int SaleContractID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[SaleContracts]
                WHERE [SaleContractID] = @SaleContractID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter saleContractIDParameter = command.Parameters.Add(
                    "@SaleContractID",
                    SqlDbType.Int
                );
                saleContractIDParameter.Value = SaleContractID;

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
