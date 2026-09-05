using System;
using System.Data;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Clients
{
    public partial class ucClientShowInfo : UserControl
    {
        private readonly int _clientID;
        private ClientLogic _client;
        private readonly TablePager _pager;

        public ucClientShowInfo(ucClients.ClientIdEventArgs e)
        {
            InitializeComponent();

            _clientID = e.ClientID;

            _pager = new TablePager(tableContracts, paginationContracts, lblContractsRecord, 8);

            tableContracts.Columns = new ColumnCollection
            {
                new Column("ContractID", "Contract ID"),
                new Column("ContractType", "Type"),
                new Column("ContractDate", "Date"),
                new Column("EndDate", "End Date"),
                new Column("Amount", "Amount"),
                new Column("StatusDisplay", "Status"),
            };
        }

        public void ResetAllFields()
        {
            _client = null;

            lblName.Text = "???";
            lblID_AddedDate.Text = "???";

            tagStatus.Text = "???";
            tagStatus.Type = TTypeMini.Error;

            lblActiveRentalContractsValue.Text = "0";
            lblActiveSaleContractsValue.Text = "0";
            lblTotalPaidValue.Text = "SAR 0";
            lblOutstandingValue.Text = "SAR 0";

            lblCountry.Text = "???";
            lblNationalNoValue.Text = "???";
            lblDateOfBirth.Text = "???";
            lblGenderValue.Text = "???";

            lblPhoneValue.Text = "???";
            lblEmailValue.Text = "???";

            btnCopyPhone.Enabled = false;
            btnEmailCopy.Enabled = false;

            pictureCountryFlag.CancelAsync();
            pictureCountryFlag.Image = null;

            _pager.SetData(new DataTable());
        }

        private void PrepareContractsTable(DataTable contractsTable)
        {
            if (!contractsTable.Columns.Contains("StatusDisplay"))
            {
                contractsTable.Columns.Add("StatusDisplay", typeof(object));
            }

            foreach (DataRow row in contractsTable.Rows)
            {
                string status = row["StatusNameEn"].ToString();

                TTypeMini type;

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

                    default:
                        type = TTypeMini.Default;
                        break;
                }

                row["StatusDisplay"] = new CellTag { Text = status, Type = type };
            }
        }

        private void LoadInformation(ClientLogic client)
        {
            lblName.Text = string.IsNullOrWhiteSpace(client.MiddleName)
                ? $"{client.FirstName} {client.LastName}"
                : $"{client.FirstName} {client.MiddleName} {client.LastName}";

            lblID_AddedDate.Text =
                $"Client ID : {client.ClientID}   |   Added {client.CreatedAt:dd MMMM yyyy}";

            tagStatus.Text = client.IsActive ? "Active" : "Inactive";
            tagStatus.Type = client.IsActive ? TTypeMini.Success : TTypeMini.Error;

            lblNationalNoValue.Text = string.IsNullOrWhiteSpace(client.NationalNo)
                ? "N/A"
                : client.NationalNo;

            lblDateOfBirth.Text = client.DateOfBirth.HasValue
                ? client.DateOfBirth.Value.ToString("dd MMM yyyy")
                : "N/A";

            if (client.Gender == ClientLogic.enGender.Male)
            {
                lblGenderValue.Text = "Male";
            }
            else if (client.Gender == ClientLogic.enGender.Female)
            {
                lblGenderValue.Text = "Female";
            }
            else
            {
                lblGenderValue.Text = "N/A";
            }

            lblPhoneValue.Text = string.IsNullOrWhiteSpace(client.PhoneNumber)
                ? "N/A"
                : client.PhoneNumber;

            lblEmailValue.Text = string.IsNullOrWhiteSpace(client.Email) ? "N/A" : client.Email;

            btnCopyPhone.Enabled = !string.IsNullOrWhiteSpace(client.PhoneNumber);
            btnEmailCopy.Enabled = !string.IsNullOrWhiteSpace(client.Email);

            CountryLogic country = CountryLogic.Find(client.NationalityCountryID);

            pictureCountryFlag.CancelAsync();
            pictureCountryFlag.Image = null;

            if (country != null)
            {
                lblCountry.Text = country.CountryNameEn;

                if (!string.IsNullOrWhiteSpace(country.CountryCode))
                {
                    pictureCountryFlag.LoadAsync(
                        $"https://flagcdn.com/w40/{country.CountryCode.ToLower()}.png"
                    );
                }
            }
            else
            {
                lblCountry.Text = "Unknown";
            }

            lblActiveRentalContractsValue.Text = ClientLogic
                .CountActiveRentalContractsToClient(_clientID)
                .ToString();

            lblActiveSaleContractsValue.Text = ClientLogic
                .CountActiveSaleContractsToClient(_clientID)
                .ToString();

            decimal totalPaid = ClientLogic.GetTotalRentalPaidToClient(_clientID);
            decimal outstanding = ClientLogic.GetRentalOutstandingToClient(_clientID);

            lblTotalPaidValue.Text = $"SAR {totalPaid:N2}";
            lblOutstandingValue.Text = $"SAR {outstanding:N2}";

            DataTable contractsTable = ClientLogic.GetAllContractsToClient(_clientID);

            PrepareContractsTable(contractsTable);

            _pager.SetData(contractsTable);

            tableContracts.Refresh();
        }

        private void LoadClientInformation()
        {
            _client = ClientLogic.Find(_clientID);

            if (_client == null)
            {
                MessageBox.Show(
                    $"No Client was found with ID {_clientID}.",
                    "Client Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ResetAllFields();
                return;
            }

            LoadInformation(_client);
        }

        private void ucClientShowInfo_Load(object sender, EventArgs e)
        {
            LoadClientInformation();
        }

        private void btnCopyPhone_Click(object sender, EventArgs e)
        {
            if (_client == null)
                return;

            if (string.IsNullOrWhiteSpace(_client.PhoneNumber))
                return;

            Clipboard.SetText(_client.PhoneNumber);

            NotificationAntdUIStyle.Show((Form)FindForm(), "Phone Number Copied!", "Success");
        }

        private void btnEmailCopy_Click(object sender, EventArgs e)
        {
            if (_client == null)
                return;

            if (string.IsNullOrWhiteSpace(_client.Email))
                return;

            Clipboard.SetText(_client.Email);

            NotificationAntdUIStyle.Show((Form)FindForm(), "Email Copied!", "Success");
        }

        private void lblNationalNoValue_Click(object sender, EventArgs e) { }

        private void pictureCountryFlag_Click(object sender, EventArgs e) { }

        private void lblCountry_Click(object sender, EventArgs e) { }

        private void panel6_Click(object sender, EventArgs e) { }
    }
}
