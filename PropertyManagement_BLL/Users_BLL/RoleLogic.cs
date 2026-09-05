using System.Data;
using PropertyManagement.DataAccess;

namespace PropertyManagement.Business
{
    public class RoleLogic
    {
        public enum enMode
        {
            AddNew,
            Update,
        }

        public enMode Mode { get; private set; }

        public int RoleID { get; private set; }
        public string RoleName { get; set; }
        public int Permissions { get; set; }

        public RoleLogic()
        {
            RoleID = -1;
            RoleName = string.Empty;
            Permissions = -1;
            Mode = enMode.AddNew;
        }

        private RoleLogic(int RoleID, string RoleName, int Permissions)
        {
            this.RoleID = RoleID;
            this.RoleName = RoleName;
            this.Permissions = Permissions;
            Mode = enMode.Update;
        }

        private bool _AddNew()
        {
            RoleID = RoleData.AddRole(RoleName, Permissions);

            return RoleID != -1;
        }

        private bool _Update()
        {
            return RoleData.UpdateRole(RoleName, Permissions, RoleID);
        }

        private bool _Validate()
        {
            return true;
        }

        public bool Save()
        {
            if (!_Validate())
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

        public static RoleLogic Find(int RoleID)
        {
            string RoleName = string.Empty;
            int Permissions = -1;

            if (RoleData.GetRoleByID(RoleID, ref RoleName, ref Permissions))
            {
                return new RoleLogic(RoleID, RoleName, Permissions);
            }

            return null;
        }

        public static bool DeleteRole(int RoleID)
        {
            return RoleData.DeleteRole(RoleID);
        }

        public static DataTable GetAllRoles()
        {
            return RoleData.GetAllRoles();
        }

        public static bool IsRoleExists(int RoleID)
        {
            return RoleData.IsRoleExists(RoleID);
        }
    }
}
