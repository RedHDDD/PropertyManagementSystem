using System;
using System.Data;
using System.Windows.Forms;
using PropertyManagement_Business;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms
{
    public partial class ucUsers : UserControl, IRefreshable
    {
        public class UserEventArgs : EventArgs
        {
            public int? UserID { get; }
            public UserLogic.enMode Mode { get; }

            public UserEventArgs()
            {
                UserID = null;
                Mode = UserLogic.enMode.AddNew;
            }

            public UserEventArgs(int userID)
            {
                UserID = userID;
                Mode = UserLogic.enMode.Update;
            }
        }

        public class UserIdEventArgs : EventArgs
        {
            public int UserID { get; }

            public UserIdEventArgs(int userID)
            {
                UserID = userID;
            }
        }

        public event EventHandler<UserEventArgs> AddEditUserRequested;
        public event EventHandler<UserIdEventArgs> ShowUserCardRequested;

        private DataTable _usersData;
        private readonly TablePager _pager;

        public ucUsers()
        {
            InitializeComponent();

            _pager = new TablePager(table1, pagination1, lblRecord, 8);

            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("UserID", "User ID"),
                new AntdUI.Column("Username", "Username"),
                new AntdUI.Column("FirstName", "First Name"),
                new AntdUI.Column("LastName", "Last Name"),
                new AntdUI.Column("RoleName", "Role"),
                new AntdUI.Column("StatusDisplay", "Status"),
                new AntdUI.Column("CreatedAt", "Created At"),
                new AntdUI.Column("CreatedBy", "Created By"),
            };
        }

        public void RefreshData()
        {
            DataTable usersTable = UserLogic.GetAllUsers();

            if (usersTable == null)
            {
                _usersData = null;
                _pager.SetData(new DataTable());

                Logs.LogError("ucUsers.cs, table1, usersTable is null");

                MessageBox.Show(
                    "Unable to load users.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            PrepareTable(usersTable);

            _usersData = usersTable;

            _pager.SetData(_usersData);
        }

        private void PrepareTable(DataTable usersTable)
        {
            usersTable.Columns.Add("StatusDisplay", typeof(object));

            foreach (DataRow row in usersTable.Rows)
            {
                bool isActive = Convert.ToBoolean(row["isActive"]);

                row["StatusDisplay"] = new AntdUI.CellTag
                {
                    Text = isActive ? "Active" : "Inactive",

                    Type = isActive ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Error,
                };
            }
        }

        private void SearchUsers(string searchText)
        {
            if (_usersData == null)
                return;

            string[] searchColumns = { "UserID", "Username", "FirstName", "LastName", "RoleName" };

            DataTable filteredTable = DataTableSearcher.Search(
                _usersData,
                searchText,
                searchColumns
            );

            _pager.SetData(filteredTable);
        }

        private void ShowUserContextMenu(int userID)
        {
            TableContextMenu.Show(
                table1,
                onView: () =>
                {
                    ShowUserCardRequested?.Invoke(this, new UserIdEventArgs(userID));
                },
                onEdit: () =>
                {
                    AddEditUserRequested?.Invoke(this, new UserEventArgs(userID));
                },
                onDelete: () =>
                {
                    if (userID == Global.currentUserID)
                    {
                        MessageBox.Show(
                            "You cannot delete the currently logged-in user.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        return;
                    }

                    if (
                        MessageBox.Show(
                            $"Are you sure you want to delete user with ID {userID}?",
                            "Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        ) != DialogResult.Yes
                    )
                    {
                        return;
                    }

                    if (UserLogic.DeleteUser(userID))
                    {
                        MessageBox.Show(
                            "User Deleted Successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        RefreshData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "The user could not be deleted.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            );
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchUsers(txtSearch.Text);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditUserRequested?.Invoke(this, new UserEventArgs());
        }

        private void table1_CellClick(object sender, AntdUI.TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
                return;

            int userID = Convert.ToInt32(row["UserID"]);

            if (e.Button == MouseButtons.Left)
            {
                ShowUserCardRequested?.Invoke(this, new UserIdEventArgs(userID));
            }
            else if (e.Button == MouseButtons.Right)
            {
                ShowUserContextMenu(userID);
            }
        }

        private void ucUsers_Load(object sender, EventArgs e) { }
    }
}
