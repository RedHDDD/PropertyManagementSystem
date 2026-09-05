using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms
{
    public partial class ucSaleContracts : UserControl, IRefreshable
    {
        public class SaleContractIdEventArgs : EventArgs
        {
            public int SaleContractID { get; }

            public SaleContractIdEventArgs(int saleContractID)
            {
                SaleContractID = saleContractID;
            }
        }

        // =========================
        // Events
        // =========================

        public event EventHandler AddSaleContractRequested;

        public event EventHandler<SaleContractIdEventArgs> ShowSaleContractRequested;

        public event EventHandler<SaleContractIdEventArgs> EditSaleContractRequested;

        // =========================
        // Fields
        // =========================

        private readonly TablePager _pager;

        private DataTable _contractsData;

        private bool _isPreparingFilters;

        // =========================
        // Constructor
        // =========================

        public ucSaleContracts()
        {
            InitializeComponent();

            _pager = new TablePager(table1, pagination1, label1, 6);

            table1.Columns = new ColumnCollection
            {
                new Column("SaleContractID", "Contract ID"),
                new Column("BrokerageContractNumber", "Brokerage Number"),
                new Column("ClientName", "Client"),
                new Column("PropertyType", "Property Type"),
                new Column("PropertyReference", "Property"),
                new Column("SaleDate", "Sale Date"),
                new Column("SalePrice", "Sale Price"),
                new Column("PaymentMethodNameEn", "Payment Method"),
                new Column("StatusDisplay", "Status"),
            };

            WireEvents();
        }

        // =========================
        // Events
        // =========================

        private void WireEvents()
        {
            Load -= ucSaleContracts_Load;

            Load += ucSaleContracts_Load;

            btnAdd.Click -= btnAdd_Click;

            btnAdd.Click += btnAdd_Click;

            btnReset.Click -= btnReset_Click;

            btnReset.Click += btnReset_Click;

            txtSearch.TextChanged -= txtSearch_TextChanged;

            txtSearch.TextChanged += txtSearch_TextChanged;

            selectStatus.SelectedValueChanged -= selectStatus_SelectedValueChanged;

            selectStatus.SelectedValueChanged += selectStatus_SelectedValueChanged;

            dtpStart.ValueChanged -= DateFilter_ValueChanged;

            dtpStart.ValueChanged += DateFilter_ValueChanged;

            dtpEnd.ValueChanged -= DateFilter_ValueChanged;

            dtpEnd.ValueChanged += DateFilter_ValueChanged;

            table1.CellClick -= table1_CellClick;

            table1.CellClick += table1_CellClick;
        }

        // =========================
        // Load
        // =========================

        private void ucSaleContracts_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            DataTable contractsTable = SaleContractLogic.GetAllSaleContracts();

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
        // Table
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
        // Filters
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
                .GroupBy(status => status.ID)
                .Select(group => group.First())
                .OrderBy(status => status.Name);

            foreach (var status in statuses)
            {
                selectStatus.Items.Add(new SelectItem(1, null, status.Name, status.ID));
            }
        }

        private void ApplyFilters()
        {
            if (_isPreparingFilters || _contractsData == null)
            {
                return;
            }

            IEnumerable<DataRow> rows = _contractsData.AsEnumerable();

            string searchText = txtSearch.Text.Trim();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                rows = rows.Where(row =>
                    ContainsText(row["SaleContractID"], searchText)
                    || ContainsText(row["BrokerageContractNumber"], searchText)
                    || ContainsText(row["TransferReferenceNumber"], searchText)
                    || ContainsText(row["ClientName"], searchText)
                    || ContainsText(row["PropertyReference"], searchText)
                );
            }

            int[] statusIDs = GetSelectedStatusIDs();

            if (statusIDs.Length > 0)
            {
                rows = rows.Where(row =>
                    statusIDs.Contains(Convert.ToInt32(row["ContractStatusID"]))
                );
            }

            if (dtpStart.Value.HasValue)
            {
                DateTime start = dtpStart.Value.Value.Date;

                rows = rows.Where(row => Convert.ToDateTime(row["SaleDate"]).Date >= start);
            }

            if (dtpEnd.Value.HasValue)
            {
                DateTime end = dtpEnd.Value.Value.Date;

                rows = rows.Where(row => Convert.ToDateTime(row["SaleDate"]).Date <= end);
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

        private void ShowContextMenu(int saleContractID)
        {
            TableContextMenu.Show(
                table1,
                onView: () =>
                {
                    ShowSaleContractRequested?.Invoke(
                        this,
                        new SaleContractIdEventArgs(saleContractID)
                    );
                },
                onEdit: () =>
                {
                    EditSaleContractRequested?.Invoke(
                        this,
                        new SaleContractIdEventArgs(saleContractID)
                    );
                },
                onDelete: () =>
                {
                    DialogResult result = MessageBox.Show(
                        $"Are you sure you want to delete Sale Contract #{saleContractID}?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                    );

                    if (result != DialogResult.Yes)
                    {
                        return;
                    }

                    if (SaleContractLogic.DeleteSaleContract(saleContractID))
                    {
                        MessageBox.Show(
                            "Sale Contract Deleted Successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        RefreshData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Sale Contract could not be deleted.",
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
            AddSaleContractRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            _isPreparingFilters = true;

            try
            {
                txtSearch.Clear();

                selectStatus.ClearSelect();

                dtpStart.Value = null;
                dtpEnd.Value = null;
            }
            finally
            {
                _isPreparingFilters = false;
            }

            ApplyFilters();
        }

        // =========================
        // Table Events
        // =========================

        private void table1_CellClick(object sender, TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
            {
                return;
            }

            int saleContractID = Convert.ToInt32(row["SaleContractID"]);

            if (e.Button == MouseButtons.Left)
            {
                ShowSaleContractRequested?.Invoke(
                    this,
                    new SaleContractIdEventArgs(saleContractID)
                );
            }
            else if (e.Button == MouseButtons.Right)
            {
                ShowContextMenu(saleContractID);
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
