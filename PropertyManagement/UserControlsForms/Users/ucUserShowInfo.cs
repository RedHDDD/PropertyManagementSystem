using System;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;

namespace PropertyManagement.UserControlsForms.Users
{
    public partial class ucUserShowInfo : UserControl
    {
        private readonly int _userID;
        private UserLogic _user;

        public ucUserShowInfo(ucUsers.UserIdEventArgs e)
        {
            InitializeComponent();

            _userID = e.UserID;
        }

        public void ResetAllFields()
        {
            _user = null;

            lblNameValue.Text = "???";
            lblIDValue.Text = "???";
            lblRoleValue.Text = "???";
            lblCreatedAtValue.Text = "???";
            lblCreatedByValue.Text = "???";

            tagStatus.Text = "???";
            tagStatus.Type = TTypeMini.Error;
        }

        private void LoadInformation(UserLogic user)
        {
            lblNameValue.Text = $"{user.FirstName} {user.LastName}";

            lblIDValue.Text = user.UserID.ToString();

            lblCreatedAtValue.Text = user.CreatedAt.ToString();

            tagStatus.Text = user.isActive ? "Active" : "Inactive";

            tagStatus.Type = user.isActive ? TTypeMini.Success : TTypeMini.Error;

            // Role
            RoleLogic role = RoleLogic.Find(user.RoleID);

            lblRoleValue.Text = role != null ? role.RoleName : "Unknown";

            // Created By
            if (user.CreatedBy.HasValue)
            {
                UserLogic createdByUser = UserLogic.Find(user.CreatedBy.Value);

                lblCreatedByValue.Text = createdByUser != null ? createdByUser.Username : "Unknown";
            }
            else
            {
                lblCreatedByValue.Text = "System";
            }
        }

        private void LoadUserInformation()
        {
            _user = UserLogic.Find(_userID);

            if (_user == null)
            {
                MessageBox.Show(
                    $"No user was found with ID {_userID}.",
                    "User Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ResetAllFields();
                return;
            }

            LoadInformation(_user);
        }

        private void ucUserShowInfo_Load(object sender, EventArgs e)
        {
            LoadUserInformation();
        }

        private void label3_Click(object sender, EventArgs e) { }
    }
}
