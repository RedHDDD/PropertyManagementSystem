using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class CategoryData
    {
        public static int AddCategory(string CategoryNameAr, string CategoryNameEn)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Categories]
                    ([CategoryNameAr], [CategoryNameEn])
                VALUES
                    (@CategoryNameAr, @CategoryNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter categoryNameArParameter = command.Parameters.Add(
                    "@CategoryNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                categoryNameArParameter.Value = CategoryNameAr;

                SqlParameter categoryNameEnParameter = command.Parameters.Add(
                    "@CategoryNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                categoryNameEnParameter.Value = CategoryNameEn;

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

        public static bool GetCategoryByID(
            int CategoryID,
            ref string CategoryNameAr,
            ref string CategoryNameEn
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [CategoryID], [CategoryNameAr], [CategoryNameEn]
                FROM [dbo].[Categories]
                WHERE [CategoryID] = @CategoryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter categoryIDParameter = command.Parameters.Add(
                    "@CategoryID",
                    SqlDbType.Int
                );
                categoryIDParameter.Value = CategoryID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            CategoryNameAr = Convert.ToString(reader["CategoryNameAr"]);
                            CategoryNameEn = Convert.ToString(reader["CategoryNameEn"]);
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

        public static DataTable GetAllCategories()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [CategoryID], [CategoryNameAr], [CategoryNameEn]
                FROM [dbo].[Categories];";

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

        public static bool UpdateCategory(
            string CategoryNameAr,
            string CategoryNameEn,
            int CategoryID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Categories]
                SET [CategoryNameAr] = @CategoryNameAr,
                    [CategoryNameEn] = @CategoryNameEn
                WHERE [CategoryID] = @CategoryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter categoryNameArParameter = command.Parameters.Add(
                    "@CategoryNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                categoryNameArParameter.Value = CategoryNameAr;

                SqlParameter categoryNameEnParameter = command.Parameters.Add(
                    "@CategoryNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                categoryNameEnParameter.Value = CategoryNameEn;

                SqlParameter categoryIDParameter = command.Parameters.Add(
                    "@CategoryID",
                    SqlDbType.Int
                );
                categoryIDParameter.Value = CategoryID;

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

        public static bool DeleteCategory(int CategoryID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Categories]
                WHERE [CategoryID] = @CategoryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter categoryIDParameter = command.Parameters.Add(
                    "@CategoryID",
                    SqlDbType.Int
                );
                categoryIDParameter.Value = CategoryID;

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

        public static bool IsCategoryExists(int CategoryID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Categories]
                WHERE [CategoryID] = @CategoryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter categoryIDParameter = command.Parameters.Add(
                    "@CategoryID",
                    SqlDbType.Int
                );
                categoryIDParameter.Value = CategoryID;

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
