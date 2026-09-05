using System;
using System.Windows.Forms;
using PropertyManagement_Business;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Users
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            ckRememberMe.Checked = PropertyManagement.Properties.Settings.Default.RememberUsername;

            if (PropertyManagement.Properties.Settings.Default.RememberUsername)
            {
                inUsername.Text = PropertyManagement.Properties.Settings.Default.RememberedUsername;

                BeginInvoke(
                    new Action(() =>
                    {
                        inPassword.Focus();
                    })
                );
            }
        }

        private bool _showPassword = false;

        private void inPassword_SuffixClick(object sender, MouseEventArgs e)
        {
            _showPassword = !_showPassword;

            inPassword.UseSystemPasswordChar = !_showPassword;
        }

        private void LoginLogger(string text)
        {
            lblLog.Text = text;
            lblLog.Visible = true;
            Logs.LogError(
                $"Login Attempt At {DateTime.Now.ToString()} , in username : {inUsername.Text} , Error msg : ({text})."
            );
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblLog.Visible = false;

            if (
                string.IsNullOrWhiteSpace(inUsername.Text)
                || string.IsNullOrWhiteSpace(inPassword.Text)
            )
            {
                lblLog.Text = "Username and password are required.";
                lblLog.Visible = true;

                return;
            }

            UserLogic user = UserLogic.Find(inUsername.Text.Trim());

            if (user == null)
            {
                LoginLogger("Invalid username/password");
                return;
            }

            if (!user.isActive)
            {
                LoginLogger("Account disabled");
                return;
            }

            if (!user.VerifyPassword(inPassword.Text))
            {
                LoginLogger("Invalid username/password");
                return;
            }

            Global.currentUserID = user.UserID;
            Global.username = user.Username;
            Global.CurrentLoginForm = this;
            SaveRememberMe();
            ResetInputs();
            this.Hide();
            Form frmMain = new frmMain();
            frmMain.Show();
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void ResetInputs()
        {
            if (PropertyManagement.Properties.Settings.Default.RememberUsername)
            {
                inPassword.Text = "";
            }
            else
            {
                inUsername.Text = "";
                inPassword.Text = "";
            }
        }

        private void SaveRememberMe()
        {
            PropertyManagement.Properties.Settings.Default.RememberUsername = ckRememberMe.Checked;

            PropertyManagement.Properties.Settings.Default.RememberedUsername = ckRememberMe.Checked
                ? inUsername.Text.Trim()
                : string.Empty;

            PropertyManagement.Properties.Settings.Default.Save();
        }

        private void ckRememberMe_CheckedChanged(object sender, AntdUI.BoolEventArgs e) { }
    }
}
