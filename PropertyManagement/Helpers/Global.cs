using PropertyManagement.UserControlsForms.Users;

namespace PropertyManagement.Helpers
{
    public class Global
    {
        public static int currentUserID { set; get; }
        public static string username { set; get; }

        public static frmLogin CurrentLoginForm { set; get; }
    }
}
