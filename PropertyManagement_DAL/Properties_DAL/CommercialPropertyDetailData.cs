using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class CommercialPropertyDetailData
    {
        public static int AddCommercialPropertyDetail(
            int PropertyID,
            string Title,
            string Description,
            byte? OpeningsCount,
            byte? FloorNumber,
            decimal? CeilingHeightMeters,
            decimal? AreaSquareMeters,
            int? AirConditionTypeID,
            DateTime? LastUpdateAt,
            int CreatedBy,
            bool IsActive,
            DateTime CreatedAt
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[CommercialPropertyDetails]
                    ([PropertyID], [Title], [Description], [OpeningsCount], [FloorNumber], [CeilingHeightMeters], [AreaSquareMeters], [AirConditionTypeID], [LastUpdateAt], [CreatedBy], [IsActive], [CreatedAt])
                VALUES
                    (@PropertyID, @Title, @Description, @OpeningsCount, @FloorNumber, @CeilingHeightMeters, @AreaSquareMeters, @AirConditionTypeID, @LastUpdateAt, @CreatedBy, @IsActive, @CreatedAt);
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
                propertyIDParameter.Value = PropertyID;

                SqlParameter titleParameter = command.Parameters.Add(
                    "@Title",
                    SqlDbType.NVarChar,
                    50
                );
                titleParameter.Value = (object)Title ?? DBNull.Value;

                SqlParameter descriptionParameter = command.Parameters.Add(
                    "@Description",
                    SqlDbType.NVarChar,
                    -1
                );
                descriptionParameter.Value = (object)Description ?? DBNull.Value;

                SqlParameter openingsCountParameter = command.Parameters.Add(
                    "@OpeningsCount",
                    SqlDbType.TinyInt
                );
                openingsCountParameter.Value = (object)OpeningsCount ?? DBNull.Value;

                SqlParameter floorNumberParameter = command.Parameters.Add(
                    "@FloorNumber",
                    SqlDbType.TinyInt
                );
                floorNumberParameter.Value = (object)FloorNumber ?? DBNull.Value;

                SqlParameter ceilingHeightMetersParameter = command.Parameters.Add(
                    "@CeilingHeightMeters",
                    SqlDbType.Decimal
                );
                ceilingHeightMetersParameter.Precision = 6;
                ceilingHeightMetersParameter.Scale = 2;
                ceilingHeightMetersParameter.Value = (object)CeilingHeightMeters ?? DBNull.Value;

                SqlParameter areaSquareMetersParameter = command.Parameters.Add(
                    "@AreaSquareMeters",
                    SqlDbType.Decimal
                );
                areaSquareMetersParameter.Precision = 10;
                areaSquareMetersParameter.Scale = 2;
                areaSquareMetersParameter.Value = (object)AreaSquareMeters ?? DBNull.Value;

                SqlParameter airConditionTypeIDParameter = command.Parameters.Add(
                    "@AirConditionTypeID",
                    SqlDbType.Int
                );
                airConditionTypeIDParameter.Value = (object)AirConditionTypeID ?? DBNull.Value;

                SqlParameter lastUpdateAtParameter = command.Parameters.Add(
                    "@LastUpdateAt",
                    SqlDbType.DateTime2
                );
                lastUpdateAtParameter.Value = (object)LastUpdateAt ?? DBNull.Value;

                SqlParameter createdByParameter = command.Parameters.Add(
                    "@CreatedBy",
                    SqlDbType.Int
                );
                createdByParameter.Value = CreatedBy;

                SqlParameter isActiveParameter = command.Parameters.Add("@IsActive", SqlDbType.Bit);
                isActiveParameter.Value = IsActive;

                SqlParameter createdAtParameter = command.Parameters.Add(
                    "@CreatedAt",
                    SqlDbType.DateTime2
                );
                createdAtParameter.Value = CreatedAt;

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

        public static bool GetCommercialPropertyDetailByID(
            int CommercialPropertyID,
            ref int PropertyID,
            ref string Title,
            ref string Description,
            ref byte? OpeningsCount,
            ref byte? FloorNumber,
            ref decimal? CeilingHeightMeters,
            ref decimal? AreaSquareMeters,
            ref int? AirConditionTypeID,
            ref DateTime? LastUpdateAt,
            ref int CreatedBy,
            ref bool IsActive,
            ref DateTime CreatedAt
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [CommercialPropertyID], [PropertyID], [Title], [Description], [OpeningsCount], [FloorNumber], [CeilingHeightMeters], [AreaSquareMeters], [AirConditionTypeID], [LastUpdateAt], [CreatedBy], [IsActive], [CreatedAt]
                FROM [dbo].[CommercialPropertyDetails]
                WHERE [CommercialPropertyID] = @CommercialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter commercialPropertyIDParameter = command.Parameters.Add(
                    "@CommercialPropertyID",
                    SqlDbType.Int
                );
                commercialPropertyIDParameter.Value = CommercialPropertyID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            PropertyID = Convert.ToInt32(reader["PropertyID"]);
                            Title =
                                reader["Title"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Title"]);
                            Description =
                                reader["Description"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Description"]);
                            OpeningsCount =
                                reader["OpeningsCount"] == DBNull.Value
                                    ? (byte?)null
                                    : Convert.ToByte(reader["OpeningsCount"]);
                            FloorNumber =
                                reader["FloorNumber"] == DBNull.Value
                                    ? (byte?)null
                                    : Convert.ToByte(reader["FloorNumber"]);
                            CeilingHeightMeters =
                                reader["CeilingHeightMeters"] == DBNull.Value
                                    ? (decimal?)null
                                    : Convert.ToDecimal(reader["CeilingHeightMeters"]);
                            AreaSquareMeters =
                                reader["AreaSquareMeters"] == DBNull.Value
                                    ? (decimal?)null
                                    : Convert.ToDecimal(reader["AreaSquareMeters"]);
                            AirConditionTypeID =
                                reader["AirConditionTypeID"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["AirConditionTypeID"]);
                            LastUpdateAt =
                                reader["LastUpdateAt"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["LastUpdateAt"]);
                            CreatedBy = Convert.ToInt32(reader["CreatedBy"]);
                            IsActive = Convert.ToBoolean(reader["IsActive"]);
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

        public static DataTable GetAllCommercialPropertyDetails()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [CommercialPropertyID], [PropertyID], [Title], [Description], [OpeningsCount], [FloorNumber], [CeilingHeightMeters], [AreaSquareMeters], [AirConditionTypeID], [LastUpdateAt], [CreatedBy], [IsActive], [CreatedAt]
                FROM [dbo].[CommercialPropertyDetails];";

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

        public static DataTable GetCommercialPropertyDetailsByPropertyID(int PropertyID)
        {
            DataTable dataTable = new DataTable();

            string query =
                @"SELECT
        [CommercialPropertyID] AS [Unit ID],
        COALESCE(NULLIF([Title], ''), 'N/A') AS [Title],
        [FloorNumber] AS [Floor],
        [OpeningsCount] AS [Openings],
        [AreaSquareMeters] AS [Area (m�)],
        [CeilingHeightMeters] AS [Ceiling Height],
        [IsActive]

    FROM [dbo].[CommercialPropertyDetails]
    WHERE [PropertyID] = @PropertyID
    ORDER BY [CommercialPropertyID] DESC;";
            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@PropertyID", SqlDbType.Int).Value = PropertyID;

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

        public static bool UpdateCommercialPropertyDetail(
            int PropertyID,
            string Title,
            string Description,
            byte? OpeningsCount,
            byte? FloorNumber,
            decimal? CeilingHeightMeters,
            decimal? AreaSquareMeters,
            int? AirConditionTypeID,
            DateTime? LastUpdateAt,
            bool IsActive,
            int CommercialPropertyID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[CommercialPropertyDetails]
                SET [PropertyID] = @PropertyID,
                    [Title] = @Title,
                    [Description] = @Description,
                    [OpeningsCount] = @OpeningsCount,
                    [FloorNumber] = @FloorNumber,
                    [CeilingHeightMeters] = @CeilingHeightMeters,
                    [AreaSquareMeters] = @AreaSquareMeters,
                    [AirConditionTypeID] = @AirConditionTypeID,
                    [LastUpdateAt] = @LastUpdateAt,
                    [IsActive] = @IsActive
                WHERE [CommercialPropertyID] = @CommercialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter propertyIDParameter = command.Parameters.Add(
                    "@PropertyID",
                    SqlDbType.Int
                );
                propertyIDParameter.Value = PropertyID;

                SqlParameter titleParameter = command.Parameters.Add(
                    "@Title",
                    SqlDbType.NVarChar,
                    50
                );
                titleParameter.Value = (object)Title ?? DBNull.Value;

                SqlParameter descriptionParameter = command.Parameters.Add(
                    "@Description",
                    SqlDbType.NVarChar,
                    -1
                );
                descriptionParameter.Value = (object)Description ?? DBNull.Value;

                SqlParameter openingsCountParameter = command.Parameters.Add(
                    "@OpeningsCount",
                    SqlDbType.TinyInt
                );
                openingsCountParameter.Value = (object)OpeningsCount ?? DBNull.Value;

                SqlParameter floorNumberParameter = command.Parameters.Add(
                    "@FloorNumber",
                    SqlDbType.TinyInt
                );
                floorNumberParameter.Value = (object)FloorNumber ?? DBNull.Value;

                SqlParameter ceilingHeightMetersParameter = command.Parameters.Add(
                    "@CeilingHeightMeters",
                    SqlDbType.Decimal
                );
                ceilingHeightMetersParameter.Precision = 6;
                ceilingHeightMetersParameter.Scale = 2;
                ceilingHeightMetersParameter.Value = (object)CeilingHeightMeters ?? DBNull.Value;

                SqlParameter areaSquareMetersParameter = command.Parameters.Add(
                    "@AreaSquareMeters",
                    SqlDbType.Decimal
                );
                areaSquareMetersParameter.Precision = 10;
                areaSquareMetersParameter.Scale = 2;
                areaSquareMetersParameter.Value = (object)AreaSquareMeters ?? DBNull.Value;

                SqlParameter airConditionTypeIDParameter = command.Parameters.Add(
                    "@AirConditionTypeID",
                    SqlDbType.Int
                );
                airConditionTypeIDParameter.Value = (object)AirConditionTypeID ?? DBNull.Value;

                SqlParameter lastUpdateAtParameter = command.Parameters.Add(
                    "@LastUpdateAt",
                    SqlDbType.DateTime2
                );
                lastUpdateAtParameter.Value = (object)LastUpdateAt ?? DBNull.Value;

                SqlParameter isActiveParameter = command.Parameters.Add("@IsActive", SqlDbType.Bit);
                isActiveParameter.Value = IsActive;

                SqlParameter commercialPropertyIDParameter = command.Parameters.Add(
                    "@CommercialPropertyID",
                    SqlDbType.Int
                );
                commercialPropertyIDParameter.Value = CommercialPropertyID;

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

        public static bool DeleteCommercialPropertyDetail(int CommercialPropertyID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[CommercialPropertyDetails]
                WHERE [CommercialPropertyID] = @CommercialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter commercialPropertyIDParameter = command.Parameters.Add(
                    "@CommercialPropertyID",
                    SqlDbType.Int
                );
                commercialPropertyIDParameter.Value = CommercialPropertyID;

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

        public static bool IsCommercialPropertyDetailExists(int CommercialPropertyID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[CommercialPropertyDetails]
                WHERE [CommercialPropertyID] = @CommercialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter commercialPropertyIDParameter = command.Parameters.Add(
                    "@CommercialPropertyID",
                    SqlDbType.Int
                );
                commercialPropertyIDParameter.Value = CommercialPropertyID;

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

        public static int CountCommercialPropertyDetailsToOwner(int OwnerID)
        {
            string query =
                @"SELECT COUNT(1)
    FROM [dbo].[CommercialPropertyDetails]
    INNER JOIN [dbo].[Properties] 
        ON [dbo].[CommercialPropertyDetails].[PropertyID] = [dbo].[Properties].[PropertyID]
    WHERE [dbo].[Properties].[OwnerID] = @OwnerID ;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter OwnerIDParameter = command.Parameters.Add("@OwnerID", SqlDbType.Int);
                OwnerIDParameter.Value = OwnerID;

                try
                {
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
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
