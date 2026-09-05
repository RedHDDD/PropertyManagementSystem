using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Users
{
    public partial class ucUsersAddEdit : UserControl
    {
        private readonly UserLogic.enMode _mode;
        private readonly int? _userID;

        private UserLogic _user;

        public event EventHandler BackToUsersRequested;

        public ucUsersAddEdit(ucUsers.UserEventArgs e)
        {
            InitializeComponent();

            _mode = e.Mode;
            _userID = e.UserID;
        }

        private void FillRoles()
        {
            if (selectRole.Items.Count > 0)
                return;

            DataTable rolesTable = RoleLogic.GetAllRoles();

            if (rolesTable == null)
            {
                MessageBox.Show(
                    "Roles could not be loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            foreach (DataRow row in rolesTable.Rows)
            {
                SelectItem item = new SelectItem(
                    1,
                    null,
                    row["RoleName"].ToString(),
                    Convert.ToInt32(row["RoleID"])
                );

                selectRole.Items.Add(item);
            }
        }

        private void ResetUser()
        {
            _user = null;

            inUsername.Text = string.Empty;
            inFirstName.Text = string.Empty;
            inLastName.Text = string.Empty;

            inPassword.Text = string.Empty;
            inPasswordConfirm.Text = string.Empty;

            selectRole.SelectedIndex = -1;

            switchStatus.Checked = true;

            pnlPasswords.Visible = true;
            pnlAccountActions.Visible = false;

            lblTitle.Text = "User Add";
        }

        private void LoadUser()
        {
            if (!_userID.HasValue)
            {
                BackToUsersRequested?.Invoke(this, EventArgs.Empty);

                return;
            }

            _user = UserLogic.Find(_userID.Value);

            if (_user == null)
            {
                MessageBox.Show(
                    $"User with ID {_userID} was not found.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                BackToUsersRequested?.Invoke(this, EventArgs.Empty);

                return;
            }

            inUsername.Text = _user.Username;

            inFirstName.Text = _user.FirstName;

            inLastName.Text = _user.LastName;

            selectRole.SelectedValue = _user.RoleID;

            switchStatus.Checked = _user.isActive;

            pnlPasswords.Visible = false;
            pnlAccountActions.Visible = true;

            lblTitle.Text = "User Edit";
        }

        private void PreparePage()
        {
            FillRoles();

            if (_mode == UserLogic.enMode.AddNew)
            {
                ResetUser();
            }
            else
            {
                LoadUser();
            }
        }

        private (bool isValid, string errorMessage) ValidationCheck()
        {
            bool isValid = true;

            List<string> errors = new List<string>();

            inUsername.BorderColor = Colour.BorderColor.Get();

            inFirstName.BorderColor = Colour.BorderColor.Get();

            inLastName.BorderColor = Colour.BorderColor.Get();

            inPassword.BorderColor = Colour.BorderColor.Get();

            inPasswordConfirm.BorderColor = Colour.BorderColor.Get();

            if (string.IsNullOrWhiteSpace(inUsername.Text))
            {
                inUsername.BorderColor = Color.Red;

                errors.Add("Username is required.");

                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(inFirstName.Text))
            {
                inFirstName.BorderColor = Color.Red;

                errors.Add("First Name is required.");

                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(inLastName.Text))
            {
                inLastName.BorderColor = Color.Red;

                errors.Add("Last Name is required.");

                isValid = false;
            }

            if (selectRole.SelectedIndex < 0)
            {
                errors.Add("Role is required.");

                isValid = false;
            }

            string namePattern = @"^[\p{L}\s]+$";

            if (
                !string.IsNullOrWhiteSpace(inFirstName.Text)
                && !Regex.IsMatch(inFirstName.Text.Trim(), namePattern)
            )
            {
                inFirstName.BorderColor = Color.Red;

                errors.Add("First Name must contain letters only.");

                isValid = false;
            }

            if (
                !string.IsNullOrWhiteSpace(inLastName.Text)
                && !Regex.IsMatch(inLastName.Text.Trim(), namePattern)
            )
            {
                inLastName.BorderColor = Color.Red;

                errors.Add("Last Name must contain letters only.");

                isValid = false;
            }

            if (_mode == UserLogic.enMode.AddNew)
            {
                if (string.IsNullOrWhiteSpace(inPassword.Text))
                {
                    inPassword.BorderColor = Color.Red;

                    errors.Add("Password is required.");

                    isValid = false;
                }

                if (inPassword.Text.Length < 8)
                {
                    inPassword.BorderColor = Color.Red;

                    errors.Add("Password must be at least 8 characters.");

                    isValid = false;
                }

                if (inPassword.Text != inPasswordConfirm.Text)
                {
                    inPasswordConfirm.BorderColor = Color.Red;

                    errors.Add("Passwords do not match.");

                    isValid = false;
                }
            }

            return (isValid, string.Join("\n", errors));
        }

        private void ucUsersAddEdit_Load(object sender, EventArgs e)
        {
            PreparePage();
        }

        private void switchStatus_CheckedChanged(object sender, BoolEventArgs e)
        {
            if (switchStatus.Checked)
            {
                badge1.Text = "Active";
                badge1.Fill = Color.DarkGreen;
            }
            else
            {
                badge1.Text = "Inactive";
                badge1.Fill = Color.Red;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var validation = ValidationCheck();

            if (!validation.isValid)
            {
                MessageBox.Show(
                    validation.errorMessage,
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (_mode == UserLogic.enMode.AddNew)
            {
                _user = new UserLogic();

                _user.CreatedBy = Global.currentUserID;

                _user.SetPassword(inPassword.Text);
            }
            else if (_user == null)
            {
                MessageBox.Show(
                    "User could not be loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            _user.Username = inUsername.Text.Trim();

            _user.FirstName = inFirstName.Text.Trim();

            _user.LastName = inLastName.Text.Trim();

            _user.RoleID = Convert.ToInt32(selectRole.SelectedValue);

            _user.isActive = switchStatus.Checked;

            if (_user.Save(Global.currentUserID))
            {
                MessageBox.Show(
                    "User Information Saved Successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                BackToUsersRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "User could not be saved. Make sure the username is unique.",
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            BackToUsersRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (!_userID.HasValue)
                return;

            using (frmChangePassword form = new frmChangePassword(_userID.Value))
            {
                form.ShowDialog();
            }
        }
    }
}
