using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;

namespace PropertyManagement.UserControlsForms.Property_
{
    public partial class ucResidentialUnitShowInfo : UserControl
    {
        private readonly int _residentialPropertyID;

        private ResidentialPropertyDetailLogic _unit;

        public event EventHandler BackToUnitsRequested;

        public ucResidentialUnitShowInfo(int residentialPropertyID)
        {
            InitializeComponent();

            _residentialPropertyID = residentialPropertyID;

            Tag = "Residential Unit Details";
        }

        // =========================
        // Load
        // =========================

        private void ucResidentialUnitShowInfo_Load(object sender, EventArgs e)
        {
            ResetAllFields();

            LoadUnitInformation();
        }

        // =========================
        // Reset
        // =========================

        private void ResetAllFields()
        {
            _unit = null;

            lblTitleValue.Text = "???";
            lblID_AddedDate.Text = "???";

            lblTotalRoomsValue.Text = "???";
            lblFloorNumberValue.Text = "???";
            lblLivingRoomsValue.Text = "???";
            lblBathroomsValue.Text = "???";
            lblMajlisCountValue.Text = "???";
            lblMasterBedroomsValue.Text = "???";
            lblAreaSquareValue.Text = "???";
            lblAirConditionTypeValue.Text = "???";

            tagStatus.Text = "???";
            tagStatus.Type = TTypeMini.Error;

            inDescriptionReadOnly.Text = string.Empty;
            inFeatures.Text = string.Empty;
        }

        // =========================
        // Unit Information
        // =========================

        private void LoadUnitInformation()
        {
            _unit = ResidentialPropertyDetailLogic.Find(_residentialPropertyID);

            if (_unit == null)
            {
                MessageBox.Show(
                    $"Residential unit with ID {_residentialPropertyID} was not found.",
                    "Unit Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ResetAllFields();

                return;
            }

            LoadInformation(_unit);
        }

        private void LoadInformation(ResidentialPropertyDetailLogic unit)
        {
            // =========================
            // Header
            // =========================

            lblTitleValue.Text = string.IsNullOrWhiteSpace(unit.Title)
                ? $"Residential Unit #{unit.ResidentialPropertyID}"
                : unit.Title;

            lblID_AddedDate.Text =
                $"Unit ID : {unit.ResidentialPropertyID}   |   Added {unit.CreatedAt:dd MMMM yyyy}";

            tagStatus.Text = unit.IsActive ? "Active" : "Inactive";

            tagStatus.Type = unit.IsActive ? TTypeMini.Success : TTypeMini.Error;

            // =========================
            // Unit Information
            // =========================

            lblTotalRoomsValue.Text = unit.TotalRooms.ToString();

            lblFloorNumberValue.Text = unit.FloorNumber.ToString();

            lblLivingRoomsValue.Text = unit.LivingRoomsCount.HasValue
                ? unit.LivingRoomsCount.Value.ToString()
                : "N/A";

            lblBathroomsValue.Text = unit.BathroomsCount.ToString();

            lblMajlisCountValue.Text = unit.MajlisCount.HasValue
                ? unit.MajlisCount.Value.ToString()
                : "N/A";

            lblMasterBedroomsValue.Text = unit.MasterBedroomsCount.HasValue
                ? unit.MasterBedroomsCount.Value.ToString()
                : "N/A";

            lblAreaSquareValue.Text = $"{unit.AreaSquareMeters:0.##} m²";

            lblAirConditionTypeValue.Text = GetAirConditionTypeName(unit.AirConditionTypeID);

            // =========================
            // Description
            // =========================

            inDescriptionReadOnly.Text = string.IsNullOrWhiteSpace(unit.Description)
                ? "No description available."
                : unit.Description;

            // =========================
            // Features
            // =========================

            LoadFeatures();
        }

        // =========================
        // Air Condition
        // =========================

        private string GetAirConditionTypeName(int? airConditionTypeID)
        {
            if (!airConditionTypeID.HasValue)
                return "N/A";

            DataTable airConditionTypes = AirConditionTypeLogic.GetAllAirConditionTypes();

            if (airConditionTypes == null)
                return "Unknown";

            DataRow row = airConditionTypes
                .AsEnumerable()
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
                    unitFeature["ResidentialPropertyID"] != DBNull.Value
                    && Convert.ToInt32(unitFeature["ResidentialPropertyID"])
                        == _residentialPropertyID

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
        // Navigation
        // =========================

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackToUnitsRequested?.Invoke(this, EventArgs.Empty);
        }

        // =========================
        // Unused Designer Events
        // =========================

        private void divider3_Click(object sender, EventArgs e) { }

        private void panel9_Click(object sender, EventArgs e) { }

        private void lblLivingRoomsValue_Click(object sender, EventArgs e) { }
    }
}
