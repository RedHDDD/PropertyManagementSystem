using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AntdUI;
using PropertyManagement.Business;
using PropertyManagement.Helpers;

namespace PropertyManagement.UserControlsForms.RentalContracts
{
    public partial class ucRentalContractShowInfo : UserControl
    {
        private readonly int _rentalContractID;

        private DataTable _installmentsData;
        private DataRow _selectedInstallment;

        private AntdUI.Button _btnAddPayment;

        public ucRentalContractShowInfo(ucRentalContracts.RentalContractIdEventArgs e)
        {
            InitializeComponent();

            _rentalContractID = e.RentalContractID;

            table1.Columns = new ColumnCollection
            {
                new Column("InstallmentNumber", "Installment #"),
                new Column("DueDate", "Due Date"),
                new Column("Amount", "Amount"),
                new Column("Paid", "Paid"),
                new Column("Remaining", "Remaining"),
                new Column("StatusDisplay", "Status"),
            };

            table1.CellClick -= table1_CellClick;
            table1.CellClick += table1_CellClick;

            CreateAddPaymentButton();
        }

        // =========================
        // Add Payment Button
        // =========================

        private void CreateAddPaymentButton()
        {
            _btnAddPayment = new AntdUI.Button();

            _btnAddPayment.Text = "+ Add Payment";
            _btnAddPayment.Type = TTypeMini.Primary;

            _btnAddPayment.Height = 40;
            _btnAddPayment.Dock = DockStyle.Bottom;

            _btnAddPayment.Enabled = false;

            _btnAddPayment.Click += btnAddPayment_Click;

            if (lblPaymentMethodValue.Parent != null)
            {
                lblPaymentMethodValue.Parent.Controls.Add(_btnAddPayment);

                _btnAddPayment.BringToFront();
            }
        }

        // =========================
        // Reset
        // =========================

        private void ResetAllFields()
        {
            lblName.Text = "???";

            lblID_AddedDate.Text = "???";

            lblTotalRentValue.Text = "SAR 0.00";

            lblTotalPaidValue.Text = "SAR 0.00";

            lblRemingingValue.Text = "SAR 0.00";

            lblSecurityDepositValue.Text = "SAR 0.00";

            tagsStatusOfContract.Text = "N/A";

            tagsStatusOfContract.Type = TTypeMini.Default;

            _installmentsData = null;
            _selectedInstallment = null;

            table1.DataSource = null;

            ResetInstallmentInformation();

            _btnAddPayment.Enabled = false;
        }

        // =========================
        // Contract Information
        // =========================

        private bool LoadContractInformation()
        {
            DataTable contractTable = RentalContractLogic.GetRentalContractDisplayInfo(
                _rentalContractID
            );

            if (contractTable == null || contractTable.Rows.Count == 0)
            {
                MessageBox.Show(
                    $"Rental Contract #{_rentalContractID} was not found.",
                    "Contract Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return false;
            }

            DataRow row = contractTable.Rows[0];

            string clientName = Convert.ToString(row["ClientName"]);

            DateTime createdAt = Convert.ToDateTime(row["CreatedAt"]);

            decimal totalRent = Convert.ToDecimal(row["RentAmount"]);

            decimal totalPaid = Convert.ToDecimal(row["TotalPaid"]);

            decimal remaining = totalRent - totalPaid;

            if (remaining < 0)
                remaining = 0;

            decimal securityDeposit =
                row["SecurityDeposit"] == DBNull.Value
                    ? 0m
                    : Convert.ToDecimal(row["SecurityDeposit"]);

            string status = Convert.ToString(row["StatusNameEn"]);

            lblName.Text = clientName;

            lblID_AddedDate.Text =
                $"Contract ID : {_rentalContractID}                 Added {createdAt:dd MMMM yyyy}";

            lblTotalRentValue.Text = $"SAR {totalRent:N2}";

            lblTotalPaidValue.Text = $"SAR {totalPaid:N2}";

            lblRemingingValue.Text = $"SAR {remaining:N2}";

            lblSecurityDepositValue.Text = $"SAR {securityDeposit:N2}";

            LoadContractStatus(status);

            return true;
        }

        private void LoadContractStatus(string status)
        {
            tagsStatusOfContract.Text = status;

            switch (status)
            {
                case "Active":

                    tagsStatusOfContract.Type = TTypeMini.Success;

                    break;

                case "Completed":

                    tagsStatusOfContract.Type = TTypeMini.Primary;

                    break;

                case "Expired":

                    tagsStatusOfContract.Type = TTypeMini.Warn;

                    break;

                case "Canceled":

                    tagsStatusOfContract.Type = TTypeMini.Error;

                    break;

                case "Suspended":

                    tagsStatusOfContract.Type = TTypeMini.Info;

                    break;

                default:

                    tagsStatusOfContract.Type = TTypeMini.Default;

                    break;
            }
        }

        // =========================
        // Installments
        // =========================

        private void LoadInstallments(int? selectedInstallmentID = null)
        {
            DataTable installmentsTable = RentalContractLogic.GetInstallmentsByRentalContract(
                _rentalContractID
            );

            if (installmentsTable == null)
            {
                table1.DataSource = null;

                ResetInstallmentInformation();

                return;
            }

            PrepareInstallmentsTable(installmentsTable);

            _installmentsData = installmentsTable;

            table1.DataSource = _installmentsData;

            table1.Refresh();

            if (_installmentsData.Rows.Count == 0)
            {
                ResetInstallmentInformation();

                return;
            }

            DataRow rowToLoad = null;

            if (selectedInstallmentID.HasValue)
            {
                rowToLoad = _installmentsData
                    .AsEnumerable()
                    .FirstOrDefault(row =>
                        Convert.ToInt32(row["InstallmentID"]) == selectedInstallmentID.Value
                    );
            }

            if (rowToLoad == null)
            {
                rowToLoad = _installmentsData.Rows[0];
            }

            LoadInstallmentInformation(rowToLoad);
        }

        private void PrepareInstallmentsTable(DataTable installmentsTable)
        {
            if (!installmentsTable.Columns.Contains("StatusDisplay"))
            {
                installmentsTable.Columns.Add("StatusDisplay", typeof(object));
            }

            foreach (DataRow row in installmentsTable.Rows)
            {
                decimal paid = Convert.ToDecimal(row["Paid"]);

                decimal remaining = Convert.ToDecimal(row["Remaining"]);

                DateTime dueDate = Convert.ToDateTime(row["DueDate"]).Date;

                string status;
                TTypeMini type;

                if (remaining <= 0)
                {
                    status = "Paid";

                    type = TTypeMini.Success;
                }
                else if (paid > 0)
                {
                    status = "Partial";

                    type = TTypeMini.Primary;
                }
                else if (dueDate < DateTime.Today)
                {
                    status = "Overdue";

                    type = TTypeMini.Error;
                }
                else
                {
                    status = "Pending";

                    type = TTypeMini.Warn;
                }

                row["StatusDisplay"] = new CellTag { Text = status, Type = type };
            }
        }

        // =========================
        // Selected Installment
        // =========================

        private void LoadInstallmentInformation(DataRow row)
        {
            _selectedInstallment = row;

            int installmentID = Convert.ToInt32(row["InstallmentID"]);

            int installmentNumber = Convert.ToInt32(row["InstallmentNumber"]);

            decimal amount = Convert.ToDecimal(row["Amount"]);

            decimal paid = Convert.ToDecimal(row["Paid"]);

            decimal remaining = Convert.ToDecimal(row["Remaining"]);

            lblInstallmentAmoutValue.Text = $"SAR {amount:N2}";

            lblPaidValue.Text = $"SAR {paid:N2}";

            lblInstallmentRemainingValue.Text = $"SAR {remaining:N2}";

            LoadPaymentMethods(installmentID);

            UpdateInstallmentTitle(installmentNumber);

            _btnAddPayment.Enabled = remaining > 0;
        }

        private void LoadPaymentMethods(int installmentID)
        {
            DataTable paymentsTable = RentalContractLogic.GetPaymentsByInstallment(installmentID);

            if (paymentsTable == null || paymentsTable.Rows.Count == 0)
            {
                lblPaymentMethodValue.Text = "No Payments";

                return;
            }

            string[] methods = paymentsTable
                .AsEnumerable()
                .Where(row => row["PaymentMethod"] != DBNull.Value)
                .Select(row => Convert.ToString(row["PaymentMethod"]))
                .Where(method => !string.IsNullOrWhiteSpace(method))
                .Distinct()
                .ToArray();

            lblPaymentMethodValue.Text = methods.Length == 0 ? "N/A" : string.Join(" / ", methods);
        }

        private void ResetInstallmentInformation()
        {
            _selectedInstallment = null;

            lblInstallmentAmoutValue.Text = "SAR 0.00";

            lblPaidValue.Text = "SAR 0.00";

            lblInstallmentRemainingValue.Text = "SAR 0.00";

            lblPaymentMethodValue.Text = "N/A";

            if (_btnAddPayment != null)
            {
                _btnAddPayment.Enabled = false;
            }

            UpdateInstallmentTitle(null);
        }

        // =========================
        // Installment Title
        // =========================

        private void UpdateInstallmentTitle(int? installmentNumber)
        {
            UpdateInstallmentTitle(this.Controls, installmentNumber);
        }

        private bool UpdateInstallmentTitle(
            Control.ControlCollection controls,
            int? installmentNumber
        )
        {
            foreach (Control control in controls)
            {
                AntdUI.Label label = control as AntdUI.Label;

                if (label != null && label.Text.StartsWith("Payments for installment"))
                {
                    label.Text = installmentNumber.HasValue
                        ? $"Payments for installment #{installmentNumber.Value}"
                        : "Payments for installment";

                    return true;
                }

                if (
                    control.HasChildren
                    && UpdateInstallmentTitle(control.Controls, installmentNumber)
                )
                {
                    return true;
                }
            }

            return false;
        }

        // =========================
        // Add Payment
        // =========================

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            if (_selectedInstallment == null)
            {
                MessageBox.Show(
                    "Please select an installment first.",
                    "Installment Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            ShowAddPaymentModal(_selectedInstallment);
        }

        private void ShowAddPaymentModal(DataRow installmentRow)
        {
            int installmentID = Convert.ToInt32(installmentRow["InstallmentID"]);

            int installmentNumber = Convert.ToInt32(installmentRow["InstallmentNumber"]);

            decimal installmentAmount = Convert.ToDecimal(installmentRow["Amount"]);

            decimal alreadyPaid = Convert.ToDecimal(installmentRow["Paid"]);

            decimal remaining = Convert.ToDecimal(installmentRow["Remaining"]);

            if (remaining <= 0)
            {
                MessageBox.Show(
                    "This installment is already fully paid.",
                    "Installment Paid",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            AntdUI.Input inPaymentAmount = new AntdUI.Input();

            inPaymentAmount.Text = remaining.ToString("0.00");

            inPaymentAmount.PlaceholderText = "Payment Amount";

            inPaymentAmount.Dock = DockStyle.Fill;

            AntdUI.Select selectPaymentMethod = new AntdUI.Select();

            selectPaymentMethod.PlaceholderText = "Payment Method";

            selectPaymentMethod.Dock = DockStyle.Fill;

            AntdUI.DatePicker paymentDate = new AntdUI.DatePicker();

            paymentDate.Value = DateTime.Now;

            paymentDate.Dock = DockStyle.Fill;

            FillPaymentMethodsSelect(selectPaymentMethod);

            TableLayoutPanel content = CreatePaymentModalContent(
                installmentNumber,
                installmentAmount,
                alreadyPaid,
                remaining,
                inPaymentAmount,
                selectPaymentMethod,
                paymentDate
            );

            bool paymentSaved = false;

            using (Font modalFont = new Font("Segoe UI", 10F))
            {
                AntdUI.Modal.Config config = new AntdUI.Modal.Config(
                    this.FindForm(),
                    "Add Payment",
                    content,
                    TType.Info
                )
                {
                    Width = 460,

                    Font = modalFont,

                    OkText = "Confirm Payment",

                    OkType = TTypeMini.Primary,

                    CancelText = "Cancel",

                    MaskClosable = false,

                    CloseIcon = false,

                    OnOk = modal =>
                    {
                        decimal paymentAmount;

                        if (!decimal.TryParse(inPaymentAmount.Text.Trim(), out paymentAmount))
                        {
                            MessageBox.Show(
                                "Please enter a valid payment amount.",
                                "Invalid Amount",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return false;
                        }

                        if (paymentAmount <= 0)
                        {
                            MessageBox.Show(
                                "Payment amount must be greater than zero.",
                                "Invalid Amount",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return false;
                        }

                        if (paymentAmount > remaining)
                        {
                            MessageBox.Show(
                                $"Payment cannot exceed the remaining amount of SAR {remaining:N2}.",
                                "Payment Too High",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return false;
                        }

                        if (selectPaymentMethod.SelectedValue == null)
                        {
                            MessageBox.Show(
                                "Please select a payment method.",
                                "Payment Method Required",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return false;
                        }

                        if (!paymentDate.Value.HasValue)
                        {
                            MessageBox.Show(
                                "Please select a payment date.",
                                "Payment Date Required",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return false;
                        }

                        PaymentLogic payment = new PaymentLogic();

                        payment.InstallmentID = installmentID;

                        payment.PaymentMethodID = Convert.ToInt32(
                            selectPaymentMethod.SelectedValue
                        );

                        payment.Amount = paymentAmount;

                        payment.PaymentDate = paymentDate.Value.Value;

                        payment.ReferenceNumber = null;

                        payment.CreatedBy = Global.currentUserID;

                        payment.Notes = null;

                        if (!payment.Save())
                        {
                            MessageBox.Show(
                                "Payment could not be saved.",
                                "Payment Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );

                            return false;
                        }

                        paymentSaved = true;

                        return true;
                    },
                };

                AntdUI.Modal.open(config);
            }

            // Refresh AFTER Modal closes
            if (paymentSaved)
            {
                LoadContractInformation();

                LoadInstallments(installmentID);

                MessageBox.Show(
                    "Payment Added Successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // =========================
        // Payment Modal Content
        // =========================

        private TableLayoutPanel CreatePaymentModalContent(
            int installmentNumber,
            decimal installmentAmount,
            decimal alreadyPaid,
            decimal remaining,
            AntdUI.Input inPaymentAmount,
            AntdUI.Select selectPaymentMethod,
            AntdUI.DatePicker paymentDate
        )
        {
            TableLayoutPanel content = new TableLayoutPanel();

            content.Width = 410;
            content.Height = 300;

            content.ColumnCount = 2;
            content.RowCount = 6;

            content.Padding = new Padding(5);

            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));

            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));

            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));

            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));

            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));

            AddModalInfoRow(
                content,
                0,
                $"Installment #{installmentNumber}",
                $"SAR {installmentAmount:N2}"
            );

            AddModalInfoRow(content, 1, "Already Paid", $"SAR {alreadyPaid:N2}");

            AddModalInfoRow(content, 2, "Remaining", $"SAR {remaining:N2}");

            content.Controls.Add(CreateModalLabel("Payment Amount *"), 0, 3);

            content.Controls.Add(inPaymentAmount, 1, 3);

            content.Controls.Add(CreateModalLabel("Payment Method *"), 0, 4);

            content.Controls.Add(selectPaymentMethod, 1, 4);

            content.Controls.Add(CreateModalLabel("Payment Date *"), 0, 5);

            content.Controls.Add(paymentDate, 1, 5);

            return content;
        }

        private void AddModalInfoRow(
            TableLayoutPanel content,
            int rowIndex,
            string title,
            string value
        )
        {
            content.Controls.Add(CreateModalLabel(title), 0, rowIndex);

            System.Windows.Forms.Label valueLabel = CreateModalLabel(value);

            valueLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            content.Controls.Add(valueLabel, 1, rowIndex);
        }

        private System.Windows.Forms.Label CreateModalLabel(string text)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();

            label.Text = text;

            label.Dock = DockStyle.Fill;

            label.TextAlign = ContentAlignment.MiddleLeft;

            label.AutoEllipsis = true;

            return label;
        }

        // =========================
        // Payment Methods
        // =========================

        private void FillPaymentMethodsSelect(AntdUI.Select select)
        {
            DataTable methodsTable = PaymentMethodLogic.GetAllPaymentMethods();

            if (methodsTable == null)
                return;

            foreach (DataRow row in methodsTable.Rows)
            {
                select.Items.Add(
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
        // Table
        // =========================

        private void table1_CellClick(object sender, TableClickEventArgs e)
        {
            if (!(e.Record is DataRow row))
                return;

            if (e.Button != MouseButtons.Left)
                return;

            LoadInstallmentInformation(row);
        }

        // =========================
        // Load
        // =========================

        private void ucRentalContractShowInfo_Load(object sender, EventArgs e)
        {
            ResetAllFields();

            if (!LoadContractInformation())
                return;

            LoadInstallments();
        }

        private void label2_Click(object sender, EventArgs e) { }
    }
}
