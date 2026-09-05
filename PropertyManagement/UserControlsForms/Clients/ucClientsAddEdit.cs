using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.Clients
{
    public partial class ucClientsAddEdit : UserControl
    {
        private readonly ClientLogic.enMode _mode;
        private readonly int? _clientID;
        private ClientLogic _client;

        public event EventHandler BackToClientsRequested;

        public ucClientsAddEdit(ucClients.ClientEventArgs e)
        {
            InitializeComponent();

            _mode = e.Mode;
            _clientID = e.ClientID;
        }

        private void FillNationalitySelect()
        {
            if (selectNationality.Items.Count > 0)
                return;

            DataTable countriesTable = CountryLogic.GetAllCountries();

            if (countriesTable == null)
            {
                MessageBox.Show(
                    "Countries not loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            foreach (DataRow row in countriesTable.Rows)
            {
                SelectItem item = new SelectItem(
                    1,
                    null,
                    row["CountryNameEn"].ToString(),
                    Convert.ToInt32(row["CountryID"])
                );

                selectNationality.Items.Add(item);
            }
        }

        private void FillGenderSelect()
        {
            if (selectGender.Items.Count > 0)
                return;

            selectGender.Items.Add(
                new SelectItem(1, null, "Male", (byte)ClientLogic.enGender.Male)
            );

            selectGender.Items.Add(
                new SelectItem(2, null, "Female", (byte)ClientLogic.enGender.Female)
            );
        }

        private void LoadClient()
        {
            if (!_clientID.HasValue)
            {
                BackToClientsRequested?.Invoke(this, EventArgs.Empty);
                return;
            }

            _client = ClientLogic.Find(_clientID.Value);

            if (_client == null)
            {
                MessageBox.Show(
                    $"The client with ID {_clientID} was not found.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                BackToClientsRequested?.Invoke(this, EventArgs.Empty);
                return;
            }

            inFirstName.Text = _client.FirstName;
            inMiddleName.Text = _client.MiddleName;
            inLastName.Text = _client.LastName;
            inNationalNo.Text = _client.NationalNo;

            selectNationality.SelectedValue = _client.NationalityCountryID;

            selectGender.SelectedValue = _client.Gender.HasValue
                ? (byte)_client.Gender.Value
                : (object)null;

            dtpDateOfBirth.Value = _client.DateOfBirth;

            switchStatus.Checked = _client.IsActive;

            inPhone.Text = _client.PhoneNumber;
            inEmail.Text = _client.Email;

            lblTitle.Text = "Client Edit";
            btnSave.Text = "Save Client";
        }

        private void ResetClient()
        {
            _client = null;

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

            lblTitle.Text = "Client Add";
            btnSave.Text = "Save Client";
        }

        private void PreparePage()
        {
            FillNationalitySelect();
            FillGenderSelect();

            if (_mode == ClientLogic.enMode.AddNew)
            {
                ResetClient();
            }
            else
            {
                LoadClient();
            }
        }

        private (bool isValid, string errorMessage) ValidationCheck()
        {
            bool isValid = true;
            List<string> errors = new List<string>();

            inFirstName.BorderColor = Colour.BorderColor.Get();
            inMiddleName.BorderColor = Colour.BorderColor.Get();
            inLastName.BorderColor = Colour.BorderColor.Get();
            inNationalNo.BorderColor = Colour.BorderColor.Get();
            inPhone.BorderColor = Colour.BorderColor.Get();
            inEmail.BorderColor = Colour.BorderColor.Get();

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
                !string.IsNullOrWhiteSpace(inMiddleName.Text)
                && !Regex.IsMatch(inMiddleName.Text.Trim(), namePattern)
            )
            {
                inMiddleName.BorderColor = Color.Red;
                errors.Add("Middle Name must be letters only.");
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

        private void ucClientsAddEdit_Load(object sender, EventArgs e)
        {
            PreparePage();
        }

        private void switchStatus_CheckedChanged(object sender, BoolEventArgs e)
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

            if (_mode == ClientLogic.enMode.AddNew)
            {
                _client = new ClientLogic();
                _client.CreatedBy = Global.currentUserID;
            }
            else if (_client == null)
            {
                MessageBox.Show(
                    "Client information could not be loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            _client.FirstName = inFirstName.Text.Trim();

            _client.MiddleName = string.IsNullOrWhiteSpace(inMiddleName.Text)
                ? string.Empty
                : inMiddleName.Text.Trim();

            _client.LastName = inLastName.Text.Trim();
            _client.NationalNo = inNationalNo.Text.Trim();

            _client.Gender = (ClientLogic.enGender)Convert.ToByte(selectGender.SelectedValue);

            _client.DateOfBirth = dtpDateOfBirth.Value;

            _client.NationalityCountryID = Convert.ToInt32(selectNationality.SelectedValue);

            _client.IsActive = switchStatus.Checked;
            _client.PhoneNumber = inPhone.Text.Trim();
            _client.Email = inEmail.Text.Trim();

            if (_client.Save())
            {
                MessageBox.Show(
                    "Client Information Saved Successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                BackToClientsRequested?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show(
                    "Client Information Save Failed.",
                    "Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            BackToClientsRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
