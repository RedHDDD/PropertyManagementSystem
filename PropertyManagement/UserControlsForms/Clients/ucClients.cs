using System;
using System.Data;
using System.Windows.Forms;
using PropertyManagement_Business;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms
{
    public partial class ucClients : UserControl, IRefreshable
    {
        public class ClientEventArgs : EventArgs
        {
            public int? ClientID { get; }
            public ClientLogic.enMode Mode { get; }

            public ClientEventArgs(int clientID)
            {
                ClientID = clientID;
                Mode = ClientLogic.enMode.Update;
            }

            public ClientEventArgs()
            {
                ClientID = null;
                Mode = ClientLogic.enMode.AddNew;
            }
        }

        public class ClientIdEventArgs : EventArgs
        {
            public int ClientID { get; }

            public ClientIdEventArgs(int clientID)
            {
                ClientID = clientID;
            }
        }

        public event EventHandler<ClientIdEventArgs> ShowClientCardRequested;
        public event EventHandler<ClientEventArgs> AddEditClientRequested;

        private DataTable _clientsData;
        private readonly TablePager _pager;

        public ucClients()
        {
            InitializeComponent();

            _pager = new TablePager(table1, pagination1, lblRecord, 8);

            table1.Columns = new AntdUI.ColumnCollection
            {
                new AntdUI.Column("ClientID", "Client ID"),
                new AntdUI.Column("FirstName", "First Name"),
                new AntdUI.Column("MiddleName", "Middle Name"),
                new AntdUI.Column("LastName", "Last Name"),
                new AntdUI.Column("PhoneNumber", "Phone Number"),
                new AntdUI.Column("Email", "Email"),
                new AntdUI.Column("StatusDisplay", "Status"),
                new AntdUI.Column("CreatedBy", "Created By"),
            };
        }

        // =========================
        // Load / Refresh
        // =========================

        public void RefreshData()
        {
            DataTable clientsTable = ClientLogic.GetAllClients();

            if (clientsTable == null)
            {
                _clientsData = null;

                _pager.SetData(new DataTable());

                Logs.LogError("ucClients.cs, table1, 'clientsTable is null'");

                MessageBox.Show(
                    "Unable to load clients data.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            PrepareTable(clientsTable);

            _clientsData = clientsTable;

            _pager.SetData(_clientsData);
        }

        // =========================
        // Prepare Table
        // =========================

        private void PrepareTable(DataTable clientsTable)
        {
            if (!clientsTable.Columns.Contains("StatusDisplay"))
            {
                clientsTable.Columns.Add("StatusDisplay", typeof(object));
            }

            foreach (DataRow row in clientsTable.Rows)
            {
                bool isActive = Convert.ToBoolean(row["IsActive"]);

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

        private void SearchClients(string searchText)
        {
            if (_clientsData == null)
                return;

            string[] searchColumns =
            {
                "ClientID",
                "FirstName",
                "MiddleName",
                "LastName",
                "NationalNo",
                "PhoneNumber",
                "Email",
                "CreatedBy",
            };

            DataTable filteredTable = DataTableSearcher.Search(
                _clientsData,
                searchText,
                searchColumns
            );

            _pager.SetData(filteredTable);
        }

        // =========================
        // Context Menu
        // =========================

        private void ShowClientContextMenu(int clientID)
        {
            TableContextMenu.Show(
                table1,
                onView: () =>
                {
                    ShowClientCardRequested?.Invoke(this, new ClientIdEventArgs(clientID));
                },
                onEdit: () =>
                {
                    AddEditClientRequested?.Invoke(this, new ClientEventArgs(clientID));
                },
                onDelete: () =>
                {
                    if (
                        MessageBox.Show(
                            $"Are you sure you want to delete client with ID {clientID} ?",
                            "Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        ) != DialogResult.Yes
                    )
                    {
                        return;
                    }

                    if (ClientLogic.DeleteClient(clientID))
                    {
                        MessageBox.Show(
                            "Client Deleted Successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        RefreshData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "The client could not be deleted because something went wrong.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            );
        }

        // =========================
        // Events
        // =========================

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchClients(txtSearch.Text);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditClientRequested?.Invoke(this, new ClientEventArgs());
        }

        private void table1_CellClick(object sender, AntdUI.TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
                return;

            int clientID = Convert.ToInt32(row["ClientID"]);

            if (e.Button == MouseButtons.Left)
            {
                ShowClientCardRequested?.Invoke(this, new ClientIdEventArgs(clientID));
            }
            else if (e.Button == MouseButtons.Right)
            {
                ShowClientContextMenu(clientID);
            }
        }
    }
}
