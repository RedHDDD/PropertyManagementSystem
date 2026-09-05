using System;
using System.Windows.Forms;
using PropertyManagement.UserControlsForms.Users;

namespace PropertyManagement
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //set lanaguage to ENGLISH
            AntdUI.Localization.Provider = new EnglishLocalizer();
            AntdUI.Localization.SetLanguage("en-US");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin()); // here set login page and back to go!.
        }
    }
}
