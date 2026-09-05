using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class UserData
    {
        public static int AddUser(
            string Username,
            string PasswordHash,
            string FirstName,
            string LastName,
            int RoleID,
            bool isActive,
            DateTime CreatedAt,
            int? CreatedBy
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Users]
                    ([Username], [PasswordHash], [FirstName], [LastName], [RoleID], [isActive], [CreatedAt], [CreatedBy])
                VALUES
                    (@Username, @PasswordHash, @FirstName, @LastName, @RoleID, @isActive, @CreatedAt, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter usernameParameter = command.Parameters.Add(
                    "@Username",
                    SqlDbType.NVarChar,
                    50
                );
                usernameParameter.Value = Username;

                SqlParameter passwordHashParameter = command.Parameters.Add(
                    "@PasswordHash",
                    SqlDbType.NVarChar,
                    255
                );
                passwordHashParameter.Value = PasswordHash;

                SqlParameter firstNameParameter = command.Parameters.Add(
                    "@FirstName",
                    SqlDbType.NVarChar,
                    50
                );
                firstNameParameter.Value = FirstName;

                SqlParameter lastNameParameter = command.Parameters.Add(
                    "@LastName",
                    SqlDbType.NVarChar,
                    50
                );
                lastNameParameter.Value = LastName;

                SqlParameter roleIDParameter = command.Parameters.Add("@RoleID", SqlDbType.Int);
                roleIDParameter.Value = RoleID;

                SqlParameter isActiveParameter = command.Parameters.Add("@isActive", SqlDbType.Bit);
                isActiveParameter.Value = isActive;

                SqlParameter createdAtParameter = command.Parameters.Add(
                    "@CreatedAt",
                    SqlDbType.DateTime2
                );
                createdAtParameter.Value = CreatedAt;

                SqlParameter createdByParameter = command.Parameters.Add(
                    "@CreatedBy",
                    SqlDbType.Int
                );
                createdByParameter.Value = (object)CreatedBy ?? DBNull.Value;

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

        public static bool GetUserByID(
            int UserID,
            ref string Username,
            ref string PasswordHash,
            ref string FirstName,
            ref string LastName,
            ref int RoleID,
            ref bool isActive,
            ref DateTime CreatedAt,
            ref int? CreatedBy
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [UserID], [Username], [PasswordHash], [FirstName], [LastName], [RoleID], [isActive], [CreatedAt], [CreatedBy]
                FROM [dbo].[Users]
                WHERE [UserID] = @UserID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter userIDParameter = command.Parameters.Add("@UserID", SqlDbType.Int);
                userIDParameter.Value = UserID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            Username = Convert.ToString(reader["Username"]);
                            PasswordHash = Convert.ToString(reader["PasswordHash"]);
                            FirstName = Convert.ToString(reader["FirstName"]);
                            LastName = Convert.ToString(reader["LastName"]);
                            RoleID = Convert.ToInt32(reader["RoleID"]);
                            isActive = Convert.ToBoolean(reader["isActive"]);
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                            CreatedBy =
                                reader["CreatedBy"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["CreatedBy"]);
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

        public static DataTable GetAllUsers()
        {
            DataTable dataTable = new DataTable();

            string query =
                @"
        SELECT
            u.UserID,
            u.Username,
            u.FirstName,
            u.LastName,
            r.RoleName,
            u.isActive,
            u.CreatedAt,
            creator.Username AS CreatedBy
        FROM Users u
        INNER JOIN Roles r
            ON u.RoleID = r.RoleID
        LEFT JOIN Users creator
            ON u.CreatedBy = creator.UserID;";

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

        public static bool UpdateUser(
            string Username,
            string FirstName,
            string LastName,
            int RoleID,
            bool isActive,
            int UserID
        )
        {
            int rowsAffected = 0;

            string query =
                @"
        UPDATE Users
        SET Username = @Username,
            FirstName = @FirstName,
            LastName = @LastName,
            RoleID = @RoleID,
            isActive = @isActive
        WHERE UserID = @UserID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = Username;
                command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = FirstName;
                command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = LastName;
                command.Parameters.Add("@RoleID", SqlDbType.Int).Value = RoleID;
                command.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = UserID;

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

        public static bool UpdatePassword(int userID, string passwordHash)
        {
            int rowsAffected = 0;

            string query =
                @"
        UPDATE Users
        SET PasswordHash = @PasswordHash
        WHERE UserID = @UserID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value =
                    passwordHash;

                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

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

        public static bool DeleteUser(int UserID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Users]
                WHERE [UserID] = @UserID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter userIDParameter = command.Parameters.Add("@UserID", SqlDbType.Int);
                userIDParameter.Value = UserID;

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

        public static bool IsUserExists(int UserID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Users]
                WHERE [UserID] = @UserID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter userIDParameter = command.Parameters.Add("@UserID", SqlDbType.Int);
                userIDParameter.Value = UserID;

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

        public static bool GetUserByUsername(
            string Username,
            ref int UserID,
            ref string PasswordHash,
            ref string FirstName,
            ref string LastName,
            ref int RoleID,
            ref bool isActive,
            ref DateTime CreatedAt,
            ref int? CreatedBy
        )
        {
            bool isFound = false;

            string query =
                @"
        SELECT
            UserID,
            PasswordHash,
            FirstName,
            LastName,
            RoleID,
            isActive,
            CreatedAt,
            CreatedBy
        FROM Users
        WHERE Username = @Username;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = Username;

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;

                            UserID = Convert.ToInt32(reader["UserID"]);

                            PasswordHash = Convert.ToString(reader["PasswordHash"]);

                            FirstName = Convert.ToString(reader["FirstName"]);

                            LastName = Convert.ToString(reader["LastName"]);

                            RoleID = Convert.ToInt32(reader["RoleID"]);

                            isActive = Convert.ToBoolean(reader["isActive"]);

                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);

                            CreatedBy =
                                reader["CreatedBy"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["CreatedBy"]);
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
    }
}
