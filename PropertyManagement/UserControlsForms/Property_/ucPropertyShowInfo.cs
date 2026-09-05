using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using PropertyManagement.Business;
using PropertyManagement.UserControlsForms.Property_;

namespace PropertyManagement.UserControlsForms.Properties
{
    public partial class ucPropertyShowInfo : UserControl
    {
        public class UnitListRequestedEventArgs : EventArgs
        {
            public int PropertyID { get; }
            public ucUnits.enUnitType UnitType { get; }

            public UnitListRequestedEventArgs(int propertyID, ucUnits.enUnitType unitType)
            {
                PropertyID = propertyID;
                UnitType = unitType;
            }
        }

        public event EventHandler<UnitListRequestedEventArgs> ShowUnitsRequested;
        public event Action<int> AddResidentialUnitRequested;
        public event Action<int> AddCommercialUnitRequested;

        private readonly int _propertyID;
        private PropertyLogic _property;

        private bool _isMapExpanded = false;
        private Rectangle _normalMapBounds;

        // =========================
        // Constructor
        // =========================

        public ucPropertyShowInfo(ucProperties.PropertyIdEventArgs propertyEventArgs)
        {
            InitializeComponent();

            _propertyID = propertyEventArgs.PropertyID;
        }

        // =========================
        // Reset
        // =========================

        public void ResetAllFields()
        {
            _property = null;

            lblTitle.Text = "???";
            lblID_AddedDate.Text = "???";

            lblCategoryValue.Text = "???";
            lblOwnerShipDocNoValue.Text = "???";
            lblConstructionDateValue.Text = "???";
            lblFrontageDirectionValue.Text = "???";

            lblCityValue.Text = "???";
            lblDistrictValue.Text = "???";
            lblAddress.Text = "???";
            lblCoordinates.Text = "???";

            lblResidentialUnitsValue.Text = "0";
            lblCommercialUnitsValue.Text = "0";

            inDescriptionReadOnly.Text = string.Empty;
        }

        // =========================
        // Load Information
        // =========================

        private void LoadInformation(PropertyLogic property)
        {
            // =========================
            // Header
            // =========================

            lblTitle.Text = string.IsNullOrWhiteSpace(property.Title)
                ? $"Property #{property.PropertyID}"
                : property.Title;

            lblID_AddedDate.Text =
                $"Property ID : {property.PropertyID}   |   Added {property.CreatedAt:dd MMMM yyyy}";

            // =========================
            // Property Information
            // =========================

            CategoryLogic category = CategoryLogic.Find(property.CategoryID);

            lblCategoryValue.Text = category != null ? category.CategoryNameEn : "Unknown";

            lblOwnerShipDocNoValue.Text = string.IsNullOrWhiteSpace(
                property.OwnershipDocumentNumber
            )
                ? "N/A"
                : property.OwnershipDocumentNumber;

            lblConstructionDateValue.Text = property.ConstructionDate.HasValue
                ? property.ConstructionDate.Value.ToString("yyyy/M/d")
                : "N/A";

            lblFrontageDirectionValue.Text = string.IsNullOrWhiteSpace(property.FrontageDirection)
                ? "N/A"
                : property.FrontageDirection;

            // =========================
            // Location
            // =========================

            DistrictLogic district = DistrictLogic.Find(property.DistrictID);

            if (district != null)
            {
                lblDistrictValue.Text = district.DistrictNameEn;

                CityLogic city = CityLogic.Find(district.CityID);

                lblCityValue.Text = city != null ? city.CityNameEn : "Unknown";
            }
            else
            {
                lblDistrictValue.Text = "Unknown";
                lblCityValue.Text = "Unknown";
            }

            lblAddress.Text = string.IsNullOrWhiteSpace(property.Address)
                ? "N/A"
                : property.Address;

            lblCoordinates.Text = $"{property.Latitude}, {property.Longitude}";

            // =========================
            // Description
            // =========================

            inDescriptionReadOnly.Text = string.IsNullOrWhiteSpace(property.Description)
                ? "No description available."
                : property.Description;

            // =========================
            // Units Statistics
            // =========================

            LoadUnitsCount();
        }

        // =========================
        // Units Count
        // =========================

        private void LoadUnitsCount()
        {
            DataTable residentialUnits =
                ResidentialPropertyDetailLogic.GetAllResidentialPropertyDetails();

            if (residentialUnits != null && residentialUnits.Columns.Contains("PropertyID"))
            {
                lblResidentialUnitsValue.Text = residentialUnits
                    .Select($"PropertyID = {_propertyID}")
                    .Length.ToString();
            }
            else
            {
                lblResidentialUnitsValue.Text = "0";
            }

            DataTable commercialUnits =
                CommercialPropertyDetailLogic.GetAllCommercialPropertyDetails();

            if (commercialUnits != null && commercialUnits.Columns.Contains("PropertyID"))
            {
                lblCommercialUnitsValue.Text = commercialUnits
                    .Select($"PropertyID = {_propertyID}")
                    .Length.ToString();
            }
            else
            {
                lblCommercialUnitsValue.Text = "0";
            }
        }

        // =========================
        // Map
        // =========================

        private async Task LoadMap()
        {
            if (_property == null)
                return;

            double latitude = Convert.ToDouble(_property.Latitude);
            double longitude = Convert.ToDouble(_property.Longitude);

            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lng = longitude.ToString(CultureInfo.InvariantCulture);

            await webViewMap.EnsureCoreWebView2Async();

            webViewMap.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            webViewMap.CoreWebView2.Settings.AreDevToolsEnabled = false;

            string html =
                $@"
<!DOCTYPE html>

<html>

<head>

    <meta charset='utf-8' />

    <meta
        name='viewport'
        content='width=device-width, initial-scale=1.0'
    />

    <link
        rel='stylesheet'
        href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css'
    />

    <style>

        html,
        body,
        #map
        {{
            width: 100%;
            height: 100%;
            margin: 0;
            padding: 0;
        }}

        body
        {{
            opacity: 1;
            transition: opacity 150ms ease;
        }}

    </style>

</head>

<body>

    <div id='map'></div>

    <script
        src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'>
    </script>

    <script>

        const latitude = {lat};
        const longitude = {lng};

        const map = L.map('map').setView(
            [latitude, longitude],
            16
        );

        L.tileLayer(
            'https://tile.openstreetmap.org/{{z}}/{{x}}/{{y}}.png',
            {{
                maxZoom: 19,
                attribution: '&copy; OpenStreetMap contributors'
            }}
        ).addTo(map);

        L.marker(
            [latitude, longitude]
        )
        .addTo(map)
        .bindPopup('Property Location')
        .openPopup();


        function fadeOutMap()
        {{
            document.body.style.opacity = '0';
        }}

        function fadeInMap()
        {{
            document.body.style.opacity = '1';
        }}

    </script>

</body>

</html>";

            webViewMap.NavigateToString(html);
        }

        // =========================
        // Public Load
        // =========================

        public void LoadPropertyInformation()
        {
            _property = PropertyLogic.Find(_propertyID);

            if (_property == null)
            {
                MessageBox.Show(
                    $"No Property was found with ID {_propertyID}.",
                    "Property Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ResetAllFields();

                return;
            }

            LoadInformation(_property);
        }

        // =========================
        // Map Actions
        // =========================

        private async Task FadeOutMap()
        {
            if (webViewMap.CoreWebView2 == null)
                return;

            await webViewMap.CoreWebView2.ExecuteScriptAsync("fadeOutMap();");

            await Task.Delay(150);
        }

        private async Task FadeInMap()
        {
            if (webViewMap.CoreWebView2 == null)
                return;

            await Task.Delay(30);

            await webViewMap.CoreWebView2.ExecuteScriptAsync("fadeInMap();");
        }

        // =========================
        // Events
        // =========================

        private async void ucPropertyShowInfo_Load(object sender, EventArgs e)
        {
            LoadPropertyInformation();

            _normalMapBounds = pnlMap.Bounds;

            if (_property != null)
                await LoadMap();

            // For Future
        }

        private void ShowGoogleMap_Click(object sender, EventArgs e)
        {
            if (_property == null)
                return;

            string latitude = _property.Latitude.ToString(CultureInfo.InvariantCulture);
            string longitude = _property.Longitude.ToString(CultureInfo.InvariantCulture);

            string url =
                $"https://www.google.com/maps/search/?api=1&query={latitude}%2C{longitude}";

            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }

        private void lblCoordinates_Click(object sender, EventArgs e)
        {
            if (_property == null)
                return;

            string coordinates = $"{_property.Latitude}, {_property.Longitude}";

            Clipboard.SetText(coordinates);

            Helpers.NotificationAntdUIStyle.Show(FindForm(), "Coordinates Copied.", "Success.");
        }

        private async void btnExpandMap_Click(object sender, EventArgs e)
        {
            if (_property == null || webViewMap.CoreWebView2 == null)
                return;

            btnExpandMap.Enabled = false;

            await FadeOutMap();

            if (!_isMapExpanded)
            {
                pnlMap.BringToFront();

                pnlMap.Bounds = new Rectangle(
                    20,
                    65,
                    ClientSize.Width - 40,
                    ClientSize.Height - 85
                );

                _isMapExpanded = true;
                btnExpandMap.Text = "Collapse [-]";
            }
            else
            {
                pnlMap.Bounds = _normalMapBounds;

                _isMapExpanded = false;
                btnExpandMap.Text = "Expand [+]";
            }

            await FadeInMap();

            btnExpandMap.Enabled = true;
        }

        // =========================
        // Unused Designer Events
        // =========================

        private void panel4_Click(object sender, EventArgs e) { }

        private void lblGenderValue_Click(object sender, EventArgs e) { }

        private void label16_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void inDescriptionReadOnly_TextChanged(object sender, EventArgs e) { }

        private void panel3_Click(object sender, EventArgs e) { }

        private void lblResidentialUnitsValue_Click(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e) { }

        private void lblCommercialUnitsValue_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void btnShowCommercial_Click(object sender, EventArgs e)
        {
            ShowUnitsRequested?.Invoke(
                this,
                new UnitListRequestedEventArgs(_propertyID, ucUnits.enUnitType.Commercial)
            );
        }

        private void btnShowResidential_Click(object sender, EventArgs e)
        {
            ShowUnitsRequested?.Invoke(
                this,
                new UnitListRequestedEventArgs(_propertyID, ucUnits.enUnitType.Residential)
            );
        }

        private void btnAddResidential_Click(object sender, EventArgs e)
        {
            AddResidentialUnitRequested?.Invoke(_propertyID);
        }

        private void btnAddCommercial_Click(object sender, EventArgs e)
        {
            AddCommercialUnitRequested?.Invoke(_propertyID);
        }
    }
}
