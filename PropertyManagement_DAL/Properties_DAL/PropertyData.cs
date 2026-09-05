using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class PropertyData
    {
        public static int AddProperty(
            string OwnershipDocumentNumber,
            int OwnerID,
            int CategoryID,
            string Title,
            string Description,
            string Address,
            int DistrictID,
            string FrontageDirection,
            byte? StreetWidthMeters,
            DateTime? ConstructionDate,
            decimal Latitude,
            decimal Longitude,
            DateTime CreatedAt,
            int CreatedBy
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Properties]
                    ([OwnershipDocumentNumber], [OwnerID], [CategoryID], [Title], [Description], [Address], [DistrictID], [FrontageDirection], [StreetWidthMeters], [ConstructionDate], [Latitude], [Longitude], [CreatedAt], [CreatedBy])
                VALUES
                    (@OwnershipDocumentNumber, @OwnerID, @CategoryID, @Title, @Description, @Address, @DistrictID, @FrontageDirection, @StreetWidthMeters, @ConstructionDate, @Latitude, @Longitude, @CreatedAt, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter ownershipDocumentNumberParameter = command.Parameters.Add(
                    "@OwnershipDocumentNumber",
                    SqlDbType.NVarChar,
                    120
                );
                ownershipDocumentNumberParameter.Value =
                    (object)OwnershipDocumentNumber ?? DBNull.Value;

                SqlParameter ownerIDParameter = command.Parameters.Add("@OwnerID", SqlDbType.Int);
                ownerIDParameter.Value = OwnerID;

                SqlParameter categoryIDParameter = command.Parameters.Add(
                    "@CategoryID",
                    SqlDbType.Int
                );
                categoryIDParameter.Value = CategoryID;

                SqlParameter titleParameter = command.Parameters.Add(
                    "@Title",
                    SqlDbType.NVarChar,
                    100
                );
                titleParameter.Value = (object)Title ?? DBNull.Value;

                SqlParameter descriptionParameter = command.Parameters.Add(
                    "@Description",
                    SqlDbType.NVarChar,
                    -1
                );
                descriptionParameter.Value = (object)Description ?? DBNull.Value;

                SqlParameter addressParameter = command.Parameters.Add(
                    "@Address",
                    SqlDbType.NVarChar,
                    -1
                );
                addressParameter.Value = Address;

                SqlParameter districtIDParameter = command.Parameters.Add(
                    "@DistrictID",
                    SqlDbType.Int
                );
                districtIDParameter.Value = DistrictID;

                SqlParameter frontageDirectionParameter = command.Parameters.Add(
                    "@FrontageDirection",
                    SqlDbType.NVarChar,
                    25
                );
                frontageDirectionParameter.Value = (object)FrontageDirection ?? DBNull.Value;

                SqlParameter streetWidthMetersParameter = command.Parameters.Add(
                    "@StreetWidthMeters",
                    SqlDbType.TinyInt
                );
                streetWidthMetersParameter.Value = (object)StreetWidthMeters ?? DBNull.Value;

                SqlParameter constructionDateParameter = command.Parameters.Add(
                    "@ConstructionDate",
                    SqlDbType.Date
                );
                constructionDateParameter.Value = (object)ConstructionDate ?? DBNull.Value;

                SqlParameter latitudeParameter = command.Parameters.Add(
                    "@Latitude",
                    SqlDbType.Decimal
                );
                latitudeParameter.Precision = 8;
                latitudeParameter.Scale = 6;
                latitudeParameter.Value = Latitude;

                SqlParameter longitudeParameter = command.Parameters.Add(
                    "@Longitude",
                    SqlDbType.Decimal
                );
                longitudeParameter.Precision = 9;
                longitudeParameter.Scale = 6;
                longitudeParameter.Value = Longitude;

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

        public static bool GetPropertyByID(
            int PropertyID,
            ref string OwnershipDocumentNumber,
            ref int OwnerID,
            ref int CategoryID,
            ref string Title,
            ref string Description,
            ref string Address,
            ref int DistrictID,
            ref string FrontageDirection,
            ref byte? StreetWidthMeters,
            ref DateTime? ConstructionDate,
            ref decimal Latitude,
            ref decimal Longitude,
            ref DateTime CreatedAt,
            ref int CreatedBy
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [PropertyID], [OwnershipDocumentNumber], [OwnerID], [CategoryID], [Title], [Description], [Address], [DistrictID], [FrontageDirection], [StreetWidthMeters], [ConstructionDate], [Latitude], [Longitude], [CreatedAt], [CreatedBy]
                FROM [dbo].[Properties]
                WHERE [PropertyID] = @PropertyID;";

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

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            OwnershipDocumentNumber =
                                reader["OwnershipDocumentNumber"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["OwnershipDocumentNumber"]);
                            OwnerID = Convert.ToInt32(reader["OwnerID"]);
                            CategoryID = Convert.ToInt32(reader["CategoryID"]);
                            Title =
                                reader["Title"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Title"]);
                            Description =
                                reader["Description"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["Description"]);
                            Address = Convert.ToString(reader["Address"]);
                            DistrictID = Convert.ToInt32(reader["DistrictID"]);
                            FrontageDirection =
                                reader["FrontageDirection"] == DBNull.Value
                                    ? null
                                    : Convert.ToString(reader["FrontageDirection"]);
                            StreetWidthMeters =
                                reader["StreetWidthMeters"] == DBNull.Value
                                    ? (byte?)null
                                    : Convert.ToByte(reader["StreetWidthMeters"]);
                            ConstructionDate =
                                reader["ConstructionDate"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["ConstructionDate"]);
                            Latitude = Convert.ToDecimal(reader["Latitude"]);
                            Longitude = Convert.ToDecimal(reader["Longitude"]);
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

        public static DataTable GetAllProperties()
        {
            DataTable dataTable = new DataTable();

            string query =
                @"SELECT
                    P.PropertyID,
                    P.OwnershipDocumentNumber,

                    P.OwnerID,
                    LTRIM(
                        RTRIM(
                            CONCAT(
                                O.FirstName,
                                ' ',
                                ISNULL(NULLIF(O.MiddleName, '') + ' ', ''),
                                O.LastName
                            )
                        )
                    ) AS OwnerName,

                    P.CategoryID,
                    C.CategoryNameEn AS CategoryName,

                    P.Title,
                    P.Description,
                    P.Address,

                    P.DistrictID,
                    D.DistrictNameEn AS DistrictName,

                    D.CityID,
                    CI.CityNameEn AS CityName,

                    P.FrontageDirection,
                    P.StreetWidthMeters,
                    P.ConstructionDate,
                    P.Latitude,
                    P.Longitude,
                    P.CreatedAt,

                    P.CreatedBy,
                    U.Username AS CreatedByName

                FROM [dbo].[Properties] P

                INNER JOIN [dbo].[Owners] O
                    ON P.OwnerID = O.OwnerID

                INNER JOIN [dbo].[Categories] C
                    ON P.CategoryID = C.CategoryID

                INNER JOIN [dbo].[Districts] D
                    ON P.DistrictID = D.DistrictID

                INNER JOIN [dbo].[Cities] CI
                    ON D.CityID = CI.CityID

                INNER JOIN [dbo].[Users] U
                    ON P.CreatedBy = U.UserID

                ORDER BY P.PropertyID DESC;";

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

        public static DataTable GetAllPropertiesToOwner(int OwnerID)
        {
            DataTable dataTable = new DataTable();
            string query =
                @"
        SELECT
            P.PropertyID,
            P.Title,
            C.CategoryNameEn AS Category,
            CI.CityNameEn AS City,
            D.DistrictNameEn AS District
        FROM Properties P
        INNER JOIN Categories C
            ON P.CategoryID = C.CategoryID
        INNER JOIN Districts D
            ON P.DistrictID = D.DistrictID
        INNER JOIN Cities CI
            ON D.CityID = CI.CityID
        WHERE P.OwnerID = @OwnerID ;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                SqlParameter OwnerIDParameter = command.Parameters.Add("@OwnerID", SqlDbType.Int);
                OwnerIDParameter.Value = OwnerID;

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

        public static bool UpdateProperty(
            string OwnershipDocumentNumber,
            int OwnerID,
            int CategoryID,
            string Title,
            string Description,
            string Address,
            int DistrictID,
            string FrontageDirection,
            byte? StreetWidthMeters,
            DateTime? ConstructionDate,
            decimal Latitude,
            decimal Longitude,
            int PropertyID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Properties]
                SET [OwnershipDocumentNumber] = @OwnershipDocumentNumber,
                    [OwnerID] = @OwnerID,
                    [CategoryID] = @CategoryID,
                    [Title] = @Title,
                    [Description] = @Description,
                    [Address] = @Address,
                    [DistrictID] = @DistrictID,
                    [FrontageDirection] = @FrontageDirection,
                    [StreetWidthMeters] = @StreetWidthMeters,
                    [ConstructionDate] = @ConstructionDate,
                    [Latitude] = @Latitude,
                    [Longitude] = @Longitude
                WHERE [PropertyID] = @PropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter ownershipDocumentNumberParameter = command.Parameters.Add(
                    "@OwnershipDocumentNumber",
                    SqlDbType.NVarChar,
                    120
                );
                ownershipDocumentNumberParameter.Value =
                    (object)OwnershipDocumentNumber ?? DBNull.Value;

                SqlParameter ownerIDParameter = command.Parameters.Add("@OwnerID", SqlDbType.Int);
                ownerIDParameter.Value = OwnerID;

                SqlParameter categoryIDParameter = command.Parameters.Add(
                    "@CategoryID",
                    SqlDbType.Int
                );
                categoryIDParameter.Value = CategoryID;

                SqlParameter titleParameter = command.Parameters.Add(
                    "@Title",
                    SqlDbType.NVarChar,
                    100
                );
                titleParameter.Value = (object)Title ?? DBNull.Value;

                SqlParameter descriptionParameter = command.Parameters.Add(
                    "@Description",
                    SqlDbType.NVarChar,
                    -1
                );
                descriptionParameter.Value = (object)Description ?? DBNull.Value;

                SqlParameter addressParameter = command.Parameters.Add(
                    "@Address",
                    SqlDbType.NVarChar,
                    -1
                );
                addressParameter.Value = Address;

                SqlParameter districtIDParameter = command.Parameters.Add(
                    "@DistrictID",
                    SqlDbType.Int
                );
                districtIDParameter.Value = DistrictID;

                SqlParameter frontageDirectionParameter = command.Parameters.Add(
                    "@FrontageDirection",
                    SqlDbType.NVarChar,
                    25
                );
                frontageDirectionParameter.Value = (object)FrontageDirection ?? DBNull.Value;

                SqlParameter streetWidthMetersParameter = command.Parameters.Add(
                    "@StreetWidthMeters",
                    SqlDbType.TinyInt
                );
                streetWidthMetersParameter.Value = (object)StreetWidthMeters ?? DBNull.Value;

                SqlParameter constructionDateParameter = command.Parameters.Add(
                    "@ConstructionDate",
                    SqlDbType.Date
                );
                constructionDateParameter.Value = (object)ConstructionDate ?? DBNull.Value;

                SqlParameter latitudeParameter = command.Parameters.Add(
                    "@Latitude",
                    SqlDbType.Decimal
                );
                latitudeParameter.Precision = 8;
                latitudeParameter.Scale = 6;
                latitudeParameter.Value = Latitude;

                SqlParameter longitudeParameter = command.Parameters.Add(
                    "@Longitude",
                    SqlDbType.Decimal
                );
                longitudeParameter.Precision = 9;
                longitudeParameter.Scale = 6;
                longitudeParameter.Value = Longitude;

                SqlParameter propertyIDParameter = command.Parameters.Add(
                    "@PropertyID",
                    SqlDbType.Int
                );
                propertyIDParameter.Value = PropertyID;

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

        public static bool DeleteProperty(int PropertyID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Properties]
                WHERE [PropertyID] = @PropertyID;";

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

        public static bool IsPropertyExists(int PropertyID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Properties]
                WHERE [PropertyID] = @PropertyID;";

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

        public static int CountPropertiesToOwner(int OwnerID)
        {
            string query =
                @"SELECT COUNT(1)
        FROM [dbo].[Properties] Where OwnerID = @OwnerID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter propertyOwnerIDParameter = command.Parameters.Add(
                    "@OwnerID",
                    SqlDbType.Int
                );
                propertyOwnerIDParameter.Value = OwnerID;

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
