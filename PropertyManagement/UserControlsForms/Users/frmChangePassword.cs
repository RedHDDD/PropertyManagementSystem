using System;
using System.Windows.Forms;
using PropertyManagement.Business;

namespace PropertyManagement.UserControlsForms.Users
{
    public partial class frmChangePassword : Form
    {
        private readonly int _userID;
        private UserLogic _user;

        public frmChangePassword(int userID)
        {
            InitializeComponent();

            _userID = userID;
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _user = UserLogic.Find(_userID);

            if (_user == null)
            {
                MessageBox.Show(
                    "User was not found.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (_user == null)
                return;

            if (string.IsNullOrWhiteSpace(inCurrentPassword.Text))
            {
                MessageBox.Show("Current password is required.");

                return;
            }

            if (string.IsNullOrWhiteSpace(inNewPassword.Text) || inNewPassword.Text.Length < 8)
            {
                MessageBox.Show("New password must be at least 8 characters.");

                return;
            }

            if (inNewPassword.Text != inNewPasswordConfirme.Text)
            {
                MessageBox.Show("New passwords do not match.");

                return;
            }

            if (!_user.ChangePassword(inCurrentPassword.Text, inNewPassword.Text))
            {
                MessageBox.Show(
                    "Current password is incorrect or the password could not be changed.",
                    "Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                "Password changed successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Close();
        }
    }
}
