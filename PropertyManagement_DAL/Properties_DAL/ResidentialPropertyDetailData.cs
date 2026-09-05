using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class ResidentialPropertyDetailData
    {
        public static int AddResidentialPropertyDetail(
            int PropertyID,
            string Title,
            string Description,
            byte FloorNumber,
            byte TotalRooms,
            byte? LivingRoomsCount,
            byte BathroomsCount,
            byte? MajlisCount,
            byte? MasterBedroomsCount,
            decimal AreaSquareMeters,
            int? AirConditionTypeID,
            DateTime? LastUpdateAt,
            int CreatedBy,
            bool IsActive,
            DateTime CreatedAt
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[ResidentialPropertyDetails]
                    ([PropertyID], [Title], [Description], [FloorNumber], [TotalRooms], [LivingRoomsCount], [BathroomsCount], [MajlisCount], [MasterBedroomsCount], [AreaSquareMeters], [AirConditionTypeID], [LastUpdateAt], [CreatedBy], [IsActive], [CreatedAt])
                VALUES
                    (@PropertyID, @Title, @Description, @FloorNumber, @TotalRooms, @LivingRoomsCount, @BathroomsCount, @MajlisCount, @MasterBedroomsCount, @AreaSquareMeters, @AirConditionTypeID, @LastUpdateAt, @CreatedBy, @IsActive, @CreatedAt);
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

                SqlParameter floorNumberParameter = command.Parameters.Add(
                    "@FloorNumber",
                    SqlDbType.TinyInt
                );
                floorNumberParameter.Value = FloorNumber;

                SqlParameter totalRoomsParameter = command.Parameters.Add(
                    "@TotalRooms",
                    SqlDbType.TinyInt
                );
                totalRoomsParameter.Value = TotalRooms;

                SqlParameter livingRoomsCountParameter = command.Parameters.Add(
                    "@LivingRoomsCount",
                    SqlDbType.TinyInt
                );
                livingRoomsCountParameter.Value = (object)LivingRoomsCount ?? DBNull.Value;

                SqlParameter bathroomsCountParameter = command.Parameters.Add(
                    "@BathroomsCount",
                    SqlDbType.TinyInt
                );
                bathroomsCountParameter.Value = BathroomsCount;

                SqlParameter majlisCountParameter = command.Parameters.Add(
                    "@MajlisCount",
                    SqlDbType.TinyInt
                );
                majlisCountParameter.Value = (object)MajlisCount ?? DBNull.Value;

                SqlParameter masterBedroomsCountParameter = command.Parameters.Add(
                    "@MasterBedroomsCount",
                    SqlDbType.TinyInt
                );
                masterBedroomsCountParameter.Value = (object)MasterBedroomsCount ?? DBNull.Value;

                SqlParameter areaSquareMetersParameter = command.Parameters.Add(
                    "@AreaSquareMeters",
                    SqlDbType.Decimal
                );
                areaSquareMetersParameter.Precision = 10;
                areaSquareMetersParameter.Scale = 2;
                areaSquareMetersParameter.Value = AreaSquareMeters;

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

        public static bool GetResidentialPropertyDetailByID(
            int ResidentialPropertyID,
            ref int PropertyID,
            ref string Title,
            ref string Description,
            ref byte FloorNumber,
            ref byte TotalRooms,
            ref byte? LivingRoomsCount,
            ref byte BathroomsCount,
            ref byte? MajlisCount,
            ref byte? MasterBedroomsCount,
            ref decimal AreaSquareMeters,
            ref int? AirConditionTypeID,
            ref DateTime? LastUpdateAt,
            ref int CreatedBy,
            ref bool IsActive,
            ref DateTime CreatedAt
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [ResidentialPropertyID], [PropertyID], [Title], [Description], [FloorNumber], [TotalRooms], [LivingRoomsCount], [BathroomsCount], [MajlisCount], [MasterBedroomsCount], [AreaSquareMeters], [AirConditionTypeID], [LastUpdateAt], [CreatedBy], [IsActive], [CreatedAt]
                FROM [dbo].[ResidentialPropertyDetails]
                WHERE [ResidentialPropertyID] = @ResidentialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter residentialPropertyIDParameter = command.Parameters.Add(
                    "@ResidentialPropertyID",
                    SqlDbType.Int
                );
                residentialPropertyIDParameter.Value = ResidentialPropertyID;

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
                            FloorNumber = Convert.ToByte(reader["FloorNumber"]);
                            TotalRooms = Convert.ToByte(reader["TotalRooms"]);
                            LivingRoomsCount =
                                reader["LivingRoomsCount"] == DBNull.Value
                                    ? (byte?)null
                                    : Convert.ToByte(reader["LivingRoomsCount"]);
                            BathroomsCount = Convert.ToByte(reader["BathroomsCount"]);
                            MajlisCount =
                                reader["MajlisCount"] == DBNull.Value
                                    ? (byte?)null
                                    : Convert.ToByte(reader["MajlisCount"]);
                            MasterBedroomsCount =
                                reader["MasterBedroomsCount"] == DBNull.Value
                                    ? (byte?)null
                                    : Convert.ToByte(reader["MasterBedroomsCount"]);
                            AreaSquareMeters = Convert.ToDecimal(reader["AreaSquareMeters"]);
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

        public static DataTable GetAllResidentialPropertyDetails()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [ResidentialPropertyID], [PropertyID], [Title], [Description], [FloorNumber], [TotalRooms], [LivingRoomsCount], [BathroomsCount], [MajlisCount], [MasterBedroomsCount], [AreaSquareMeters], [AirConditionTypeID], [LastUpdateAt], [CreatedBy], [IsActive], [CreatedAt]
                FROM [dbo].[ResidentialPropertyDetails];";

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

        public static DataTable GetResidentialPropertyDetailsByPropertyID(int PropertyID)
        {
            DataTable dataTable = new DataTable();

            string query =
                @"SELECT
        [ResidentialPropertyID] AS [Unit ID],
        COALESCE(NULLIF([Title], ''), 'N/A') AS [Title],
        [FloorNumber] AS [Floor],
        [TotalRooms] AS [Rooms],
        [BathroomsCount] AS [Bathrooms],
        [AreaSquareMeters] AS [Area (m�)],
        [IsActive]

    FROM [dbo].[ResidentialPropertyDetails]
    WHERE [PropertyID] = @PropertyID
    ORDER BY [ResidentialPropertyID] DESC;";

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

        public static bool UpdateResidentialPropertyDetail(
            int PropertyID,
            string Title,
            string Description,
            byte FloorNumber,
            byte TotalRooms,
            byte? LivingRoomsCount,
            byte BathroomsCount,
            byte? MajlisCount,
            byte? MasterBedroomsCount,
            decimal AreaSquareMeters,
            int? AirConditionTypeID,
            DateTime? LastUpdateAt,
            bool IsActive,
            int ResidentialPropertyID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[ResidentialPropertyDetails]
                SET [PropertyID] = @PropertyID,
                    [Title] = @Title,
                    [Description] = @Description,
                    [FloorNumber] = @FloorNumber,
                    [TotalRooms] = @TotalRooms,
                    [LivingRoomsCount] = @LivingRoomsCount,
                    [BathroomsCount] = @BathroomsCount,
                    [MajlisCount] = @MajlisCount,
                    [MasterBedroomsCount] = @MasterBedroomsCount,
                    [AreaSquareMeters] = @AreaSquareMeters,
                    [AirConditionTypeID] = @AirConditionTypeID,
                    [LastUpdateAt] = @LastUpdateAt,
                    [IsActive] = @IsActive
                WHERE [ResidentialPropertyID] = @ResidentialPropertyID;";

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

                SqlParameter floorNumberParameter = command.Parameters.Add(
                    "@FloorNumber",
                    SqlDbType.TinyInt
                );
                floorNumberParameter.Value = FloorNumber;

                SqlParameter totalRoomsParameter = command.Parameters.Add(
                    "@TotalRooms",
                    SqlDbType.TinyInt
                );
                totalRoomsParameter.Value = TotalRooms;

                SqlParameter livingRoomsCountParameter = command.Parameters.Add(
                    "@LivingRoomsCount",
                    SqlDbType.TinyInt
                );
                livingRoomsCountParameter.Value = (object)LivingRoomsCount ?? DBNull.Value;

                SqlParameter bathroomsCountParameter = command.Parameters.Add(
                    "@BathroomsCount",
                    SqlDbType.TinyInt
                );
                bathroomsCountParameter.Value = BathroomsCount;

                SqlParameter majlisCountParameter = command.Parameters.Add(
                    "@MajlisCount",
                    SqlDbType.TinyInt
                );
                majlisCountParameter.Value = (object)MajlisCount ?? DBNull.Value;

                SqlParameter masterBedroomsCountParameter = command.Parameters.Add(
                    "@MasterBedroomsCount",
                    SqlDbType.TinyInt
                );
                masterBedroomsCountParameter.Value = (object)MasterBedroomsCount ?? DBNull.Value;

                SqlParameter areaSquareMetersParameter = command.Parameters.Add(
                    "@AreaSquareMeters",
                    SqlDbType.Decimal
                );
                areaSquareMetersParameter.Precision = 10;
                areaSquareMetersParameter.Scale = 2;
                areaSquareMetersParameter.Value = AreaSquareMeters;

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

                SqlParameter residentialPropertyIDParameter = command.Parameters.Add(
                    "@ResidentialPropertyID",
                    SqlDbType.Int
                );
                residentialPropertyIDParameter.Value = ResidentialPropertyID;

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

        public static bool DeleteResidentialPropertyDetail(int ResidentialPropertyID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[ResidentialPropertyDetails]
                WHERE [ResidentialPropertyID] = @ResidentialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter residentialPropertyIDParameter = command.Parameters.Add(
                    "@ResidentialPropertyID",
                    SqlDbType.Int
                );
                residentialPropertyIDParameter.Value = ResidentialPropertyID;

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

        public static bool IsResidentialPropertyDetailExists(int ResidentialPropertyID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[ResidentialPropertyDetails]
                WHERE [ResidentialPropertyID] = @ResidentialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter residentialPropertyIDParameter = command.Parameters.Add(
                    "@ResidentialPropertyID",
                    SqlDbType.Int
                );
                residentialPropertyIDParameter.Value = ResidentialPropertyID;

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

        public static int CountResidentialPropertyDetailsToOwner(int OwnerID)
        {
            string query =
                @"SELECT COUNT(1)
FROM [dbo].[ResidentialPropertyDetails]
INNER JOIN [dbo].[Properties] 
    ON [dbo].[ResidentialPropertyDetails].[PropertyID] = [dbo].[Properties].[PropertyID]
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
