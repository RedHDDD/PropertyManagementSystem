using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Property_
{
    public partial class ucResidentialUnitAddEdit : UserControl
    {
        private readonly int _propertyID;

        private readonly int? _residentialPropertyID;

        private ResidentialPropertyDetailLogic _unit;

        public event EventHandler BackToPropertyRequested;

        public ucResidentialUnitAddEdit(int propertyID)
        {
            InitializeComponent();

            _propertyID = propertyID;
            _residentialPropertyID = null;

            Tag = "Add Residential Unit";
        }

        public ucResidentialUnitAddEdit(int propertyID, int residentialPropertyID)
        {
            InitializeComponent();

            _propertyID = propertyID;
            _residentialPropertyID = residentialPropertyID;

            Tag = "Edit Residential Unit";
        }

        // =========================
        // Load
        // =========================

        private void LoadSelectedFeaturesForEdit()
        {
            DataTable dt = UnitFeatureLogic.GetAllUnitFeatures();

            if (dt == null)
                return;

            object[] selectedFeatureIDs = dt.AsEnumerable()
                .Where(row =>
                    row["ResidentialPropertyID"] != DBNull.Value
                    && Convert.ToInt32(row["ResidentialPropertyID"]) == _unit.ResidentialPropertyID
                )
                .Select(row => (object)Convert.ToInt32(row["FeatureID"]))
                .ToArray();

            selectMultipleFeatures.SelectedValue = selectedFeatureIDs;
        }

        private void LoadUnitForEdit()
        {
            label2.Text = "Residential Unit Edit";

            inTitle.Text = _unit.Title ?? string.Empty;

            inDescription.Text = _unit.Description ?? string.Empty;

            inFloorNumber.Text = _unit.FloorNumber.ToString();

            inTotalRooms.Text = _unit.TotalRooms.ToString();

            inLivingRoomsCount.Text = _unit.LivingRoomsCount?.ToString() ?? string.Empty;

            inBathRoomsCount.Text = _unit.BathroomsCount.ToString();

            inMajlisCount.Text = _unit.MajlisCount?.ToString() ?? string.Empty;

            inMasterBedroomsCount.Text = _unit.MasterBedroomsCount?.ToString() ?? string.Empty;

            inAreaSquareMeters.Text = _unit.AreaSquareMeters.ToString();

            if (_unit.AirConditionTypeID.HasValue)
            {
                selectAirConditionType.SelectedValue = _unit.AirConditionTypeID.Value;
            }

            LoadSelectedFeaturesForEdit();
        }

        private void ucResidentialUnitAddEdit_Load(object sender, EventArgs e)
        {
            FillAirConditionTypes();
            FillFeatures();

            if (_residentialPropertyID.HasValue)
            {
                _unit = ResidentialPropertyDetailLogic.Find(_residentialPropertyID.Value);

                if (_unit == null)
                {
                    MessageBox.Show(
                        "Residential unit was not found.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                LoadUnitForEdit();

                return;
            }

            _unit = new ResidentialPropertyDetailLogic();

            _unit.PropertyID = _propertyID;
        }

        // =========================
        // Air Condition Types
        // =========================

        private void FillAirConditionTypes()
        {
            selectAirConditionType.Items.Clear();

            DataTable dt = AirConditionTypeLogic.GetAllAirConditionTypes();

            if (dt == null)
                return;

            foreach (DataRow row in dt.Rows)
            {
                int airConditionTypeID = Convert.ToInt32(row["AirConditionTypeID"]);

                string airConditionTypeName = Convert.ToString(row["AirConditionTypeNameEn"]);

                SelectItem item = new SelectItem(1, null, airConditionTypeName, airConditionTypeID);

                selectAirConditionType.Items.Add(item);
            }
        }

        // =========================
        // Features
        // =========================

        private void FillFeatures()
        {
            selectMultipleFeatures.Items.Clear();

            DataTable dt = FeatureLogic.GetAllFeatures();

            if (dt == null)
                return;

            foreach (DataRow row in dt.Rows)
            {
                int featureID = Convert.ToInt32(row["FeatureID"]);

                string featureName = Convert.ToString(row["FeatureNameEn"]);

                SelectItem item = new SelectItem(1, null, featureName, featureID);

                selectMultipleFeatures.Items.Add(item);
            }
        }

        private List<int> GetSelectedFeatureIDs()
        {
            if (
                selectMultipleFeatures.SelectedValue == null
                || selectMultipleFeatures.SelectedValue.Length == 0
            )
            {
                return new List<int>();
            }

            return selectMultipleFeatures
                .SelectedValue.Where(value => value != null)
                .Select(value => Convert.ToInt32(value))
                .Distinct()
                .ToList();
        }

        // =========================
        // Validation
        // =========================

        private bool ValidateInputs(
            out byte floorNumber,
            out byte totalRooms,
            out byte? livingRoomsCount,
            out byte bathroomsCount,
            out byte? majlisCount,
            out byte? masterBedroomsCount,
            out decimal areaSquareMeters
        )
        {
            floorNumber = 0;
            totalRooms = 0;
            livingRoomsCount = null;
            bathroomsCount = 0;
            majlisCount = null;
            masterBedroomsCount = null;
            areaSquareMeters = 0;

            List<string> errors = new List<string>();

            ResetBorders();

            if (!byte.TryParse(inFloorNumber.Text.Trim(), out floorNumber))
            {
                inFloorNumber.BorderColor = Color.Red;

                errors.Add("Floor Number must be a valid number.");
            }

            if (!byte.TryParse(inTotalRooms.Text.Trim(), out totalRooms) || totalRooms == 0)
            {
                inTotalRooms.BorderColor = Color.Red;

                errors.Add("Total Rooms must be greater than zero.");
            }

            if (
                !byte.TryParse(inBathRoomsCount.Text.Trim(), out bathroomsCount)
                || bathroomsCount == 0
            )
            {
                inBathRoomsCount.BorderColor = Color.Red;

                errors.Add("Bathrooms Count must be greater than zero.");
            }

            if (
                !decimal.TryParse(inAreaSquareMeters.Text.Trim(), out areaSquareMeters)
                || areaSquareMeters <= 0
            )
            {
                inAreaSquareMeters.BorderColor = Color.Red;

                errors.Add("Area Square Meters must be greater than zero.");
            }

            if (!TryParseNullableByte(inLivingRoomsCount.Text, out livingRoomsCount))
            {
                inLivingRoomsCount.BorderColor = Color.Red;

                errors.Add("Living Rooms Count must be a valid number.");
            }

            if (!TryParseNullableByte(inMajlisCount.Text, out majlisCount))
            {
                inMajlisCount.BorderColor = Color.Red;

                errors.Add("Majlis Count must be a valid number.");
            }

            if (!TryParseNullableByte(inMasterBedroomsCount.Text, out masterBedroomsCount))
            {
                inMasterBedroomsCount.BorderColor = Color.Red;

                errors.Add("Master Bedrooms Count must be a valid number.");
            }

            if (errors.Count == 0)
                return true;

            MessageBox.Show(
                string.Join("\n", errors),
                "Validation Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            return false;
        }

        private bool TryParseNullableByte(string text, out byte? value)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(text))
                return true;

            if (byte.TryParse(text.Trim(), out byte number))
            {
                value = number;

                return true;
            }

            return false;
        }

        private void ResetBorders()
        {
            inFloorNumber.BorderColor = Colour.BorderColor.Get();
            inTotalRooms.BorderColor = Colour.BorderColor.Get();
            inLivingRoomsCount.BorderColor = Colour.BorderColor.Get();
            inBathRoomsCount.BorderColor = Colour.BorderColor.Get();
            inMajlisCount.BorderColor = Colour.BorderColor.Get();
            inMasterBedroomsCount.BorderColor = Colour.BorderColor.Get();
            inAreaSquareMeters.BorderColor = Colour.BorderColor.Get();
        }

        // =========================
        // Save
        // =========================

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (
                !ValidateInputs(
                    out byte floorNumber,
                    out byte totalRooms,
                    out byte? livingRoomsCount,
                    out byte bathroomsCount,
                    out byte? majlisCount,
                    out byte? masterBedroomsCount,
                    out decimal areaSquareMeters
                )
            )
            {
                return;
            }

            _unit.PropertyID = _propertyID;

            _unit.Title = string.IsNullOrWhiteSpace(inTitle.Text) ? null : inTitle.Text.Trim();

            _unit.Description = string.IsNullOrWhiteSpace(inDescription.Text)
                ? null
                : inDescription.Text.Trim();

            _unit.FloorNumber = floorNumber;
            _unit.TotalRooms = totalRooms;
            _unit.LivingRoomsCount = livingRoomsCount;
            _unit.BathroomsCount = bathroomsCount;
            _unit.MajlisCount = majlisCount;
            _unit.MasterBedroomsCount = masterBedroomsCount;
            _unit.AreaSquareMeters = areaSquareMeters;

            if (selectAirConditionType.SelectedValue != null)
            {
                _unit.AirConditionTypeID = Convert.ToInt32(selectAirConditionType.SelectedValue);
            }
            else if (!_residentialPropertyID.HasValue)
            {
                _unit.AirConditionTypeID = null;
            }

            _unit.CreatedBy = Global.currentUserID;

            if (!_unit.Save())
            {
                MessageBox.Show(
                    "Residential unit could not be saved.",
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            List<int> featureIDs = GetSelectedFeatureIDs();

            bool featuresSaved;

            if (_residentialPropertyID.HasValue)
            {
                featuresSaved = UnitFeatureLogic.ReplaceResidentialUnitFeatures(
                    _unit.ResidentialPropertyID,
                    featureIDs
                );
            }
            else
            {
                featuresSaved = UnitFeatureLogic.AddResidentialUnitFeatures(
                    _unit.ResidentialPropertyID,
                    featureIDs
                );
            }

            if (!featuresSaved)
            {
                MessageBox.Show(
                    "The unit was saved, but its features could not be saved.",
                    "Features Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                _residentialPropertyID.HasValue
                    ? "Residential Unit Updated Successfully."
                    : "Residential Unit Added Successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            BackToPropertyRequested?.Invoke(this, EventArgs.Empty);
        }

        // =========================
        // Cancel
        // =========================

        private void btnCancel_Click(object sender, EventArgs e)
        {
            BackToPropertyRequested?.Invoke(this, EventArgs.Empty);
        }

        private void panel3_Click(object sender, EventArgs e) { }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToPropertyRequested?.Invoke(this, EventArgs.Empty);
        }

        private void panel2_Click(object sender, EventArgs e) { }
    }
}
