using System;
using System.Data;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Owners
{
    public partial class ucOwnerShowInfo : UserControl
    {
        private readonly int _ownerID;
        private OwnerLogic _owner;
        private readonly TablePager _pager;

        public ucOwnerShowInfo(ucOwners.OwnerIdEventArgs ownerEventArgs)
        {
            InitializeComponent();

            _ownerID = ownerEventArgs.OwnerID;

            _pager = new TablePager(table1, pagination1, label8, 4);
        }

        public void ResetAllFields()
        {
            _owner = null;

            lblName.Text = "???";
            lblID_AddedDate.Text = "???";

            lblCountry.Text = "???";
            lblNationalNoValue.Text = "???";
            lblDateOfBirth.Text = "???";
            lblGenderValue.Text = "???";

            avGendor.ImageSvg = null;

            lblPropertiesValue.Text = "???";
            lblCommercialUnitsValue.Text = "???";
            lblResidentialUnitsValue.Text = "???";
            lblActiveContractsValue.Text = "???";

            tagStatus.Text = "???";
            tagStatus.Type = TTypeMini.Error;

            lblEmailValue.Text = "???";
            lblPhoneValue.Text = "???";

            btnCopyPhone.Enabled = false;
            btnEmailCopy.Enabled = false;

            pictureCountryFlag.CancelAsync();
            pictureCountryFlag.Image = null;

            _pager.SetData(new DataTable());
        }

        private void LoadInformation(OwnerLogic owner)
        {
            // =========================
            // Basic Information
            // =========================

            lblName.Text = string.IsNullOrWhiteSpace(owner.MiddleName)
                ? $"{owner.FirstName} {owner.LastName}"
                : $"{owner.FirstName} {owner.MiddleName} {owner.LastName}";

            lblID_AddedDate.Text =
                $"Owner ID : {owner.OwnerID}   |   Added {owner.CreatedAt:dd MMMM yyyy}";

            // =========================
            // Personal Information
            // =========================

            lblNationalNoValue.Text = string.IsNullOrWhiteSpace(owner.NationalNo)
                ? "N/A"
                : owner.NationalNo;

            lblDateOfBirth.Text = owner.DateOfBirth.HasValue
                ? owner.DateOfBirth.Value.ToString("dd MMM yyyy")
                : "N/A";

            if (owner.Gender == OwnerLogic.enGender.Male)
            {
                lblGenderValue.Text = "Male";
                avGendor.ImageSvg = AppIcons.Male;
            }
            else if (owner.Gender == OwnerLogic.enGender.Female)
            {
                lblGenderValue.Text = "Female";
                avGendor.ImageSvg = AppIcons.Female;
            }
            else
            {
                lblGenderValue.Text = "N/A";
                avGendor.ImageSvg = null;
            }

            // =========================
            // Nationality
            // =========================

            CountryLogic country = CountryLogic.Find(owner.NationalityCountryID);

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

            // =========================
            // Statistics
            // =========================

            lblPropertiesValue.Text = PropertyLogic.CountPropertiesToOwner(_ownerID).ToString();

            lblCommercialUnitsValue.Text = CommercialPropertyDetailLogic
                .CountCommercialPropertyDetailsToOwner(_ownerID)
                .ToString();

            lblResidentialUnitsValue.Text = ResidentialPropertyDetailLogic
                .CountResidentialPropertyDetailsToOwner(_ownerID)
                .ToString();

            lblActiveContractsValue.Text = OwnerLogic
                .CountActiveContractsToOwner(_ownerID)
                .ToString();

            // =========================
            // Status
            // =========================

            tagStatus.Text = owner.isActive ? "Active" : "Inactive";

            tagStatus.Type = owner.isActive ? TTypeMini.Success : TTypeMini.Error;

            // =========================
            // Contact Information
            // =========================

            lblEmailValue.Text = string.IsNullOrWhiteSpace(owner.Email) ? "N/A" : owner.Email;

            lblPhoneValue.Text = string.IsNullOrWhiteSpace(owner.PhoneNumber)
                ? "N/A"
                : owner.PhoneNumber;

            btnCopyPhone.Enabled = !string.IsNullOrWhiteSpace(owner.PhoneNumber);

            btnEmailCopy.Enabled = !string.IsNullOrWhiteSpace(owner.Email);

            // =========================
            // Properties Table
            // =========================

            DataTable propertiesTable = PropertyLogic.GetAllPropertiesToOwner(_ownerID);

            _pager.SetData(propertiesTable);

            table1.Refresh();
        }

        public void LoadOwnerInformation()
        {
            _owner = OwnerLogic.Find(_ownerID);

            if (_owner == null)
            {
                MessageBox.Show(
                    $"No Owner was found with ID {_ownerID}.",
                    "Owner Not Found.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ResetAllFields();

                return;
            }

            LoadInformation(_owner);
        }

        private void ucOwnerShowInfo_Load(object sender, EventArgs e)
        {
            LoadOwnerInformation();
        }

        private void btnCopyPhone_Click(object sender, EventArgs e)
        {
            if (_owner == null)
                return;

            if (string.IsNullOrWhiteSpace(_owner.PhoneNumber))
                return;

            Clipboard.SetText(_owner.PhoneNumber);

            NotificationAntdUIStyle.Show((Form)FindForm(), "Phone Number Copied!.", "Success");
        }

        private void btnEmailCopy_Click(object sender, EventArgs e)
        {
            if (_owner == null)
                return;

            if (string.IsNullOrWhiteSpace(_owner.Email))
                return;

            Clipboard.SetText(_owner.Email);

            NotificationAntdUIStyle.Show((Form)FindForm(), "Email Copied!.", "Success");
        }
    }
}
