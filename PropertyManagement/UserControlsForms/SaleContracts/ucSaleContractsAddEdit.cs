using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.SaleContracts
{
    public partial class ucSaleContractsAddEdit : UserControl
    {
        private enum enPropertyType
        {
            None,
            Complete,
            Residential,
            Commercial,
        }

        private readonly int? _saleContractID;

        private SaleContractLogic _contract;

        private enPropertyType _selectedPropertyType = enPropertyType.None;

        private DataTable _propertiesTable;

        private DataTable _residentialUnitsTable;

        private DataTable _commercialUnitsTable;

        private bool _propertyStepCompleted;

        public event EventHandler BackToSaleContractsRequested;

        // =========================
        // Constructors
        // =========================

        public ucSaleContractsAddEdit()
        {
            InitializeComponent();

            _saleContractID = null;

            WireEvents();
        }

        public ucSaleContractsAddEdit(int saleContractID)
        {
            InitializeComponent();

            _saleContractID = saleContractID;

            WireEvents();
        }

        // =========================
        // Events
        // =========================

        private void WireEvents()
        {
            Load -= ucSaleContractsAddEdit_Load;

            Load += ucSaleContractsAddEdit_Load;

            rbComplete.CheckedChanged -= PropertyType_CheckedChanged;

            rbComplete.CheckedChanged += PropertyType_CheckedChanged;

            rbResidential.CheckedChanged -= PropertyType_CheckedChanged;

            rbResidential.CheckedChanged += PropertyType_CheckedChanged;

            rbCommercial.CheckedChanged -= PropertyType_CheckedChanged;

            rbCommercial.CheckedChanged += PropertyType_CheckedChanged;

            selectCompleteProperty.SelectedIndexChanged -=
                selectCompleteProperty_SelectedIndexChanged;

            selectCompleteProperty.SelectedIndexChanged +=
                selectCompleteProperty_SelectedIndexChanged;

            tabControl1.Selecting -= tabControl1_Selecting;

            tabControl1.Selecting += tabControl1_Selecting;

            btnNext.Click -= btnNext_Click;

            btnNext.Click += btnNext_Click;

            btnSave.Click -= btnSave_Click;

            btnSave.Click += btnSave_Click;

            btnCancel.Click -= btnCancel_Click;

            btnCancel.Click += btnCancel_Click;
        }

        // =========================
        // Prepare
        // =========================

        private void PreparePage()
        {
            _propertyStepCompleted = false;

            _selectedPropertyType = enPropertyType.None;

            tabControl1.SelectedTab = tabPage1;

            LoadPropertiesData();

            FillClients();

            FillStatuses();

            FillPaymentMethods();

            if (_saleContractID.HasValue)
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

            selectPaymentMethod.SelectedIndex = -1;

            SaleDate.Value = null;

            inBrokerageContractNumber.Clear();

            inTransferReferenceNumber.Clear();

            inSalePrice.Clear();

            inDownPayment.Clear();

            inNotes.Clear();
        }

        // =========================
        // Load Edit
        // =========================

        private void LoadContractForEdit()
        {
            _contract = SaleContractLogic.Find(_saleContractID.Value);

            if (_contract == null)
            {
                MessageBox.Show(
                    "Sale Contract was not found.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                BackToSaleContractsRequested?.Invoke(this, EventArgs.Empty);

                return;
            }

            LoadPropertyForEdit();

            selectClient.SelectedValue = _contract.ClientID;

            selectContractStatus.SelectedValue = _contract.ContractStatusID;

            selectPaymentMethod.SelectedValue = _contract.PaymentMethodID;

            SaleDate.Value = _contract.SaleDate;

            inBrokerageContractNumber.Text = _contract.BrokerageContractNumber ?? string.Empty;

            inTransferReferenceNumber.Text = _contract.TransferReferenceNumber ?? string.Empty;

            inSalePrice.Text = _contract.SalePrice.ToString();

            inDownPayment.Text = _contract.DownPayment.HasValue
                ? _contract.DownPayment.Value.ToString()
                : string.Empty;

            inNotes.Text = _contract.Notes ?? string.Empty;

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

                int? propertyID = GetResidentialParentPropertyID(
                    _contract.ResidentialPropertyID.Value
                );

                if (!propertyID.HasValue)
                    return;

                selectCompleteProperty.SelectedValue = propertyID.Value;

                FillUnits(propertyID.Value);

                selectProperty.SelectedValue = _contract.ResidentialPropertyID.Value;

                return;
            }

            if (_contract.CommercialPropertyID.HasValue)
            {
                _selectedPropertyType = enPropertyType.Commercial;

                rbCommercial.Checked = true;

                PreparePropertySelectors();

                int? propertyID = GetCommercialParentPropertyID(
                    _contract.CommercialPropertyID.Value
                );

                if (!propertyID.HasValue)
                    return;

                selectCompleteProperty.SelectedValue = propertyID.Value;

                FillUnits(propertyID.Value);

                selectProperty.SelectedValue = _contract.CommercialPropertyID.Value;
            }
        }

        // =========================
        // Data
        // =========================

        private void LoadPropertiesData()
        {
            _propertiesTable = PropertyLogic.GetAllProperties();

            _residentialUnitsTable =
                ResidentialPropertyDetailLogic.GetAllResidentialPropertyDetails();

            _commercialUnitsTable = CommercialPropertyDetailLogic.GetAllCommercialPropertyDetails();

            if (_propertiesTable == null)
            {
                _propertiesTable = new DataTable();
            }

            if (_residentialUnitsTable == null)
            {
                _residentialUnitsTable = new DataTable();
            }

            if (_commercialUnitsTable == null)
            {
                _commercialUnitsTable = new DataTable();
            }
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
        // Properties
        // =========================

        private void FillCompleteProperties()
        {
            if (_propertiesTable == null || !_propertiesTable.Columns.Contains("PropertyID"))
            {
                return;
            }

            HashSet<int> propertyIDs = GetAllowedPropertyIDs();

            foreach (DataRow row in _propertiesTable.Rows)
            {
                int propertyID = Convert.ToInt32(row["PropertyID"]);

                if (
                    _selectedPropertyType != enPropertyType.Complete
                    && !propertyIDs.Contains(propertyID)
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
            {
                unitsTable = _residentialUnitsTable;
            }

            if (_selectedPropertyType == enPropertyType.Commercial)
            {
                unitsTable = _commercialUnitsTable;
            }

            if (unitsTable == null || !unitsTable.Columns.Contains("PropertyID"))
            {
                return propertyIDs;
            }

            foreach (DataRow row in unitsTable.Rows)
            {
                if (row["PropertyID"] == DBNull.Value)
                {
                    continue;
                }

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
        // Unit
        // =========================

        private void selectCompleteProperty_SelectedIndexChanged(object sender, IntEventArgs e)
        {
            _propertyStepCompleted = false;

            selectProperty.Items.Clear();

            selectProperty.SelectedIndex = -1;

            selectProperty.Enabled = false;

            if (_selectedPropertyType == enPropertyType.Complete)
            {
                return;
            }

            if (selectCompleteProperty.SelectedValue == null)
            {
                return;
            }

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
        // Parent Property
        // =========================

        private int? GetResidentialParentPropertyID(int residentialPropertyID)
        {
            DataRow row = _residentialUnitsTable
                .AsEnumerable()
                .FirstOrDefault(r =>
                    Convert.ToInt32(r["ResidentialPropertyID"]) == residentialPropertyID
                );

            if (row == null || row["PropertyID"] == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(row["PropertyID"]);
        }

        private int? GetCommercialParentPropertyID(int commercialPropertyID)
        {
            DataRow row = _commercialUnitsTable
                .AsEnumerable()
                .FirstOrDefault(r =>
                    Convert.ToInt32(r["CommercialPropertyID"]) == commercialPropertyID
                );

            if (row == null || row["PropertyID"] == DBNull.Value)
            {
                return null;
            }

            return Convert.ToInt32(row["PropertyID"]);
        }

        // =========================
        // Clients
        // =========================

        private void FillClients()
        {
            selectClient.Items.Clear();

            DataTable table = ClientLogic.GetAllClients();

            if (table == null)
                return;

            foreach (DataRow row in table.Rows)
            {
                if (table.Columns.Contains("IsActive") && !Convert.ToBoolean(row["IsActive"]))
                {
                    continue;
                }

                int id = Convert.ToInt32(row["ClientID"]);

                string name = $"{row["FirstName"]} {row["MiddleName"]} {row["LastName"]}"
                    .Replace("  ", " ")
                    .Trim();

                selectClient.Items.Add(new SelectItem(1, null, $"#{id} - {name}", id));
            }
        }

        // =========================
        // Status
        // =========================

        private void FillStatuses()
        {
            selectContractStatus.Items.Clear();

            DataTable table = ContractStatusLogic.GetAllContractStatuses();

            if (table == null)
                return;

            foreach (DataRow row in table.Rows)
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
        // Payment Methods
        // =========================

        private void FillPaymentMethods()
        {
            selectPaymentMethod.Items.Clear();

            DataTable table = PaymentMethodLogic.GetAllPaymentMethods();

            if (table == null)
                return;

            foreach (DataRow row in table.Rows)
            {
                selectPaymentMethod.Items.Add(
                    new SelectItem(
                        1,
                        null,
                        row["PaymentMethodNameEn"].ToString(),
                        Convert.ToInt32(row["PaymentMethodID"])
                    )
                );
            }
        }

        // =========================
        // Validation
        // =========================

        private bool ValidatePropertySelection()
        {
            if (_selectedPropertyType == enPropertyType.None)
            {
                MessageBox.Show(
                    "Please select a property type.",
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
                    "Please select a property unit.",
                    "Unit Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

        private bool ValidateContractInformation(out decimal salePrice, out decimal? downPayment)
        {
            salePrice = 0m;

            downPayment = null;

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

            if (!SaleDate.Value.HasValue)
            {
                MessageBox.Show(
                    "Sale Date is required.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!decimal.TryParse(inSalePrice.Text.Trim(), out salePrice) || salePrice <= 0)
            {
                MessageBox.Show(
                    "Sale Price must be greater than zero.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!string.IsNullOrWhiteSpace(inDownPayment.Text))
            {
                decimal value;

                if (!decimal.TryParse(inDownPayment.Text.Trim(), out value) || value < 0)
                {
                    MessageBox.Show(
                        "Down Payment must be a valid amount.",
                        "Validation Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }

                if (value > salePrice)
                {
                    MessageBox.Show(
                        "Down Payment cannot be greater than Sale Price.",
                        "Validation Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return false;
                }

                downPayment = value;
            }

            if (selectPaymentMethod.SelectedValue == null)
            {
                MessageBox.Show(
                    "Payment Method is required.",
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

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
        // Next
        // =========================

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
            {
                return;
            }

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
        // Save
        // =========================

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal salePrice;
            decimal? downPayment;

            if (!ValidateContractInformation(out salePrice, out downPayment))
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
                _contract = new SaleContractLogic();

                _contract.CreatedBy = Global.currentUserID;
            }

            _contract.PropertyID = propertyID;

            _contract.ResidentialPropertyID = residentialPropertyID;

            _contract.CommercialPropertyID = commercialPropertyID;

            _contract.ClientID = Convert.ToInt32(selectClient.SelectedValue);

            _contract.BrokerageContractNumber = string.IsNullOrWhiteSpace(
                inBrokerageContractNumber.Text
            )
                ? null
                : inBrokerageContractNumber.Text.Trim();

            _contract.TransferReferenceNumber = string.IsNullOrWhiteSpace(
                inTransferReferenceNumber.Text
            )
                ? null
                : inTransferReferenceNumber.Text.Trim();

            _contract.SaleDate = SaleDate.Value.Value.Date;

            _contract.SalePrice = salePrice;

            _contract.DownPayment = downPayment;

            _contract.PaymentMethodID = Convert.ToInt32(selectPaymentMethod.SelectedValue);

            _contract.ContractStatusID = Convert.ToInt32(selectContractStatus.SelectedValue);

            _contract.Notes = string.IsNullOrWhiteSpace(inNotes.Text) ? null : inNotes.Text.Trim();

            if (_contract.Save())
            {
                MessageBox.Show(
                    _saleContractID.HasValue
                        ? "Sale Contract Updated Successfully."
                        : "Sale Contract Added Successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                BackToSaleContractsRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "Sale Contract could not be saved.",
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================
        // Cancel
        // =========================

        private void btnCancel_Click(object sender, EventArgs e)
        {
            BackToSaleContractsRequested?.Invoke(this, EventArgs.Empty);
        }

        // =========================
        // Load
        // =========================

        private void ucSaleContractsAddEdit_Load(object sender, EventArgs e)
        {
            PreparePage();
        }

        private void label10_Click(object sender, EventArgs e) { }
    }
}
