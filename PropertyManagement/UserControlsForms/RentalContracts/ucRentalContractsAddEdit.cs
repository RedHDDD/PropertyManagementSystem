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
    public partial class ucRentalContractsAddEdit : UserControl
    {
        private enum enPropertyType
        {
            None,
            Complete,
            Residential,
            Commercial,
        }

        private readonly int? _rentalContractID;
        private RentalContractLogic _contract;

        private enPropertyType _selectedPropertyType = enPropertyType.None;

        private DataTable _propertiesTable;
        private DataTable _residentialUnitsTable;
        private DataTable _commercialUnitsTable;

        private bool _propertyStepCompleted = false;

        private bool _installmentRiskAccepted = false;

        public event EventHandler BackToRentalContractsRequested;

        public ucRentalContractsAddEdit()
        {
            InitializeComponent();

            _rentalContractID = null;
        }

        public ucRentalContractsAddEdit(int rentalContractID)
        {
            InitializeComponent();

            _rentalContractID = rentalContractID;
        }

        // =========================
        // Prepare Page
        // =========================

        private void PreparePage()
        {
            _selectedPropertyType = enPropertyType.None;
            _propertyStepCompleted = false;
            _installmentRiskAccepted = false;

            tabControl1.SelectedTab = tabPage1;

            LoadPropertiesData();
            FillClients();
            FillContractStatuses();

            if (_rentalContractID.HasValue)
            {
                LoadContractForEdit();
            }
            else
            {
                PrepareAddMode();
            }
        }

        private void PrepareAddMode()
        {
            _contract = null;

            gbSelectedProperty.Enabled = false;

            selectCompleteProperty.Enabled = false;
            selectProperty.Enabled = false;

            selectCompleteProperty.Items.Clear();
            selectProperty.Items.Clear();

            selectCompleteProperty.SelectedIndex = -1;
            selectProperty.SelectedIndex = -1;

            rbComplete.Checked = false;
            rbResidential.Checked = false;
            rbCommercial.Checked = false;

            selectClient.SelectedIndex = -1;
            selectContractStatus.SelectedIndex = -1;

            StartDate.Value = null;
            EndDate.Value = null;

            inEjarContractNumber.Clear();
            inRentAmount.Clear();
            inInstallmentsCount.Clear();
            inSecurityDeposit.Clear();
            inNotes.Clear();

            inInstallmentsCount.Enabled = false;
        }

        private void LoadContractForEdit()
        {
            if (!_rentalContractID.HasValue)
                return;

            _contract = RentalContractLogic.Find(_rentalContractID.Value);

            if (_contract == null)
            {
                MessageBox.Show(
                    $"Rental Contract #{_rentalContractID.Value} was not found.",
                    "Contract Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                BackToRentalContractsRequested?.Invoke(this, EventArgs.Empty);

                return;
            }

            LoadPropertyForEdit();

            selectClient.SelectedValue = _contract.ClientID;

            selectContractStatus.SelectedValue = _contract.ContractStatusID;

            inEjarContractNumber.Text = _contract.EjarContractNumber ?? string.Empty;

            StartDate.Value = _contract.StartDate;

            EndDate.Value = _contract.EndDate;

            inRentAmount.Text = _contract.RentAmount.ToString();

            inSecurityDeposit.Text = _contract.SecurityDeposit.HasValue
                ? _contract.SecurityDeposit.Value.ToString()
                : string.Empty;

            inNotes.Text = _contract.Notes ?? string.Empty;

            UpdateInstallmentsState();

            inInstallmentsCount.Text = _contract.InstallmentsCount.ToString();

            StartDate.Enabled = false;
            EndDate.Enabled = false;
            inRentAmount.Enabled = false;
            inInstallmentsCount.Enabled = false;

            _installmentRiskAccepted = true;
            _propertyStepCompleted = true;
        }

        private void LoadPropertyForEdit()
        {
            if (_contract.PropertyID.HasValue)
            {
                _selectedPropertyType = enPropertyType.Complete;

                rbComplete.Checked = true;

                PreparePropertySelectors();

                selectCompleteProperty.SelectedValue = _contract.PropertyID.Value;

                selectProperty.Enabled = false;

                return;
            }

            if (_contract.ResidentialPropertyID.HasValue)
            {
                _selectedPropertyType = enPropertyType.Residential;

                rbResidential.Checked = true;

                PreparePropertySelectors();

                int? parentPropertyID = GetResidentialParentPropertyID(
                    _contract.ResidentialPropertyID.Value
                );

                if (!parentPropertyID.HasValue)
                {
                    MessageBox.Show(
                        "The parent property for this residential unit could not be found.",
                        "Property Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                selectCompleteProperty.SelectedValue = parentPropertyID.Value;

                selectProperty.Items.Clear();

                FillUnits(parentPropertyID.Value);

                selectProperty.SelectedValue = _contract.ResidentialPropertyID.Value;

                return;
            }

            if (_contract.CommercialPropertyID.HasValue)
            {
                _selectedPropertyType = enPropertyType.Commercial;

                rbCommercial.Checked = true;

                PreparePropertySelectors();

                int? parentPropertyID = GetCommercialParentPropertyID(
                    _contract.CommercialPropertyID.Value
                );

                if (!parentPropertyID.HasValue)
                {
                    MessageBox.Show(
                        "The parent property for this commercial unit could not be found.",
                        "Property Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                selectCompleteProperty.SelectedValue = parentPropertyID.Value;

                selectProperty.Items.Clear();

                FillUnits(parentPropertyID.Value);

                selectProperty.SelectedValue = _contract.CommercialPropertyID.Value;
            }
        }

        private int? GetResidentialParentPropertyID(int residentialPropertyID)
        {
            if (_residentialUnitsTable == null)
                return null;

            DataRow row = _residentialUnitsTable
                .AsEnumerable()
                .FirstOrDefault(r =>
                    Convert.ToInt32(r["ResidentialPropertyID"]) == residentialPropertyID
                );

            if (row == null || row["PropertyID"] == DBNull.Value)
                return null;

            return Convert.ToInt32(row["PropertyID"]);
        }

        private int? GetCommercialParentPropertyID(int commercialPropertyID)
        {
            if (_commercialUnitsTable == null)
                return null;

            DataRow row = _commercialUnitsTable
                .AsEnumerable()
                .FirstOrDefault(r =>
                    Convert.ToInt32(r["CommercialPropertyID"]) == commercialPropertyID
                );

            if (row == null || row["PropertyID"] == DBNull.Value)
                return null;

            return Convert.ToInt32(row["PropertyID"]);
        }

        private void LoadPropertiesData()
        {
            _propertiesTable = PropertyLogic.GetAllProperties();

            _residentialUnitsTable =
                ResidentialPropertyDetailLogic.GetAllResidentialPropertyDetails();

            _commercialUnitsTable = CommercialPropertyDetailLogic.GetAllCommercialPropertyDetails();

            if (_propertiesTable == null)
                _propertiesTable = new DataTable();

            if (_residentialUnitsTable == null)
                _residentialUnitsTable = new DataTable();

            if (_commercialUnitsTable == null)
                _commercialUnitsTable = new DataTable();
        }

        // =========================
        // Property Type
        // =========================

        private void PropertyType_CheckedChanged(object sender, BoolEventArgs e)
        {
            if (sender == rbComplete && rbComplete.Checked)
            {
                _selectedPropertyType = enPropertyType.Complete;
            }
            else if (sender == rbResidential && rbResidential.Checked)
            {
                _selectedPropertyType = enPropertyType.Residential;
            }
            else if (sender == rbCommercial && rbCommercial.Checked)
            {
                _selectedPropertyType = enPropertyType.Commercial;
            }
            else
            {
                return;
            }

            _propertyStepCompleted = false;

            PreparePropertySelectors();
        }

        private void PreparePropertySelectors()
        {
            gbSelectedProperty.Enabled = true;

            selectCompleteProperty.Items.Clear();
            selectProperty.Items.Clear();

            selectCompleteProperty.SelectedIndex = -1;
            selectProperty.SelectedIndex = -1;

            selectCompleteProperty.Enabled = true;
            selectProperty.Enabled = false;

            FillCompleteProperties();
        }

        // =========================
        // Parent Property Select
        // =========================

        private void FillCompleteProperties()
        {
            if (_propertiesTable == null || !_propertiesTable.Columns.Contains("PropertyID"))
                return;

            HashSet<int> allowedPropertyIDs = GetAllowedPropertyIDs();

            foreach (DataRow row in _propertiesTable.Rows)
            {
                int propertyID = Convert.ToInt32(row["PropertyID"]);

                if (
                    _selectedPropertyType != enPropertyType.Complete
                    && !allowedPropertyIDs.Contains(propertyID)
                )
                {
                    continue;
                }

                string title = GetPropertyTitle(row);

                selectCompleteProperty.Items.Add(
                    new SelectItem(1, null, $"#{propertyID} - {title}", propertyID)
                );
            }
        }

        private HashSet<int> GetAllowedPropertyIDs()
        {
            HashSet<int> propertyIDs = new HashSet<int>();

            DataTable unitsTable = null;

            if (_selectedPropertyType == enPropertyType.Residential)
                unitsTable = _residentialUnitsTable;

            if (_selectedPropertyType == enPropertyType.Commercial)
                unitsTable = _commercialUnitsTable;

            if (unitsTable == null || !unitsTable.Columns.Contains("PropertyID"))
                return propertyIDs;

            foreach (DataRow row in unitsTable.Rows)
            {
                if (row["PropertyID"] == DBNull.Value)
                    continue;

                propertyIDs.Add(Convert.ToInt32(row["PropertyID"]));
            }

            return propertyIDs;
        }

        private string GetPropertyTitle(DataRow row)
        {
            if (
                row.Table.Columns.Contains("Title")
                && row["Title"] != DBNull.Value
                && !string.IsNullOrWhiteSpace(row["Title"].ToString())
            )
            {
                return row["Title"].ToString();
            }

            return "Property";
        }

        // =========================
        // Unit Select
        // =========================

        private void selectCompleteProperty_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            _propertyStepCompleted = false;

            selectProperty.Items.Clear();

            selectProperty.SelectedIndex = -1;
            selectProperty.Enabled = false;

            if (_selectedPropertyType == enPropertyType.Complete)
                return;

            if (selectCompleteProperty.SelectedValue == null)
                return;

            int propertyID = Convert.ToInt32(selectCompleteProperty.SelectedValue);

            FillUnits(propertyID);
        }

        private void FillUnits(int propertyID)
        {
            DataTable unitsTable;

            string idColumn;
            string unitType;

            if (_selectedPropertyType == enPropertyType.Residential)
            {
                unitsTable = _residentialUnitsTable;

                idColumn = "ResidentialPropertyID";
                unitType = "Residential Unit";
            }
            else if (_selectedPropertyType == enPropertyType.Commercial)
            {
                unitsTable = _commercialUnitsTable;

                idColumn = "CommercialPropertyID";
                unitType = "Commercial Unit";
            }
            else
            {
                return;
            }

            if (
                !unitsTable.Columns.Contains("PropertyID") || !unitsTable.Columns.Contains(idColumn)
            )
            {
                return;
            }

            foreach (DataRow row in unitsTable.Rows)
            {
                if (
                    row["PropertyID"] == DBNull.Value
                    || Convert.ToInt32(row["PropertyID"]) != propertyID
                )
                {
                    continue;
                }

                int unitID = Convert.ToInt32(row[idColumn]);

                string displayText = BuildUnitDisplayText(row, unitID, unitType);

                selectProperty.Items.Add(new SelectItem(1, null, displayText, unitID));
            }

            selectProperty.Enabled = selectProperty.Items.Count > 0;
        }

        private string BuildUnitDisplayText(DataRow row, int unitID, string unitType)
        {
            if (
                row.Table.Columns.Contains("Title")
                && row["Title"] != DBNull.Value
                && !string.IsNullOrWhiteSpace(row["Title"].ToString())
            )
            {
                return $"{unitType} #{unitID} - {row["Title"]}";
            }

            return $"{unitType} #{unitID}";
        }

        // =========================
        // Property Validation
        // =========================

        private bool ValidatePropertySelection()
        {
            if (_selectedPropertyType == enPropertyType.None)
            {
                MessageBox.Show(
                    "Please select a property type first.",
                    "Property Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (selectCompleteProperty.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a property.",
                    "Property Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (
                (
                    _selectedPropertyType == enPropertyType.Residential
                    || _selectedPropertyType == enPropertyType.Commercial
                )
                && selectProperty.SelectedValue == null
            )
            {
                MessageBox.Show(
                    "Please select the property unit.",
                    "Unit Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!ValidatePropertySelection())
                return;

            _propertyStepCompleted = true;

            tabControl1.SelectedTab = tabPage2;
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != tabPage2)
                return;

            if (_propertyStepCompleted)
                return;

            e.Cancel = true;

            MessageBox.Show(
                "Please select a property before entering contract information.",
                "Property Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        // =========================
        // Clients
        // =========================

        private void FillClients()
        {
            selectClient.Items.Clear();

            DataTable clientsTable = ClientLogic.GetAllClients();

            if (clientsTable == null)
                return;

            foreach (DataRow row in clientsTable.Rows)
            {
                if (
                    clientsTable.Columns.Contains("IsActive") && !Convert.ToBoolean(row["IsActive"])
                )
                {
                    continue;
                }

                int clientID = Convert.ToInt32(row["ClientID"]);

                string firstName = row["FirstName"].ToString();

                string middleName =
                    row["MiddleName"] == DBNull.Value ? string.Empty : row["MiddleName"].ToString();

                string lastName = row["LastName"].ToString();

                string fullName = $"{firstName} {middleName} {lastName}".Replace("  ", " ").Trim();

                selectClient.Items.Add(
                    new SelectItem(1, null, $"#{clientID} - {fullName}", clientID)
                );
            }
        }

        // =========================
        // Contract Status
        // =========================

        private void FillContractStatuses()
        {
            selectContractStatus.Items.Clear();

            DataTable statusTable = ContractStatusLogic.GetAllContractStatuses();

            if (statusTable == null)
                return;

            foreach (DataRow row in statusTable.Rows)
            {
                selectContractStatus.Items.Add(
                    new SelectItem(
                        1,
                        null,
                        row["StatusNameEn"].ToString(),
                        Convert.ToInt32(row["ContractStatusID"])
                    )
                );
            }
        }

        // =========================
        // Dates / Installments
        // =========================

        private void RentalDates_ValueChanged(object sender, DateTimeNEventArgs e)
        {
            _installmentRiskAccepted = false;

            UpdateInstallmentsState();
        }

        private void UpdateInstallmentsState()
        {
            bool datesReady =
                StartDate.Value.HasValue
                && EndDate.Value.HasValue
                && EndDate.Value.Value.Date > StartDate.Value.Value.Date;

            inInstallmentsCount.Enabled = datesReady;

            if (!datesReady)
                inInstallmentsCount.Clear();
        }

        private int GetRentalMonths(DateTime startDate, DateTime endDate)
        {
            int months = (endDate.Year - startDate.Year) * 12 + endDate.Month - startDate.Month;

            if (endDate.Day > startDate.Day)
                months++;

            if (months <= 0)
                months = 1;

            return months;
        }

        private void inInstallmentsCount_TextChanged(object sender, EventArgs e)
        {
            _installmentRiskAccepted = false;
        }

        private void inInstallmentsCount_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(inInstallmentsCount.Text))
                return;

            ValidateInstallmentsCount();
        }

        private bool ValidateInstallmentsCount()
        {
            if (!StartDate.Value.HasValue || !EndDate.Value.HasValue)
            {
                MessageBox.Show(
                    "Please select Start Date and End Date first.",
                    "Dates Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                inInstallmentsCount.Clear();

                return false;
            }

            DateTime startDate = StartDate.Value.Value.Date;

            DateTime endDate = EndDate.Value.Value.Date;

            if (endDate <= startDate)
            {
                MessageBox.Show(
                    "End Date must be after Start Date.",
                    "Invalid Contract Period",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                inInstallmentsCount.Clear();

                return false;
            }

            byte installmentsCount;

            if (
                !byte.TryParse(inInstallmentsCount.Text.Trim(), out installmentsCount)
                || installmentsCount <= 0
            )
            {
                MessageBox.Show(
                    "Installments count must be a number between 1 and 255.",
                    "Invalid Installments",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                inInstallmentsCount.Clear();

                return false;
            }

            int rentalMonths = GetRentalMonths(startDate, endDate);

            if (installmentsCount <= rentalMonths)
                return true;

            if (_installmentRiskAccepted)
                return true;

            DialogResult result = MessageBox.Show(
                $"The rental period is approximately {rentalMonths} month(s), "
                    + $"but you entered {installmentsCount} installments.\n\n"
                    + "This means the number of installments is greater than the contract period.\n\n"
                    + "Do you want to keep this value anyway?",
                "Installments Warning",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                _installmentRiskAccepted = true;

                return true;
            }

            inInstallmentsCount.Clear();
            inInstallmentsCount.Focus();

            return false;
        }

        // =========================
        // Contract Validation
        // =========================

        private bool ValidateContractInformation(
            out decimal rentAmount,
            out byte installmentsCount,
            out decimal? securityDeposit
        )
        {
            rentAmount = 0m;
            installmentsCount = 0;
            securityDeposit = null;

            if (!_propertyStepCompleted || !ValidatePropertySelection())
            {
                tabControl1.SelectedTab = tabPage1;

                return false;
            }

            if (selectClient.SelectedValue == null)
            {
                MessageBox.Show(
                    "Client is required.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!StartDate.Value.HasValue || !EndDate.Value.HasValue)
            {
                MessageBox.Show(
                    "Start Date and End Date are required.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (EndDate.Value.Value.Date <= StartDate.Value.Value.Date)
            {
                MessageBox.Show(
                    "End Date must be after Start Date.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!decimal.TryParse(inRentAmount.Text.Trim(), out rentAmount) || rentAmount <= 0)
            {
                MessageBox.Show(
                    "Rent Amount must be greater than zero.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!ValidateInstallmentsCount())
                return false;

            installmentsCount = Convert.ToByte(inInstallmentsCount.Text.Trim());

            if (selectContractStatus.SelectedValue == null)
            {
                MessageBox.Show(
                    "Contract Status is required.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!string.IsNullOrWhiteSpace(inSecurityDeposit.Text))
            {
                decimal deposit;

                if (!decimal.TryParse(inSecurityDeposit.Text.Trim(), out deposit) || deposit < 0)
                {
                    MessageBox.Show(
                        "Security Deposit must be a valid positive amount.",
                        "Validation Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }

                securityDeposit = deposit;
            }

            return true;
        }

        // =========================
        // Property IDs
        // =========================

        private void GetSelectedPropertyIDs(
            out int? propertyID,
            out int? residentialPropertyID,
            out int? commercialPropertyID
        )
        {
            propertyID = null;
            residentialPropertyID = null;
            commercialPropertyID = null;

            if (_selectedPropertyType == enPropertyType.Complete)
            {
                propertyID = Convert.ToInt32(selectCompleteProperty.SelectedValue);
            }
            else if (_selectedPropertyType == enPropertyType.Residential)
            {
                residentialPropertyID = Convert.ToInt32(selectProperty.SelectedValue);
            }
            else if (_selectedPropertyType == enPropertyType.Commercial)
            {
                commercialPropertyID = Convert.ToInt32(selectProperty.SelectedValue);
            }
        }

        // =========================
        // Save
        // =========================

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal rentAmount;
            byte installmentsCount;
            decimal? securityDeposit;

            if (
                !ValidateContractInformation(
                    out rentAmount,
                    out installmentsCount,
                    out securityDeposit
                )
            )
            {
                return;
            }

            int? propertyID;
            int? residentialPropertyID;
            int? commercialPropertyID;

            GetSelectedPropertyIDs(
                out propertyID,
                out residentialPropertyID,
                out commercialPropertyID
            );

            if (_contract == null)
            {
                _contract = new RentalContractLogic();

                _contract.CreatedBy = Global.currentUserID;
            }

            _contract.PropertyID = propertyID;

            _contract.ResidentialPropertyID = residentialPropertyID;

            _contract.CommercialPropertyID = commercialPropertyID;

            _contract.ClientID = Convert.ToInt32(selectClient.SelectedValue);

            _contract.EjarContractNumber = string.IsNullOrWhiteSpace(inEjarContractNumber.Text)
                ? null
                : inEjarContractNumber.Text.Trim();

            _contract.StartDate = StartDate.Value.Value.Date;

            _contract.EndDate = EndDate.Value.Value.Date;

            _contract.RentAmount = rentAmount;

            _contract.InstallmentsCount = installmentsCount;

            _contract.SecurityDeposit = securityDeposit;

            _contract.ContractStatusID = Convert.ToInt32(selectContractStatus.SelectedValue);

            _contract.Notes = string.IsNullOrWhiteSpace(inNotes.Text) ? null : inNotes.Text.Trim();

            if (_contract.Save())
            {
                string message = _rentalContractID.HasValue
                    ? "Rental Contract Updated Successfully."
                    : "Rental Contract Added Successfully.";

                MessageBox.Show(
                    message,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                BackToRentalContractsRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "Rental Contract could not be saved.",
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            BackToRentalContractsRequested?.Invoke(this, EventArgs.Empty);
        }

        // =========================
        // Load
        // =========================

        private void ucRentalContractsAddEdit_Load(object sender, EventArgs e)
        {
            PreparePage();
        }

        private void panel2_Click(object sender, EventArgs e) { }

        private void panel1_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }
    }
}
