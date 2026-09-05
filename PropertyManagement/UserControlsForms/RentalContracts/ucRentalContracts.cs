using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.RentalContracts
{
    public partial class ucRentalContracts : UserControl, IRefreshable
    {
        // =========================
        // Event Args
        // =========================

        public class RentalContractIdEventArgs : EventArgs
        {
            public int RentalContractID { get; }

            public RentalContractIdEventArgs(int rentalContractID)
            {
                RentalContractID = rentalContractID;
            }
        }

        // =========================
        // Events
        // =========================

        public event EventHandler AddRentalContractRequested;

        public event EventHandler<RentalContractIdEventArgs> ShowRentalContractRequested;

        public event EventHandler<RentalContractIdEventArgs> EditRentalContractRequested;

        // =========================
        // Fields
        // =========================

        private readonly TablePager _pager;

        private DataTable _contractsData;

        private bool _isPreparingFilters;

        // =========================
        // Constructor
        // =========================

        public ucRentalContracts()
        {
            InitializeComponent();

            _pager = new TablePager(table1, pagination1, label1, 8);

            table1.Columns = new ColumnCollection
            {
                new Column("RentalContractID", "Contract ID"),
                new Column("EjarContractNumber", "Ejar Number"),
                new Column("ClientName", "Client"),
                new Column("PropertyType", "Property Type"),
                new Column("PropertyReference", "Property"),
                new Column("StartDate", "Start Date"),
                new Column("EndDate", "End Date"),
                new Column("RentAmount", "Rent Amount"),
                new Column("StatusDisplay", "Status"),
            };
        }

        // =========================
        // Load
        // =========================

        private void ucRentalContracts_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            DataTable contractsTable = RentalContractLogic.GetAllRentalContracts();

            if (contractsTable == null)
            {
                _contractsData = null;

                _pager.SetData(new DataTable());

                return;
            }

            PrepareTable(contractsTable);

            _contractsData = contractsTable;

            PrepareFilters();

            ApplyFilters();
        }

        // =========================
        // Prepare Table
        // =========================

        private void PrepareTable(DataTable contractsTable)
        {
            if (!contractsTable.Columns.Contains("StatusDisplay"))
            {
                contractsTable.Columns.Add("StatusDisplay", typeof(object));
            }

            foreach (DataRow row in contractsTable.Rows)
            {
                string status = Convert.ToString(row["StatusNameEn"]);

                row["StatusDisplay"] = CreateStatusTag(status);
            }
        }

        private CellTag CreateStatusTag(string status)
        {
            TTypeMini type = TTypeMini.Default;

            switch (status)
            {
                case "Active":
                    type = TTypeMini.Success;
                    break;

                case "Completed":
                    type = TTypeMini.Primary;
                    break;

                case "Expired":
                    type = TTypeMini.Warn;
                    break;

                case "Canceled":
                    type = TTypeMini.Error;
                    break;

                case "Suspended":
                    type = TTypeMini.Info;
                    break;
            }

            return new CellTag { Text = status, Type = type };
        }

        // =========================
        // Status Filter
        // =========================

        private void PrepareFilters()
        {
            if (_contractsData == null)
                return;

            _isPreparingFilters = true;

            try
            {
                selectStatus.ClearSelect();

                FillStatusFilter();
            }
            finally
            {
                _isPreparingFilters = false;
            }
        }

        private void FillStatusFilter()
        {
            selectStatus.Items.Clear();

            var statuses = _contractsData
                .AsEnumerable()
                .Where(row =>
                    row["ContractStatusID"] != DBNull.Value && row["StatusNameEn"] != DBNull.Value
                )
                .Select(row => new
                {
                    ID = Convert.ToInt32(row["ContractStatusID"]),

                    Name = Convert.ToString(row["StatusNameEn"]),
                })
                .Distinct()
                .OrderBy(status => status.Name);

            foreach (var status in statuses)
            {
                selectStatus.Items.Add(new SelectItem(1, null, status.Name, status.ID));
            }
        }

        // =========================
        // Filters
        // =========================

        private void ApplyFilters()
        {
            if (_isPreparingFilters || _contractsData == null)
            {
                return;
            }

            IEnumerable<DataRow> rows = _contractsData.AsEnumerable();

            string searchText = txtSearch.Text.Trim();

            // Search
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                rows = rows.Where(row =>
                    ContainsText(row["RentalContractID"], searchText)
                    || ContainsText(row["EjarContractNumber"], searchText)
                    || ContainsText(row["ClientName"], searchText)
                    || ContainsText(row["PropertyReference"], searchText)
                );
            }

            // Status
            int[] statusIDs = GetSelectedStatusIDs();

            if (statusIDs.Length > 0)
            {
                rows = rows.Where(row =>
                    statusIDs.Contains(Convert.ToInt32(row["ContractStatusID"]))
                );
            }

            // Start Date
            if (StartDate.Value.HasValue)
            {
                DateTime selectedStartDate = StartDate.Value.Value.Date;

                rows = rows.Where(row =>
                    Convert.ToDateTime(row["StartDate"]).Date >= selectedStartDate
                );
            }

            // End Date
            if (EndDate.Value.HasValue)
            {
                DateTime selectedEndDate = EndDate.Value.Value.Date;

                rows = rows.Where(row =>
                    Convert.ToDateTime(row["EndDate"]).Date <= selectedEndDate
                );
            }

            DataTable filteredTable = _contractsData.Clone();

            foreach (DataRow row in rows)
            {
                filteredTable.ImportRow(row);
            }

            _pager.SetData(filteredTable);
        }

        private int[] GetSelectedStatusIDs()
        {
            if (selectStatus.SelectedValue == null || selectStatus.SelectedValue.Length == 0)
            {
                return new int[0];
            }

            return selectStatus
                .SelectedValue.Where(value => value != null)
                .Select(Convert.ToInt32)
                .ToArray();
        }

        private bool ContainsText(object value, string searchText)
        {
            if (value == null || value == DBNull.Value)
            {
                return false;
            }

            return Convert.ToString(value).IndexOf(searchText, StringComparison.OrdinalIgnoreCase)
                >= 0;
        }

        // =========================
        // Context Menu
        // =========================

        private void ShowContextMenu(int rentalContractID)
        {
            TableContextMenu.Show(
                table1,
                onView: () =>
                {
                    ShowRentalContractRequested?.Invoke(
                        this,
                        new RentalContractIdEventArgs(rentalContractID)
                    );
                },
                onEdit: () =>
                {
                    EditRentalContractRequested?.Invoke(
                        this,
                        new RentalContractIdEventArgs(rentalContractID)
                    );
                },
                onDelete: () =>
                {
                    DialogResult result = MessageBox.Show(
                        $"Are you sure you want to delete rental contract #{rentalContractID}?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result != DialogResult.Yes)
                    {
                        return;
                    }

                    if (RentalContractLogic.DeleteRentalContract(rentalContractID))
                    {
                        MessageBox.Show(
                            "Rental Contract Deleted Successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        RefreshData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "The contract could not be deleted. It may have related installments or payments.",
                            "Delete Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            );
        }

        // =========================
        // Buttons
        // =========================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddRentalContractRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnRest_Click(object sender, EventArgs e)
        {
            ResetFilters();
        }

        private void ResetFilters()
        {
            _isPreparingFilters = true;

            try
            {
                txtSearch.Clear();

                selectStatus.ClearSelect();

                StartDate.Value = null;
                EndDate.Value = null;
            }
            finally
            {
                _isPreparingFilters = false;
            }

            ApplyFilters();
        }

        // =========================
        // Table
        // =========================

        private void table1_CellClick(object sender, TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
                return;

            int rentalContractID = Convert.ToInt32(row["RentalContractID"]);

            if (e.Button == MouseButtons.Left)
            {
                ShowRentalContractRequested?.Invoke(
                    this,
                    new RentalContractIdEventArgs(rentalContractID)
                );
            }
            else if (e.Button == MouseButtons.Right)
            {
                ShowContextMenu(rentalContractID);
            }
        }

        // =========================
        // Filter Events
        // =========================

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void selectStatus_SelectedValueChanged(object sender, ObjectsEventArgs e)
        {
            ApplyFilters();
        }

        private void DateFilter_ValueChanged(object sender, DateTimeNEventArgs e)
        {
            ApplyFilters();
        }
    }
}
