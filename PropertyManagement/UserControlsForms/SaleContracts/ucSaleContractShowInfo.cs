using System;
using System.Data;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;

namespace PropertyManagement.UserControlsForms.SaleContracts
{
    public partial class ucSaleContractShowInfo : UserControl
    {
        private readonly int _saleContractID;

        public ucSaleContractShowInfo(ucSaleContracts.SaleContractIdEventArgs e)
        {
            InitializeComponent();

            _saleContractID = e.SaleContractID;
        }

        // =========================
        // Reset
        // =========================

        private void ResetAllFields()
        {
            lblName.Text = "???";

            lblID_AddedDate.Text = "???";

            lblSalePriceValue.Text = "SAR 0.00";

            lblDownPaymentValue.Text = "SAR 0.00";

            lblPaymentMethodValue.Text = "N/A";

            lblContractIDValue.Text = "N/A";

            lblClientValue.Text = "N/A";

            lblPropertyTypeValue.Text = "N/A";

            lblPropertyUnitValue.Text = "N/A";

            lblOwnerValue.Text = "N/A";

            lblBrokerageContractNumberValue.Text = "N/A";

            lblTransferReferenceNumberValue.Text = "N/A";

            lblLastUpdatedValue.Text = "N/A";

            lblNotes.Text = "N/A";

            tagStatusOfContract.Text = "N/A";

            tagStatusOfContract.Type = TTypeMini.Default;

            SetOptionalLabel("lblSaleDateValue", "N/A");
        }

        // =========================
        // Load Information
        // =========================

        private void LoadInformation()
        {
            DataTable table = SaleContractLogic.GetSaleContractDisplayInfo(_saleContractID);

            if (table == null || table.Rows.Count == 0)
            {
                MessageBox.Show(
                    $"Sale Contract #{_saleContractID} was not found.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            DataRow row = table.Rows[0];

            decimal salePrice = Convert.ToDecimal(row["SalePrice"]);

            decimal downPayment =
                row["DownPayment"] == DBNull.Value ? 0m : Convert.ToDecimal(row["DownPayment"]);

            DateTime saleDate = Convert.ToDateTime(row["SaleDate"]);

            DateTime createdAt = Convert.ToDateTime(row["CreatedAt"]);

            DateTime? updatedAt =
                row["UpdatedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(row["UpdatedAt"]);

            string ownerName =
                row["OwnerName"] == DBNull.Value
                    ? "Unknown Owner"
                    : Convert.ToString(row["OwnerName"]);

            string ownerID =
                row["OwnerID"] == DBNull.Value ? "N/A" : Convert.ToString(row["OwnerID"]);

            lblName.Text = ownerName;

            lblID_AddedDate.Text =
                $"Owner ID : {ownerID}                 Added {createdAt:dd MMM yyyy}";

            lblSalePriceValue.Text = $"SAR {salePrice:N2}";

            lblDownPaymentValue.Text = $"SAR {downPayment:N2}";

            lblPaymentMethodValue.Text = Convert.ToString(row["PaymentMethodNameEn"]);

            lblContractIDValue.Text = _saleContractID.ToString();

            lblClientValue.Text = Convert.ToString(row["ClientName"]);

            lblPropertyTypeValue.Text = Convert.ToString(row["PropertyType"]);

            lblPropertyUnitValue.Text = Convert.ToString(row["PropertyReference"]);

            lblOwnerValue.Text = ownerName;

            lblBrokerageContractNumberValue.Text =
                row["BrokerageContractNumber"] == DBNull.Value
                    ? "N/A"
                    : Convert.ToString(row["BrokerageContractNumber"]);

            lblTransferReferenceNumberValue.Text =
                row["TransferReferenceNumber"] == DBNull.Value
                    ? "N/A"
                    : Convert.ToString(row["TransferReferenceNumber"]);

            lblLastUpdatedValue.Text = updatedAt.HasValue
                ? updatedAt.Value.ToString("dd MMM yyyy")
                : "Not Updated";

            lblNotes.Text =
                row["Notes"] == DBNull.Value
                || string.IsNullOrWhiteSpace(Convert.ToString(row["Notes"]))
                    ? "No Notes"
                    : Convert.ToString(row["Notes"]);

            SetOptionalLabel("lblSaleDateValue", saleDate.ToString("dd MMM yyyy"));

            LoadStatus(Convert.ToString(row["StatusNameEn"]));
        }

        // =========================
        // Status
        // =========================

        private void LoadStatus(string status)
        {
            tagStatusOfContract.Text = status;

            switch (status)
            {
                case "Active":

                    tagStatusOfContract.Type = TTypeMini.Success;

                    break;

                case "Completed":

                    tagStatusOfContract.Type = TTypeMini.Primary;

                    break;

                case "Expired":

                    tagStatusOfContract.Type = TTypeMini.Warn;

                    break;

                case "Canceled":

                    tagStatusOfContract.Type = TTypeMini.Error;

                    break;

                case "Suspended":

                    tagStatusOfContract.Type = TTypeMini.Info;

                    break;

                default:

                    tagStatusOfContract.Type = TTypeMini.Default;

                    break;
            }
        }

        // =========================
        // Optional Controls
        // =========================

        private void SetOptionalLabel(string controlName, string text)
        {
            Control[] controls = Controls.Find(controlName, true);

            if (controls.Length == 0)
                return;

            AntdUI.Label label = controls[0] as AntdUI.Label;

            if (label != null)
            {
                label.Text = text;
            }
        }

        // =========================
        // Load
        // =========================

        private void ucSaleContractShowInfo_Load(object sender, EventArgs e)
        {
            ResetAllFields();

            LoadInformation();
        }

        private void label4_Click(object sender, EventArgs e) { }

        private void label24_Click(object sender, EventArgs e) { }

        private void label18_Click(object sender, EventArgs e) { }
    }
}
