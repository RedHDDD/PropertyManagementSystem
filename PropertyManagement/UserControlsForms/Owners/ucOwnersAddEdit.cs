using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Owners
{
    public partial class ucOwnersAddEdit : UserControl
    {
        private readonly OwnerLogic.enMode _mode;
        private readonly int? _ownerID;
        private OwnerLogic _owner;

        public event EventHandler BackToOwnersRequested;

        public ucOwnersAddEdit(ucOwners.OwnerEventArgs e)
        {
            InitializeComponent();

            _mode = e.Mode;
            _ownerID = e.OwnerID;
        }

        private void FillNationalitySelect()
        {
            if (selectNationality.Items.Count > 0)
                return;

            DataTable dt = CountryLogic.GetAllCountries();

            if (dt == null)
            {
                MessageBox.Show(
                    "Countries not loaded.",
                    "ERROR",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            foreach (DataRow dr in dt.Rows)
            {
                AntdUI.SelectItem item = new AntdUI.SelectItem(
                    1,
                    null,
                    dr["CountryNameEn"].ToString(),
                    Convert.ToInt32(dr["CountryID"])
                );

                selectNationality.Items.Add(item);
            }
        }

        private void FillGenderSelect()
        {
            if (selectGender.Items.Count > 0)
                return;

            selectGender.Items.Add(
                new AntdUI.SelectItem(1, null, "Male", (byte)OwnerLogic.enGender.Male)
            );

            selectGender.Items.Add(
                new AntdUI.SelectItem(2, null, "Female", (byte)OwnerLogic.enGender.Female)
            );
        }

        private void LoadOwner()
        {
            _owner = OwnerLogic.Find((int)_ownerID);

            if (_owner == null)
            {
                MessageBox.Show(
                    $"The owner with ID {_ownerID} not found!",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                BackToOwnersRequested?.Invoke(this, EventArgs.Empty);
                return;
            }

            inFirstName.Text = _owner.FirstName;
            inMiddleName.Text = _owner.MiddleName;
            inLastName.Text = _owner.LastName;

            inNationalNo.Text = _owner.NationalNo;

            selectNationality.SelectedValue = _owner.NationalityCountryID;

            selectGender.SelectedValue = _owner.Gender.HasValue
                ? (byte)_owner.Gender.Value
                : (object)null;

            dtpDateOfBirth.Value = _owner.DateOfBirth;

            switchStatus.Checked = _owner.isActive;

            inPhone.Text = _owner.PhoneNumber;
            inEmail.Text = _owner.Email;

            label1.Text = "Owner Edit";
        }

        private void ResetOwner()
        {
            inFirstName.Text = string.Empty;
            inMiddleName.Text = string.Empty;
            inLastName.Text = string.Empty;

            inNationalNo.Text = string.Empty;

            selectNationality.SelectedIndex = -1;
            selectGender.SelectedIndex = -1;

            dtpDateOfBirth.Value = null;

            switchStatus.Checked = true;

            inPhone.Text = string.Empty;
            inEmail.Text = string.Empty;

            label1.Text = "Owner Add";
        }

        private void PreparePage()
        {
            FillNationalitySelect();
            FillGenderSelect();

            if (_mode == OwnerLogic.enMode.AddNew)
            {
                ResetOwner();
            }
            else
            {
                LoadOwner();
            }
        }

        private void ucOwnersAddEdit_Load(object sender, EventArgs e)
        {
            PreparePage();
        }

        private void switch1_CheckedChanged(object sender, BoolEventArgs e)
        {
            if (switchStatus.Checked)
            {
                badge1.Text = "Active";
                badge1.Fill = Color.DarkGreen;
            }
            else
            {
                badge1.Text = "Inactive";
                badge1.Fill = Color.Red;
            }
        }

        private (bool isValid, string errorMessage) ValidationCheck()
        {
            bool isValid = true;
            List<string> errors = new List<string>();

            inFirstName.BorderColor = AntdUI.Colour.BorderColor.Get();
            inMiddleName.BorderColor = AntdUI.Colour.BorderColor.Get();
            inLastName.BorderColor = AntdUI.Colour.BorderColor.Get();
            inNationalNo.BorderColor = AntdUI.Colour.BorderColor.Get();
            inPhone.BorderColor = AntdUI.Colour.BorderColor.Get();
            inEmail.BorderColor = AntdUI.Colour.BorderColor.Get();

            // =========================
            // Required fields
            // =========================

            if (string.IsNullOrWhiteSpace(inFirstName.Text))
            {
                inFirstName.BorderColor = Color.Red;
                errors.Add("First Name is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(inLastName.Text))
            {
                inLastName.BorderColor = Color.Red;
                errors.Add("Last Name is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(inNationalNo.Text))
            {
                inNationalNo.BorderColor = Color.Red;
                errors.Add("National Number is required.");
                isValid = false;
            }

            if (selectNationality.SelectedIndex <= -1)
            {
                errors.Add("Nationality is required.");
                isValid = false;
            }

            if (selectGender.SelectedIndex <= -1)
            {
                errors.Add("Gender is required.");
                isValid = false;
            }

            if (!dtpDateOfBirth.Value.HasValue)
            {
                errors.Add("Date of Birth is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(inPhone.Text))
            {
                inPhone.BorderColor = Color.Red;
                errors.Add("Phone number is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(inEmail.Text))
            {
                inEmail.BorderColor = Color.Red;
                errors.Add("Email is required.");
                isValid = false;
            }

            // =========================
            // Format validation
            // =========================

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            string phonePattern = @"^\+?\d{9,15}$";
            string namePattern = @"^[\p{L}\s]+$";

            if (
                !string.IsNullOrWhiteSpace(inFirstName.Text)
                && !Regex.IsMatch(inFirstName.Text.Trim(), namePattern)
            )
            {
                inFirstName.BorderColor = Color.Red;
                errors.Add("First Name must be letters only.");
                isValid = false;
            }

            if (
                !string.IsNullOrWhiteSpace(inLastName.Text)
                && !Regex.IsMatch(inLastName.Text.Trim(), namePattern)
            )
            {
                inLastName.BorderColor = Color.Red;
                errors.Add("Last Name must be letters only.");
                isValid = false;
            }

            if (
                !string.IsNullOrWhiteSpace(inMiddleName.Text)
                && !Regex.IsMatch(inMiddleName.Text.Trim(), namePattern)
            )
            {
                inMiddleName.BorderColor = Color.Red;
                errors.Add("Middle Name must be letters only.");
                isValid = false;
            }

            if (
                !string.IsNullOrWhiteSpace(inNationalNo.Text)
                && inNationalNo.Text.Trim().Length > 20
            )
            {
                inNationalNo.BorderColor = Color.Red;
                errors.Add("National Number must not exceed 20 characters.");
                isValid = false;
            }

            if (dtpDateOfBirth.Value.HasValue && dtpDateOfBirth.Value.Value.Date > DateTime.Today)
            {
                errors.Add("Date of Birth cannot be in the future.");
                isValid = false;
            }

            if (
                !string.IsNullOrWhiteSpace(inPhone.Text)
                && !Regex.IsMatch(inPhone.Text.Trim(), phonePattern)
            )
            {
                inPhone.BorderColor = Color.Red;
                errors.Add("Phone must be 9-15 digits and may start with '+' (e.g., +966...).");
                isValid = false;
            }

            if (
                !string.IsNullOrWhiteSpace(inEmail.Text)
                && !Regex.IsMatch(inEmail.Text.Trim(), emailPattern)
            )
            {
                inEmail.BorderColor = Color.Red;
                errors.Add("Invalid email format.");
                isValid = false;
            }

            return (isValid, string.Join("\n", errors));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var validation = ValidationCheck();

            if (!validation.isValid)
            {
                MessageBox.Show(
                    validation.errorMessage,
                    "Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (_mode == OwnerLogic.enMode.AddNew)
            {
                _owner = new OwnerLogic();
                _owner.CreatedBy = Global.currentUserID;
            }

            _owner.FirstName = inFirstName.Text.Trim();

            if (string.IsNullOrWhiteSpace(inMiddleName.Text))
                _owner.MiddleName = string.Empty;
            else
                _owner.MiddleName = inMiddleName.Text.Trim();

            _owner.LastName = inLastName.Text.Trim();

            _owner.NationalNo = inNationalNo.Text.Trim();

            _owner.NationalityCountryID = Convert.ToInt32(selectNationality.SelectedValue);

            _owner.Gender = (OwnerLogic.enGender)Convert.ToByte(selectGender.SelectedValue);

            _owner.DateOfBirth = dtpDateOfBirth.Value;

            _owner.isActive = switchStatus.Checked;

            _owner.PhoneNumber = inPhone.Text.Trim();
            _owner.Email = inEmail.Text.Trim();

            if (_owner.Save())
            {
                MessageBox.Show(
                    "Owner Information Saved Successfully.",
                    "Success.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                BackToOwnersRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "Owner Information Save Failed.",
                    "Failed.",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
