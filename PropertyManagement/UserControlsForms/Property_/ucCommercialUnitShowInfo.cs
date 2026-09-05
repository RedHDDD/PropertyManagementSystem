using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;

namespace PropertyManagement.UserControlsForms.Property_
{
    public partial class ucCommercialUnitShowInfo : UserControl
    {
        private readonly int _commercialPropertyID;

        private CommercialPropertyDetailLogic _unit;

        public event EventHandler BackToUnitsRequested;

        public ucCommercialUnitShowInfo(int commercialPropertyID)
        {
            InitializeComponent();

            _commercialPropertyID = commercialPropertyID;

            Tag = "Commercial Unit Details";
        }

        // =========================
        // Reset
        // =========================

        private void ResetAllFields()
        {
            _unit = null;

            lblTitleValue.Text = "???";
            lblID_AddedDate.Text = "???";

            lblOpeningsCountValue.Text = "???";
            lblFloorNumberValue.Text = "???";
            lblCeilingHeightMeterValue.Text = "???";
            lblAirConditionTypeValue.Text = "???";

            tagStatus.Text = "???";
            tagStatus.Type = TTypeMini.Error;

            inDescriptionReadOnly.Text = string.Empty;
            inFeatures.Text = string.Empty;
        }

        // =========================
        // Load Unit
        // =========================

        private void LoadUnitInformation()
        {
            _unit = CommercialPropertyDetailLogic.Find(_commercialPropertyID);

            if (_unit == null)
            {
                MessageBox.Show(
                    $"Commercial unit with ID {_commercialPropertyID} was not found.",
                    "Unit Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ResetAllFields();

                return;
            }

            LoadInformation(_unit);
        }

        private void LoadInformation(CommercialPropertyDetailLogic unit)
        {
            // Header
            lblTitleValue.Text = string.IsNullOrWhiteSpace(unit.Title)
                ? $"Commercial Unit #{unit.CommercialPropertyID}"
                : unit.Title;

            lblID_AddedDate.Text =
                $"Unit ID : {unit.CommercialPropertyID}   |   Added {unit.CreatedAt:dd MMMM yyyy}";

            tagStatus.Text = unit.IsActive ? "Active" : "Inactive";

            tagStatus.Type = unit.IsActive ? TTypeMini.Success : TTypeMini.Error;

            // Unit Information
            lblOpeningsCountValue.Text = unit.OpeningsCount.HasValue
                ? unit.OpeningsCount.Value.ToString()
                : "N/A";

            lblFloorNumberValue.Text = unit.FloorNumber.HasValue
                ? unit.FloorNumber.Value.ToString()
                : "N/A";

            lblCeilingHeightMeterValue.Text = unit.CeilingHeightMeters.HasValue
                ? $"{unit.CeilingHeightMeters.Value:0.##} m"
                : "N/A";

            lblAirConditionTypeValue.Text = GetAirConditionTypeName(unit.AirConditionTypeID);

            // Description
            inDescriptionReadOnly.Text = string.IsNullOrWhiteSpace(unit.Description)
                ? "No description available."
                : unit.Description;

            LoadFeatures();
        }

        // =========================
        // Air Condition
        // =========================

        private string GetAirConditionTypeName(int? airConditionTypeID)
        {
            if (!airConditionTypeID.HasValue)
                return "N/A";

            DataTable dt = AirConditionTypeLogic.GetAllAirConditionTypes();

            if (dt == null)
                return "Unknown";

            DataRow row = dt.AsEnumerable()
                .FirstOrDefault(r =>
                    Convert.ToInt32(r["AirConditionTypeID"]) == airConditionTypeID.Value
                );

            if (row == null)
                return "Unknown";

            return Convert.ToString(row["AirConditionTypeNameEn"]);
        }

        // =========================
        // Features
        // =========================

        private void LoadFeatures()
        {
            DataTable unitFeatures = UnitFeatureLogic.GetAllUnitFeatures();

            DataTable features = FeatureLogic.GetAllFeatures();

            if (unitFeatures == null || features == null)
            {
                inFeatures.Text = "Unable to load features.";

                return;
            }

            List<string> featureNames = (
                from unitFeature in unitFeatures.AsEnumerable()

                where
                    unitFeature["CommercialPropertyID"] != DBNull.Value
                    && Convert.ToInt32(unitFeature["CommercialPropertyID"]) == _commercialPropertyID

                join feature in features.AsEnumerable()
                    on Convert.ToInt32(unitFeature["FeatureID"]) equals Convert.ToInt32(
                        feature["FeatureID"]
                    )

                select Convert.ToString(feature["FeatureNameEn"])
            )
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct()
                .ToList();

            if (featureNames.Count == 0)
            {
                inFeatures.Text = "No features assigned.";

                return;
            }

            inFeatures.Text = string.Join(
                Environment.NewLine,
                featureNames.Select(name => $"• {name}")
            );
        }

        // =========================
        // Events
        // =========================

        private void ucCommercialUnitShowInfo_Load(object sender, EventArgs e)
        {
            ResetAllFields();

            LoadUnitInformation();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToUnitsRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
