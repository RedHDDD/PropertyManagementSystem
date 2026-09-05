using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Payments
{
    public partial class ucRentalPayments : UserControl, IRefreshable
    {
        // =========================
        // Fields
        // =========================

        private DataTable _paymentsData;
        private readonly TablePager _pager;

        // =========================
        // Constructor
        // =========================

        public ucRentalPayments()
        {
            InitializeComponent();

            _pager = new TablePager(table1, pagination1, lblRecord, 8);
        }

        // =========================
        // Load
        // =========================

        private void ucRentalPayments_Load(object sender, EventArgs e)
        {
            FillPaymentMethods();
        }

        // =========================
        // Refresh
        // =========================

        public void RefreshData()
        {
            DataTable paymentsTable = PaymentLogic.GetAllPayments();

            if (paymentsTable == null)
            {
                _paymentsData = null;

                _pager.SetData(new DataTable());

                return;
            }

            _paymentsData = paymentsTable;

            ApplyFilters();
        }

        // =========================
        // Payment Methods
        // =========================

        private void FillPaymentMethods()
        {
            selectMethods.Items.Clear();

            DataTable methodsTable = PaymentMethodLogic.GetAllPaymentMethods();

            if (methodsTable == null)
                return;

            foreach (DataRow row in methodsTable.Rows)
            {
                string methodName = Convert.ToString(row["PaymentMethodNameEn"]);

                selectMethods.Items.Add(new SelectItem(1, null, methodName, methodName));
            }
        }

        // =========================
        // Filters
        // =========================

        private void ApplyFilters()
        {
            if (_paymentsData == null)
                return;

            var rows = _paymentsData.AsEnumerable();

            string searchText = txtSearch.Text.Trim();

            // Search
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                rows = rows.Where(row =>
                    row["Payment ID"].ToString().Contains(searchText)
                    || row["Client"]
                        .ToString()
                        .IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                    || row["Contract"]
                        .ToString()
                        .IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                    || row["Installment"].ToString().Contains(searchText)
                    || row["Reference No."]
                        .ToString()
                        .IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0
                );
            }

            // Payment Method
            if (selectMethods.SelectedValue != null && selectMethods.SelectedValue.Length > 0)
            {
                string[] selectedMethods = selectMethods
                    .SelectedValue.Where(value => value != null)
                    .Select(value => value.ToString())
                    .ToArray();

                rows = rows.Where(row =>
                    selectedMethods.Contains(
                        row["Payment Method"].ToString(),
                        StringComparer.OrdinalIgnoreCase
                    )
                );
            }

            // Start Date
            if (dtpStart.Value.HasValue)
            {
                DateTime startDate = dtpStart.Value.Value.Date;

                rows = rows.Where(row => Convert.ToDateTime(row["Payment Date"]).Date >= startDate);
            }

            // End Date
            if (dtpEnd.Value.HasValue)
            {
                DateTime endDate = dtpEnd.Value.Value.Date;

                rows = rows.Where(row => Convert.ToDateTime(row["Payment Date"]).Date <= endDate);
            }

            // Result
            DataTable filteredTable;

            if (rows.Any())
            {
                filteredTable = rows.CopyToDataTable();
            }
            else
            {
                filteredTable = _paymentsData.Clone();
            }

            _pager.SetData(filteredTable);
        }

        // =========================
        // Reset
        // =========================

        private void ResetFilters()
        {
            txtSearch.Clear();

            selectMethods.ClearSelect();

            dtpStart.Value = null;
            dtpEnd.Value = null;

            ApplyFilters();
        }

        // =========================
        // Buttons
        // =========================

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetFilters();
        }

        // =========================
        // Filter Events
        // =========================

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void selectMethods_SelectedValueChanged(object sender, ObjectsEventArgs e)
        {
            ApplyFilters();
        }

        private void DateFilter_ValueChanged(object sender, DateTimeNEventArgs e)
        {
            ApplyFilters();
        }

        // =========================
        // Other Events
        // =========================

        private void lblTitle_Click(object sender, EventArgs e) { }
    }
}
