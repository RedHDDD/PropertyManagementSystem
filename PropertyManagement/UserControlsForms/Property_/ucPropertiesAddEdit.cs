using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Properties
{
    public partial class ucPropertiesAddEdit : UserControl
    {
        private readonly PropertyLogic.enMode _mode;
        private readonly int? _propertyID;

        private PropertyLogic _property;
        private DataTable _districtsData;

        public event EventHandler BackToPropertiesRequested;

        public ucPropertiesAddEdit(ucProperties.PropertyEventArgs e)
        {
            InitializeComponent();

            _mode = e.Mode;
            _propertyID = e.PropertyID;
        }

        // =========================
        // Fill Selects
        // =========================

        private void FillOwnerSelect()
        {
            if (selectOwner.Items.Count > 0)
                return;

            DataTable ownersTable = OwnerLogic.GetAllOwners();

            if (ownersTable == null)
            {
                MessageBox.Show(
                    "Owners not loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            foreach (DataRow row in ownersTable.Rows)
            {
                string fullName = string.Join(
                    " ",
                    new[]
                    {
                        row["FirstName"].ToString(),
                        row["MiddleName"].ToString(),
                        row["LastName"].ToString(),
                    }.Where(name => !string.IsNullOrWhiteSpace(name))
                );

                SelectItem item = new SelectItem(
                    1,
                    null,
                    fullName,
                    Convert.ToInt32(row["OwnerID"])
                );

                selectOwner.Items.Add(item);
            }
        }

        private void FillCategorySelect()
        {
            if (selectCategory.Items.Count > 0)
                return;

            DataTable categoriesTable = CategoryLogic.GetAllCategories();

            if (categoriesTable == null)
            {
                MessageBox.Show(
                    "Categories not loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            foreach (DataRow row in categoriesTable.Rows)
            {
                SelectItem item = new SelectItem(
                    1,
                    null,
                    row["CategoryNameEn"].ToString(),
                    Convert.ToInt32(row["CategoryID"])
                );

                selectCategory.Items.Add(item);
            }
        }

        private void FillCitySelect()
        {
            if (selectCity.Items.Count > 0)
                return;

            DataTable citiesTable = CityLogic.GetAllCities();

            if (citiesTable == null)
            {
                MessageBox.Show(
                    "Cities not loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            foreach (DataRow row in citiesTable.Rows)
            {
                SelectItem item = new SelectItem(
                    1,
                    null,
                    row["CityNameEn"].ToString(),
                    Convert.ToInt32(row["CityID"])
                );

                selectCity.Items.Add(item);
            }
        }

        private void LoadDistrictsData()
        {
            _districtsData = DistrictLogic.GetAllDistricts();

            if (_districtsData == null)
            {
                MessageBox.Show(
                    "Districts not loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void FillDistrictSelect(int cityID)
        {
            selectDistrict.Items.Clear();
            selectDistrict.SelectedIndex = -1;

            if (_districtsData == null)
                return;

            DataRow[] districts = _districtsData.Select($"CityID = {cityID}");

            foreach (DataRow row in districts)
            {
                SelectItem item = new SelectItem(
                    1,
                    null,
                    row["DistrictNameEn"].ToString(),
                    Convert.ToInt32(row["DistrictID"])
                );

                selectDistrict.Items.Add(item);
            }
        }

        // =========================
        // Load Property
        // =========================

        private void LoadProperty()
        {
            if (!_propertyID.HasValue)
            {
                BackToPropertiesRequested?.Invoke(this, EventArgs.Empty);

                return;
            }

            _property = PropertyLogic.Find(_propertyID.Value);

            if (_property == null)
            {
                MessageBox.Show(
                    $"The property with ID {_propertyID} was not found.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                BackToPropertiesRequested?.Invoke(this, EventArgs.Empty);

                return;
            }

            inTitle.Text = _property.Title;

            inOwnershipDocNo.Text = _property.OwnershipDocumentNumber;

            selectOwner.SelectedValue = _property.OwnerID;

            selectCategory.SelectedValue = _property.CategoryID;

            inFrontageDirection.Text = _property.FrontageDirection;

            inStreetWidthMeters.Text = _property.StreetWidthMeters.HasValue
                ? _property.StreetWidthMeters.Value.ToString()
                : string.Empty;

            dtpConstruction.Value = _property.ConstructionDate;

            inLatitude.Text = _property.Latitude.ToString();

            inLongitude.Text = _property.Longitude.ToString();

            inDescription.Text = _property.Description;

            inAddress.Text = _property.Address;

            // Property stores districtID only
            // so we find the district to know CityID.
            DistrictLogic district = DistrictLogic.Find(_property.DistrictID);

            if (district != null)
            {
                selectCity.SelectedValue = district.CityID;

                FillDistrictSelect(district.CityID);

                selectDistrict.SelectedValue = _property.DistrictID;
            }
        }

        // =========================
        // Reset Property
        // =========================

        private void ResetProperty()
        {
            _property = null;

            inTitle.Text = string.Empty;
            inOwnershipDocNo.Text = string.Empty;

            selectOwner.SelectedIndex = -1;
            selectCategory.SelectedIndex = -1;

            inFrontageDirection.Text = string.Empty;
            inStreetWidthMeters.Text = string.Empty;

            dtpConstruction.Value = null;

            selectCity.SelectedIndex = -1;

            selectDistrict.Items.Clear();
            selectDistrict.SelectedIndex = -1;

            inLatitude.Text = string.Empty;
            inLongitude.Text = string.Empty;

            inDescription.Text = string.Empty;
            inAddress.Text = string.Empty;
        }

        // =========================
        // Prepare Page
        // =========================

        private void PreparePage()
        {
            FillOwnerSelect();
            FillCategorySelect();
            FillCitySelect();
            LoadDistrictsData();

            if (_mode == PropertyLogic.enMode.AddNew)
            {
                ResetProperty();
            }
            else
            {
                LoadProperty();
            }
        }

        // =========================
        // Validation
        // =========================

        private (bool isValid, string errorMessage) ValidationCheck()
        {
            bool isValid = true;

            List<string> errors = new List<string>();

            inLatitude.BorderColor = Colour.BorderColor.Get();

            inLongitude.BorderColor = Colour.BorderColor.Get();

            inStreetWidthMeters.BorderColor = Colour.BorderColor.Get();

            // Owner
            if (selectOwner.SelectedIndex <= -1)
            {
                errors.Add("Owner is required.");
                isValid = false;
            }

            // Category
            if (selectCategory.SelectedIndex <= -1)
            {
                errors.Add("Category is required.");
                isValid = false;
            }

            // City
            if (selectCity.SelectedIndex <= -1)
            {
                errors.Add("City is required.");
                isValid = false;
            }

            // District
            if (selectDistrict.SelectedIndex <= -1)
            {
                errors.Add("District is required.");
                isValid = false;
            }

            // =========================
            // Latitude
            // =========================

            decimal latitude;

            if (!decimal.TryParse(inLatitude.Text.Trim(), out latitude))
            {
                inLatitude.BorderColor = Color.Red;

                errors.Add("Latitude must be a valid number.");

                isValid = false;
            }
            else if (latitude < -90 || latitude > 90)
            {
                inLatitude.BorderColor = Color.Red;

                errors.Add("Latitude must be between -90 and 90.");

                isValid = false;
            }

            // =========================
            // Longitude
            // =========================

            decimal longitude;

            if (!decimal.TryParse(inLongitude.Text.Trim(), out longitude))
            {
                inLongitude.BorderColor = Color.Red;

                errors.Add("Longitude must be a valid number.");

                isValid = false;
            }
            else if (longitude < -180 || longitude > 180)
            {
                inLongitude.BorderColor = Color.Red;

                errors.Add("Longitude must be between -180 and 180.");

                isValid = false;
            }

            // =========================
            // Street Width
            // Optional
            // =========================

            if (!string.IsNullOrWhiteSpace(inStreetWidthMeters.Text))
            {
                byte streetWidth;

                if (!byte.TryParse(inStreetWidthMeters.Text.Trim(), out streetWidth))
                {
                    inStreetWidthMeters.BorderColor = Color.Red;

                    errors.Add("Street Width must be a valid number.");

                    isValid = false;
                }
            }

            // =========================
            // Construction Date
            // Optional
            // =========================

            if (dtpConstruction.Value.HasValue && dtpConstruction.Value.Value.Date > DateTime.Today)
            {
                errors.Add("Construction Date cannot be in the future.");

                isValid = false;
            }

            return (isValid, string.Join("\n", errors));
        }

        // =========================
        // Events
        // =========================

        private void ucPropertiesAddEdit_Load(object sender, EventArgs e)
        {
            PreparePage();
        }

        private void selectCity_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            if (selectCity.SelectedIndex <= -1 || selectCity.SelectedValue == null)
            {
                selectDistrict.Items.Clear();
                selectDistrict.SelectedIndex = -1;

                return;
            }

            int cityID = Convert.ToInt32(selectCity.SelectedValue);

            FillDistrictSelect(cityID);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var validation = ValidationCheck();

            if (!validation.isValid)
            {
                MessageBox.Show(
                    validation.errorMessage,
                    "Validation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (_mode == PropertyLogic.enMode.AddNew)
            {
                _property = new PropertyLogic();

                _property.CreatedBy = Global.currentUserID;
            }
            else if (_property == null)
            {
                MessageBox.Show(
                    "Property information could not be loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            _property.OwnerID = Convert.ToInt32(selectOwner.SelectedValue);

            _property.CategoryID = Convert.ToInt32(selectCategory.SelectedValue);

            _property.DistrictID = Convert.ToInt32(selectDistrict.SelectedValue);

            _property.Title = string.IsNullOrWhiteSpace(inTitle.Text) ? null : inTitle.Text.Trim();

            _property.OwnershipDocumentNumber = string.IsNullOrWhiteSpace(inOwnershipDocNo.Text)
                ? null
                : inOwnershipDocNo.Text.Trim();

            _property.FrontageDirection = string.IsNullOrWhiteSpace(inFrontageDirection.Text)
                ? null
                : inFrontageDirection.Text.Trim();

            _property.StreetWidthMeters = string.IsNullOrWhiteSpace(inStreetWidthMeters.Text)
                ? (byte?)null
                : Convert.ToByte(inStreetWidthMeters.Text.Trim());

            _property.ConstructionDate = dtpConstruction.Value;

            _property.Latitude = Convert.ToDecimal(inLatitude.Text.Trim());

            _property.Longitude = Convert.ToDecimal(inLongitude.Text.Trim());

            _property.Description = string.IsNullOrWhiteSpace(inDescription.Text)
                ? null
                : inDescription.Text.Trim();

            _property.Address = inAddress.Text.Trim();

            if (_property.Save())
            {
                MessageBox.Show(
                    "Property Information Saved Successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                BackToPropertiesRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "Property Information Save Failed.",
                    "Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            BackToPropertiesRequested?.Invoke(this, EventArgs.Empty);
        }

        // =========================
        // Unused Designer Events
        // =========================

        private void input5_TextChanged(object sender, EventArgs e) { }

        private void label10_Click(object sender, EventArgs e) { }

        private void inLongitude_TextChanged(object sender, EventArgs e) { }

        private void label14_Click(object sender, EventArgs e) { }

        private void inTitle_TextChanged(object sender, EventArgs e) { }

        private void selectCategory_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e) { }
    }
}
