using System;
using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class UserLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int UserID { get; private set; }
        public string Username { get; set; }
        public string PasswordHash { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int RoleID { get; set; }
        public bool isActive { get; set; }
        public DateTime CreatedAt { get; private set; }
        public int? CreatedBy { get; set; }

        public UserLogic()
        {
            UserID = -1;
            Username = string.Empty;
            PasswordHash = string.Empty;
            FirstName = string.Empty;
            LastName = string.Empty;
            RoleID = -1;
            isActive = true;
            CreatedAt = DateTime.Now;
            CreatedBy = null;
            Mode = enMode.AddNew;
        }

        private UserLogic(
            int UserID,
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
            this.UserID = UserID;
            this.Username = Username;
            this.PasswordHash = PasswordHash;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.RoleID = RoleID;
            this.isActive = isActive;
            this.CreatedAt = CreatedAt;
            this.CreatedBy = CreatedBy;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            UserID = UserData.AddUser(
                Username,
                PasswordHash,
                FirstName,
                LastName,
                RoleID,
                isActive,
                CreatedAt,
                CreatedBy
            );

            return UserID != -1;
        }

        private bool _Update()
        {
            return UserData.UpdateUser(Username, FirstName, LastName, RoleID, isActive, UserID);
        }

        public void SetPassword(string password)
        {
            if (String.IsNullOrWhiteSpace(password) || password.Length < 8)
            {
                throw new ArgumentException();
            }

            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(PasswordHash))
                return false;

            return BCrypt.Net.BCrypt.Verify(password, PasswordHash);
        }

        public bool ChangePassword(string currentPassword, string newPassword)
        {
            if (!VerifyPassword(currentPassword))
                return false;

            string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);

            if (!UserData.UpdatePassword(UserID, newHash))
                return false;

            PasswordHash = newHash;

            return true;
        }

        private bool _Validate(int? currentUserID)
        {
            //check perm
            if (currentUserID != null)
            {
                UserLogic user = Find((int)currentUserID);
                if (user == null)
                    return false;

                if (user.RoleID != 1 || user.isActive != true)
                    return false;
            }
            else
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(Username))
                return false;

            if (string.IsNullOrWhiteSpace(FirstName))
                return false;

            if (string.IsNullOrWhiteSpace(LastName))
                return false;

            if (RoleID <= 0)
                return false;

            if (Mode == enMode.AddNew && string.IsNullOrWhiteSpace(PasswordHash))
                return false;

            if (Mode == enMode.Update && UserID <= 0)
                return false;

            //if not admin create an user

            return true;
        }

        public bool Save(int? currentUserID)
        {
            if (!_Validate(currentUserID))
                return false;

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _Update();
            }

            return false;
        }

        public static UserLogic Find(int UserID)
        {
            string Username = string.Empty;
            string PasswordHash = string.Empty;
            string FirstName = string.Empty;
            string LastName = string.Empty;
            int RoleID = -1;
            bool isActive = true;
            DateTime CreatedAt = DateTime.Now;
            int? CreatedBy = null;

            if (
                UserData.GetUserByID(
                    UserID,
                    ref Username,
                    ref PasswordHash,
                    ref FirstName,
                    ref LastName,
                    ref RoleID,
                    ref isActive,
                    ref CreatedAt,
                    ref CreatedBy
                )
            )
            {
                return new UserLogic(
                    UserID,
                    Username,
                    PasswordHash,
                    FirstName,
                    LastName,
                    RoleID,
                    isActive,
                    CreatedAt,
                    CreatedBy
                );
            }

            return null;
        }

        public static bool DeleteUser(int UserID)
        {
            return UserData.DeleteUser(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return UserData.GetAllUsers();
        }

        public static bool IsUserExists(int UserID)
        {
            return UserData.IsUserExists(UserID);
        }

        public static UserLogic Find(string username)
        {
            int UserID = -1;
            string PasswordHash = string.Empty;
            string FirstName = string.Empty;
            string LastName = string.Empty;
            int RoleID = -1;
            bool isActive = false;
            DateTime CreatedAt = DateTime.Now;
            int? CreatedBy = null;

            if (
                UserData.GetUserByUsername(
                    username,
                    ref UserID,
                    ref PasswordHash,
                    ref FirstName,
                    ref LastName,
                    ref RoleID,
                    ref isActive,
                    ref CreatedAt,
                    ref CreatedBy
                )
            )
            {
                return new UserLogic(
                    UserID,
                    username,
                    PasswordHash,
                    FirstName,
                    LastName,
                    RoleID,
                    isActive,
                    CreatedAt,
                    CreatedBy
                );
            }

            return null;
        }
    }
}
