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
    public partial class ucCommercialUnitAddEdit : UserControl
    {
        private readonly int _propertyID;
        private readonly int? _commercialPropertyID;

        private CommercialPropertyDetailLogic _unit;

        public event EventHandler BackToPropertyRequested;

        public ucCommercialUnitAddEdit(int propertyID)
        {
            InitializeComponent();

            _propertyID = propertyID;
            _commercialPropertyID = null;

            Tag = "Add Commercial Unit";
        }

        public ucCommercialUnitAddEdit(int propertyID, int commercialPropertyID)
        {
            InitializeComponent();

            _propertyID = propertyID;
            _commercialPropertyID = commercialPropertyID;

            Tag = "Edit Commercial Unit";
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
                    row["CommercialPropertyID"] != DBNull.Value
                    && Convert.ToInt32(row["CommercialPropertyID"]) == _unit.CommercialPropertyID
                )
                .Select(row => (object)Convert.ToInt32(row["FeatureID"]))
                .ToArray();

            selectMultipleFeatures.SelectedValue = selectedFeatureIDs;
        }

        private void LoadUnitForEdit()
        {
            label2.Text = "Commercial Unit Edit";

            inTitle.Text = _unit.Title ?? string.Empty;

            inDescription.Text = _unit.Description ?? string.Empty;

            inOpeningsCount.Text = _unit.OpeningsCount?.ToString() ?? string.Empty;

            inFloorNumber.Text = _unit.FloorNumber?.ToString() ?? string.Empty;

            inCeilingHeightMeters.Text = _unit.CeilingHeightMeters?.ToString() ?? string.Empty;

            inAreaSquareMeters.Text = _unit.AreaSquareMeters?.ToString() ?? string.Empty;

            if (_unit.AirConditionTypeID.HasValue)
            {
                selectAirConditionType.SelectedValue = _unit.AirConditionTypeID.Value;
            }

            LoadSelectedFeaturesForEdit();
        }

        private void ucCommercialUnitAddEdit_Load(object sender, EventArgs e)
        {
            FillAirConditionTypes();
            FillFeatures();

            if (_commercialPropertyID.HasValue)
            {
                _unit = CommercialPropertyDetailLogic.Find(_commercialPropertyID.Value);

                if (_unit == null)
                {
                    MessageBox.Show(
                        "Commercial unit was not found.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                LoadUnitForEdit();

                return;
            }

            _unit = new CommercialPropertyDetailLogic();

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
            out byte? openingsCount,
            out byte? floorNumber,
            out decimal? ceilingHeightMeters,
            out decimal? areaSquareMeters
        )
        {
            openingsCount = null;
            floorNumber = null;
            ceilingHeightMeters = null;
            areaSquareMeters = null;

            List<string> errors = new List<string>();

            ResetBorders();

            if (!TryParseNullableByte(inOpeningsCount.Text, out openingsCount))
            {
                inOpeningsCount.BorderColor = Color.Red;

                errors.Add("Openings Count must be a valid number.");
            }

            if (!TryParseNullableByte(inFloorNumber.Text, out floorNumber))
            {
                inFloorNumber.BorderColor = Color.Red;

                errors.Add("Floor Number must be a valid number.");
            }

            if (
                !TryParseNullablePositiveDecimal(
                    inCeilingHeightMeters.Text,
                    out ceilingHeightMeters
                )
            )
            {
                inCeilingHeightMeters.BorderColor = Color.Red;

                errors.Add("Ceiling Height must be greater than zero.");
            }

            if (!TryParseNullablePositiveDecimal(inAreaSquareMeters.Text, out areaSquareMeters))
            {
                inAreaSquareMeters.BorderColor = Color.Red;

                errors.Add("Area Square Meters must be greater than zero.");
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

        private bool TryParseNullablePositiveDecimal(string text, out decimal? value)
        {
            value = null;

            if (string.IsNullOrWhiteSpace(text))
                return true;

            if (decimal.TryParse(text.Trim(), out decimal number) && number > 0)
            {
                value = number;
                return true;
            }

            return false;
        }

        private void ResetBorders()
        {
            inOpeningsCount.BorderColor = Colour.BorderColor.Get();
            inFloorNumber.BorderColor = Colour.BorderColor.Get();
            inCeilingHeightMeters.BorderColor = Colour.BorderColor.Get();
            inAreaSquareMeters.BorderColor = Colour.BorderColor.Get();
        }

        // =========================
        // Save
        // =========================

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (
                !ValidateInputs(
                    out byte? openingsCount,
                    out byte? floorNumber,
                    out decimal? ceilingHeightMeters,
                    out decimal? areaSquareMeters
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

            _unit.OpeningsCount = openingsCount;
            _unit.FloorNumber = floorNumber;
            _unit.CeilingHeightMeters = ceilingHeightMeters;
            _unit.AreaSquareMeters = areaSquareMeters;

            if (selectAirConditionType.SelectedValue != null)
            {
                _unit.AirConditionTypeID = Convert.ToInt32(selectAirConditionType.SelectedValue);
            }
            else if (!_commercialPropertyID.HasValue)
            {
                _unit.AirConditionTypeID = null;
            }

            _unit.CreatedBy = Global.currentUserID;

            if (!_unit.Save())
            {
                MessageBox.Show(
                    "Commercial unit could not be saved.",
                    "Save Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            List<int> featureIDs = GetSelectedFeatureIDs();

            bool featuresSaved;

            if (_commercialPropertyID.HasValue)
            {
                featuresSaved = UnitFeatureLogic.ReplaceCommercialUnitFeatures(
                    _unit.CommercialPropertyID,
                    featureIDs
                );
            }
            else
            {
                featuresSaved = UnitFeatureLogic.AddCommercialUnitFeatures(
                    _unit.CommercialPropertyID,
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
                _commercialPropertyID.HasValue
                    ? "Commercial Unit Updated Successfully."
                    : "Commercial Unit Added Successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            BackToPropertyRequested?.Invoke(this, EventArgs.Empty);
        }

        // =========================
        // Navigation
        // =========================

        private void btnCancel_Click(object sender, EventArgs e)
        {
            BackToPropertyRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToPropertyRequested?.Invoke(this, EventArgs.Empty);
        }

        private void label8_Click(object sender, EventArgs e) { }
    }
}
