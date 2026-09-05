using System;
using System.Data;
using System.Windows.Forms;
using PropertyManagement_Business;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms
{
    public partial class ucOwners : UserControl, IRefreshable
    {
        public class OwnerEventArgs : EventArgs
        {
            public int? OwnerID { get; }
            public OwnerLogic.enMode Mode { get; }

            public OwnerEventArgs(int ownerID)
            {
                OwnerID = ownerID;
                Mode = OwnerLogic.enMode.Update;
            }

            public OwnerEventArgs()
            {
                OwnerID = null;
                Mode = OwnerLogic.enMode.AddNew;
            }
        }

        public class OwnerIdEventArgs : EventArgs
        {
            public int OwnerID { get; }

            public OwnerIdEventArgs(int ownerId)
            {
                OwnerID = ownerId;
            }
        }

        public event EventHandler<OwnerIdEventArgs> ShowOwnerCardRequested;
        public event EventHandler<OwnerEventArgs> AddEditOwnerRequested;

        private DataTable _ownersData;
        private readonly TablePager _pager;

        public ucOwners()
        {
            InitializeComponent();

            _pager = new TablePager(table1, pagination1, lblRecord, 8);

            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("OwnerID", "Owner ID"),
                new AntdUI.Column("FirstName", "First Name"),
                new AntdUI.Column("MiddleName", "Middle Name"),
                new AntdUI.Column("LastName", "Last Name"),
                new AntdUI.Column("PhoneNumber", "Phone Number"),
                new AntdUI.Column("Email", "Email"),
                new AntdUI.Column("Country", "Country"),
                new AntdUI.Column("StatusDisplay", "Status"),
                new AntdUI.Column("CreatedBy", "Created By"),
            };
        }

        // =========================
        // Load / Refresh
        // =========================

        private void ucOwners_Load(object sender, EventArgs e) { }

        public void RefreshData()
        {
            DataTable ownersTable = OwnerLogic.GetAllOwners();

            if (ownersTable == null)
            {
                _ownersData = null;
                _pager.SetData(new DataTable());

                Logs.LogError("ucOwners.cs, table1, 'ownersTable is null'");

                MessageBox.Show(
                    "Unable to load owners data.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            PrepareTable(ownersTable);

            _ownersData = ownersTable;

            _pager.SetData(_ownersData);
        }

        // =========================
        // Prepare Table
        // =========================

        private void PrepareTable(DataTable ownersTable)
        {
            if (!ownersTable.Columns.Contains("StatusDisplay"))
            {
                ownersTable.Columns.Add("StatusDisplay", typeof(object));
            }

            foreach (DataRow row in ownersTable.Rows)
            {
                bool isActive = Convert.ToBoolean(row["isActive"]);

                row["StatusDisplay"] = new AntdUI.CellTag
                {
                    Text = isActive ? "Active" : "Inactive",

                    Type = isActive ? AntdUI.TTypeMini.Success : AntdUI.TTypeMini.Error,
                };
            }
        }

        // =========================
        // Search
        // =========================

        private void SearchOwners(string searchText)
        {
            if (_ownersData == null)
                return;

            string[] searchColumns =
            {
                "OwnerID",
                "FirstName",
                "MiddleName",
                "LastName",
                "NationalNo",
                "PhoneNumber",
                "Email",
                "Country",
                "CreatedBy",
            };

            DataTable filteredTable = DataTableSearcher.Search(
                _ownersData,
                searchText,
                searchColumns
            );

            _pager.SetData(filteredTable);
        }

        // =========================
        // Events
        // =========================

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchOwners(txtSearch.Text);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditOwnerRequested?.Invoke(this, new OwnerEventArgs());
        }

        private void ShowOwnerContextMenu(int ownerID)
        {
            TableContextMenu.Show(
                table1,
                onView: () =>
                {
                    ShowOwnerCardRequested?.Invoke(this, new OwnerIdEventArgs(ownerID));
                },
                onEdit: () =>
                {
                    AddEditOwnerRequested?.Invoke(this, new OwnerEventArgs(ownerID));
                },
                onDelete: () =>
                {
                    if (
                        MessageBox.Show(
                            $"Are you sure you want to delete owner with ID {ownerID} ?",
                            "Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        ) != DialogResult.Yes
                    )
                    {
                        return;
                    }

                    if (OwnerLogic.DeleteOwner(ownerID))
                    {
                        MessageBox.Show(
                            "Owner Deleted Successfully.",
                            "Success.",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        RefreshData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "The owner could not be deleted because something went wrong!",
                            "Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            );
        }

        private void table1_CellClick(object sender, AntdUI.TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
                return;

            int ownerID = Convert.ToInt32(row["OwnerID"]);

            if (e.Button == MouseButtons.Left)
            {
                ShowOwnerCardRequested?.Invoke(this, new OwnerIdEventArgs(ownerID));
            }
            else if (e.Button == MouseButtons.Right)
            {
                ShowOwnerContextMenu(ownerID);
            }
        }
    }
}
