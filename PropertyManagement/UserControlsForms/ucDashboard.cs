using System;
using System.Data;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement_BLL.Dashboard_BLL;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms
{
    public partial class ucDashboard : UserControl, IRefreshable
    {
        public ucDashboard()
        {
            InitializeComponent();
        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            LoadDashboardData();
        }

        private void PrepareRecentContractsTable(DataTable contractsTable)
        {
            if (!contractsTable.Columns.Contains("StatusDisplay"))
            {
                contractsTable.Columns.Add("StatusDisplay", typeof(object));
            }

            foreach (DataRow row in contractsTable.Rows)
            {
                string status = Convert.ToString(row["Status"]);

                row["StatusDisplay"] = CreateStatusTag(status);
            }

            contractsTable.Columns.Remove("Status");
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
        // Load Dashboard
        // =========================

        private void LoadDashboardData()
        {
            DataSet dashboardData = DashboardLogic.GetDashboardData();

            if (dashboardData == null || dashboardData.Tables.Count < 3)
            {
                ClearDashboard();
                return;
            }

            LoadSummary(dashboardData.Tables["Summary"]);

            DataTable recentContracts = dashboardData.Tables["RecentRentalContracts"];

            PrepareRecentContractsTable(recentContracts);

            tableRecentRentalContracts.DataSource = recentContracts;

            tableDueInstallments.DataSource = dashboardData.Tables["UpcomingInstallments"];
        }

        // =========================
        // Summary
        // =========================

        private void LoadSummary(DataTable summaryTable)
        {
            if (summaryTable == null || summaryTable.Rows.Count == 0)
            {
                ClearSummary();
                return;
            }

            DataRow row = summaryTable.Rows[0];

            lblTotalPropertiesValue.Text = Convert.ToInt32(row["TotalProperties"]).ToString();

            lblActiveRentalcontracts.Text = Convert
                .ToInt32(row["ActiveRentalContracts"])
                .ToString();

            lblActiveClientsValue.Text = Convert.ToInt32(row["ActiveClients"]).ToString();

            lblUpcomingInstallmentsValue.Text = Convert
                .ToInt32(row["UpcomingInstallments"])
                .ToString();
        }

        // =========================
        // Clear
        // =========================

        private void ClearDashboard()
        {
            ClearSummary();

            tableRecentRentalContracts.DataSource = null;
            tableDueInstallments.DataSource = null;
        }

        private void ClearSummary()
        {
            lblTotalPropertiesValue.Text = "0";
            lblActiveRentalcontracts.Text = "0";
            lblActiveClientsValue.Text = "0";
            lblUpcomingInstallmentsValue.Text = "0";
        }
    }
}
