namespace PropertyManagement.UserControlsForms.RentalContracts
{
    partial class ucRentalContractsAddEdit
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new AntdUI.Label();
            this.panel2 = new AntdUI.Panel();
            this.btnNext = new AntdUI.Button();
            this.gbPropertyType = new System.Windows.Forms.GroupBox();
            this.label2 = new AntdUI.Label();
            this.rbComplete = new AntdUI.Radio();
            this.rbResidential = new AntdUI.Radio();
            this.rbCommercial = new AntdUI.Radio();
            this.gbSelectedProperty = new System.Windows.Forms.GroupBox();
            this.selectProperty = new AntdUI.Select();
            this.label11 = new AntdUI.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel1 = new AntdUI.Panel();
            this.label13 = new AntdUI.Label();
            this.StartDate = new AntdUI.DatePicker();
            this.label12 = new AntdUI.Label();
            this.selectContractStatus = new AntdUI.Select();
            this.inEjarContractNumber = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.label9 = new AntdUI.Label();
            this.selectClient = new AntdUI.Select();
            this.label7 = new AntdUI.Label();
            this.EndDate = new AntdUI.DatePicker();
            this.label5 = new AntdUI.Label();
            this.inRentAmount = new AntdUI.Input();
            this.inInstallmentsCount = new AntdUI.Input();
            this.inSecurityDeposit = new AntdUI.Input();
            this.divider2 = new AntdUI.Divider();
            this.divider1 = new AntdUI.Divider();
            this.inNotes = new AntdUI.Input();
            this.label4 = new AntdUI.Label();
            this.label6 = new AntdUI.Label();
            this.label8 = new AntdUI.Label();
            this.btnSave = new AntdUI.Button();
            this.btnCancel = new AntdUI.Button();
            this.selectCompleteProperty = new AntdUI.Select();
            this.panel2.SuspendLayout();
            this.gbPropertyType.SuspendLayout();
            this.gbSelectedProperty.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(29, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(456, 61);
            this.label1.TabIndex = 1;
            this.label1.Text = "Rental Contract Add /Edit";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel2
            // 
            this.panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.btnNext);
            this.panel2.Controls.Add(this.gbPropertyType);
            this.panel2.Controls.Add(this.gbSelectedProperty);
            this.panel2.Location = new System.Drawing.Point(6, 6);
            this.panel2.Name = "panel2";
            this.panel2.Radius = 8;
            this.panel2.Shadow = 5;
            this.panel2.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Size = new System.Drawing.Size(1115, 597);
            this.panel2.TabIndex = 13;
            this.panel2.Text = "panel2";
            this.panel2.Click += new System.EventHandler(this.panel2_Click);
            // 
            // btnNext
            // 
            this.btnNext.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.Location = new System.Drawing.Point(974, 547);
            this.btnNext.Name = "btnNext";
            this.btnNext.ShowArrow = true;
            this.btnNext.Size = new System.Drawing.Size(127, 42);
            this.btnNext.TabIndex = 35;
            this.btnNext.Text = "Next";
            this.btnNext.Toggle = true;
            this.btnNext.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // gbPropertyType
            // 
            this.gbPropertyType.Controls.Add(this.label2);
            this.gbPropertyType.Controls.Add(this.rbComplete);
            this.gbPropertyType.Controls.Add(this.rbResidential);
            this.gbPropertyType.Controls.Add(this.rbCommercial);
            this.gbPropertyType.Location = new System.Drawing.Point(201, 29);
            this.gbPropertyType.Name = "gbPropertyType";
            this.gbPropertyType.Size = new System.Drawing.Size(800, 191);
            this.gbPropertyType.TabIndex = 34;
            this.gbPropertyType.TabStop = false;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label2.Location = new System.Drawing.Point(314, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 22);
            this.label2.TabIndex = 32;
            this.label2.Text = "Property Type";
            // 
            // rbComplete
            // 
            this.rbComplete.Location = new System.Drawing.Point(6, 67);
            this.rbComplete.Name = "rbComplete";
            this.rbComplete.Size = new System.Drawing.Size(220, 23);
            this.rbComplete.TabIndex = 24;
            this.rbComplete.Text = "Complete property";
            this.rbComplete.CheckedChanged += new AntdUI.BoolEventHandler(this.PropertyType_CheckedChanged);
            // 
            // rbResidential
            // 
            this.rbResidential.Location = new System.Drawing.Point(269, 67);
            this.rbResidential.Name = "rbResidential";
            this.rbResidential.Size = new System.Drawing.Size(220, 23);
            this.rbResidential.TabIndex = 25;
            this.rbResidential.Text = "Residential property";
            this.rbResidential.CheckedChanged += new AntdUI.BoolEventHandler(this.PropertyType_CheckedChanged);
            // 
            // rbCommercial
            // 
            this.rbCommercial.Location = new System.Drawing.Point(561, 67);
            this.rbCommercial.Name = "rbCommercial";
            this.rbCommercial.Size = new System.Drawing.Size(220, 23);
            this.rbCommercial.TabIndex = 26;
            this.rbCommercial.Text = "Commercial property";
            this.rbCommercial.CheckedChanged += new AntdUI.BoolEventHandler(this.PropertyType_CheckedChanged);
            // 
            // gbSelectedProperty
            // 
            this.gbSelectedProperty.Controls.Add(this.selectCompleteProperty);
            this.gbSelectedProperty.Controls.Add(this.selectProperty);
            this.gbSelectedProperty.Controls.Add(this.label11);
            this.gbSelectedProperty.Location = new System.Drawing.Point(324, 226);
            this.gbSelectedProperty.Name = "gbSelectedProperty";
            this.gbSelectedProperty.Size = new System.Drawing.Size(516, 191);
            this.gbSelectedProperty.TabIndex = 33;
            this.gbSelectedProperty.TabStop = false;
            // 
            // selectProperty
            // 
            this.selectProperty.DropDownArrow = true;
            this.selectProperty.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectProperty.Location = new System.Drawing.Point(6, 143);
            this.selectProperty.Name = "selectProperty";
            this.selectProperty.PlaceholderText = "Property";
            this.selectProperty.Radius = 8;
            this.selectProperty.Size = new System.Drawing.Size(504, 42);
            this.selectProperty.TabIndex = 32;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label11.Location = new System.Drawing.Point(191, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(116, 22);
            this.label11.TabIndex = 31;
            this.label11.Text = "Selected Property";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(15, 70);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1135, 666);
            this.tabControl1.TabIndex = 14;
            this.tabControl1.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabControl1_Selecting);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(4, 39);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1127, 623);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Property information";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(4, 39);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1127, 623);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Contract information";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.inNotes);
            this.panel1.Controls.Add(this.divider1);
            this.panel1.Controls.Add(this.divider2);
            this.panel1.Controls.Add(this.inSecurityDeposit);
            this.panel1.Controls.Add(this.inInstallmentsCount);
            this.panel1.Controls.Add(this.inRentAmount);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.EndDate);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.StartDate);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.selectContractStatus);
            this.panel1.Controls.Add(this.inEjarContractNumber);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.selectClient);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Location = new System.Drawing.Point(6, 6);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 8;
            this.panel1.Shadow = 5;
            this.panel1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Size = new System.Drawing.Size(1102, 600);
            this.panel1.TabIndex = 13;
            this.panel1.Text = "panel1";
            this.panel1.Click += new System.EventHandler(this.panel1_Click);
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label13.Location = new System.Drawing.Point(402, 64);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(205, 22);
            this.label13.TabIndex = 34;
            this.label13.Text = "Start Date *";
            // 
            // StartDate
            // 
            this.StartDate.Location = new System.Drawing.Point(402, 92);
            this.StartDate.Name = "StartDate";
            this.StartDate.PlaceholderText = "Start Date";
            this.StartDate.Size = new System.Drawing.Size(320, 44);
            this.StartDate.TabIndex = 33;
            this.StartDate.ValueChanged += new AntdUI.DateTimeNEventHandler(this.RentalDates_ValueChanged);
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label12.Location = new System.Drawing.Point(402, 161);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(205, 22);
            this.label12.TabIndex = 32;
            this.label12.Text = "Contract Status *";
            // 
            // selectContractStatus
            // 
            this.selectContractStatus.DropDownArrow = true;
            this.selectContractStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectContractStatus.Location = new System.Drawing.Point(402, 189);
            this.selectContractStatus.Name = "selectContractStatus";
            this.selectContractStatus.PlaceholderText = "Status";
            this.selectContractStatus.Radius = 8;
            this.selectContractStatus.Size = new System.Drawing.Size(320, 44);
            this.selectContractStatus.TabIndex = 31;
            // 
            // inEjarContractNumber
            // 
            this.inEjarContractNumber.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inEjarContractNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inEjarContractNumber.Location = new System.Drawing.Point(37, 189);
            this.inEjarContractNumber.Name = "inEjarContractNumber";
            this.inEjarContractNumber.PlaceholderText = "e.g. 82392xxxx";
            this.inEjarContractNumber.SelectionColor = System.Drawing.Color.Black;
            this.inEjarContractNumber.Size = new System.Drawing.Size(320, 44);
            this.inEjarContractNumber.TabIndex = 30;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label3.Location = new System.Drawing.Point(37, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(205, 22);
            this.label3.TabIndex = 29;
            this.label3.Text = "Ejar Contract Number";
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label9.Location = new System.Drawing.Point(37, 64);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(205, 22);
            this.label9.TabIndex = 23;
            this.label9.Text = "Client *";
            // 
            // selectClient
            // 
            this.selectClient.DropDownArrow = true;
            this.selectClient.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectClient.Location = new System.Drawing.Point(37, 92);
            this.selectClient.Name = "selectClient";
            this.selectClient.PlaceholderText = "e.g. Abdullah Saad";
            this.selectClient.Placement = AntdUI.TAlignFrom.Bottom;
            this.selectClient.Radius = 8;
            this.selectClient.Size = new System.Drawing.Size(320, 44);
            this.selectClient.TabIndex = 22;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(15, 8);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(205, 22);
            this.label7.TabIndex = 13;
            this.label7.Text = "Personal Information";
            // 
            // EndDate
            // 
            this.EndDate.Location = new System.Drawing.Point(762, 92);
            this.EndDate.Name = "EndDate";
            this.EndDate.PlaceholderText = "End Date";
            this.EndDate.Size = new System.Drawing.Size(320, 44);
            this.EndDate.TabIndex = 35;
            this.EndDate.ValueChanged += new AntdUI.DateTimeNEventHandler(this.RentalDates_ValueChanged);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label5.Location = new System.Drawing.Point(762, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(205, 22);
            this.label5.TabIndex = 36;
            this.label5.Text = "End Date *";
            // 
            // inRentAmount
            // 
            this.inRentAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inRentAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inRentAmount.Location = new System.Drawing.Point(37, 325);
            this.inRentAmount.Name = "inRentAmount";
            this.inRentAmount.PlaceholderText = "e.g. 50000";
            this.inRentAmount.SelectionColor = System.Drawing.Color.Black;
            this.inRentAmount.Size = new System.Drawing.Size(320, 44);
            this.inRentAmount.TabIndex = 37;
            // 
            // inInstallmentsCount
            // 
            this.inInstallmentsCount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inInstallmentsCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inInstallmentsCount.Location = new System.Drawing.Point(402, 325);
            this.inInstallmentsCount.Name = "inInstallmentsCount";
            this.inInstallmentsCount.PlaceholderText = "e.g. 12 months";
            this.inInstallmentsCount.SelectionColor = System.Drawing.Color.Black;
            this.inInstallmentsCount.Size = new System.Drawing.Size(320, 44);
            this.inInstallmentsCount.TabIndex = 38;
            this.inInstallmentsCount.TextChanged += new System.EventHandler(this.inInstallmentsCount_TextChanged);
            this.inInstallmentsCount.Leave += new System.EventHandler(this.inInstallmentsCount_Leave);
            // 
            // inSecurityDeposit
            // 
            this.inSecurityDeposit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inSecurityDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inSecurityDeposit.Location = new System.Drawing.Point(762, 325);
            this.inSecurityDeposit.Name = "inSecurityDeposit";
            this.inSecurityDeposit.PlaceholderText = "e.g. 1500";
            this.inSecurityDeposit.SelectionColor = System.Drawing.Color.Black;
            this.inSecurityDeposit.Size = new System.Drawing.Size(320, 44);
            this.inSecurityDeposit.TabIndex = 39;
            // 
            // divider2
            // 
            this.divider2.ColorSplit = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(152)))), ((int)(((byte)(152)))));
            this.divider2.Location = new System.Drawing.Point(37, 260);
            this.divider2.Name = "divider2";
            this.divider2.Size = new System.Drawing.Size(1045, 41);
            this.divider2.TabIndex = 41;
            this.divider2.Text = "Payment Information";
            // 
            // divider1
            // 
            this.divider1.ColorSplit = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(152)))), ((int)(((byte)(152)))));
            this.divider1.Location = new System.Drawing.Point(37, 384);
            this.divider1.Name = "divider1";
            this.divider1.Size = new System.Drawing.Size(1045, 41);
            this.divider1.TabIndex = 42;
            this.divider1.Text = "Notes";
            // 
            // inNotes
            // 
            this.inNotes.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inNotes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inNotes.Location = new System.Drawing.Point(37, 421);
            this.inNotes.Multiline = true;
            this.inNotes.Name = "inNotes";
            this.inNotes.PlaceholderText = "Notes";
            this.inNotes.SelectionColor = System.Drawing.Color.Black;
            this.inNotes.Size = new System.Drawing.Size(1045, 120);
            this.inNotes.TabIndex = 43;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label4.Location = new System.Drawing.Point(37, 297);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(205, 22);
            this.label4.TabIndex = 44;
            this.label4.Text = "Rent Amout (Total) *";
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label6.Location = new System.Drawing.Point(402, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(205, 22);
            this.label6.TabIndex = 45;
            this.label6.Text = "Installments count *";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label8.Location = new System.Drawing.Point(762, 307);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(205, 22);
            this.label8.TabIndex = 46;
            this.label8.Text = "Security Deposit";
            // 
            // btnSave
            // 
            this.btnSave.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(953, 547);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(129, 42);
            this.btnSave.TabIndex = 47;
            this.btnSave.Text = "Save Contract";
            this.btnSave.Toggle = true;
            this.btnSave.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnSave.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(862, 550);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 42);
            this.btnCancel.TabIndex = 48;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Toggle = true;
            this.btnCancel.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnCancel.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // selectCompleteProperty
            // 
            this.selectCompleteProperty.DropDownArrow = true;
            this.selectCompleteProperty.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectCompleteProperty.Location = new System.Drawing.Point(6, 95);
            this.selectCompleteProperty.Name = "selectCompleteProperty";
            this.selectCompleteProperty.PlaceholderText = "Complete Property";
            this.selectCompleteProperty.Radius = 8;
            this.selectCompleteProperty.Size = new System.Drawing.Size(504, 42);
            this.selectCompleteProperty.TabIndex = 33;
            this.selectCompleteProperty.SelectedIndexChanged += new AntdUI.IntEventHandler(this.selectCompleteProperty_SelectedIndexChanged);
            // 
            // ucRentalContractsAddEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label1);
            this.Name = "ucRentalContractsAddEdit";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Load += new System.EventHandler(this.ucRentalContractsAddEdit_Load);
            this.panel2.ResumeLayout(false);
            this.gbPropertyType.ResumeLayout(false);
            this.gbSelectedProperty.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label label1;
        private AntdUI.Panel panel2;
        private AntdUI.Radio rbComplete;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private AntdUI.Radio rbCommercial;
        private AntdUI.Radio rbResidential;
        private System.Windows.Forms.GroupBox gbSelectedProperty;
        private AntdUI.Label label11;
        private System.Windows.Forms.GroupBox gbPropertyType;
        private AntdUI.Label label2;
        private AntdUI.Select selectProperty;
        private AntdUI.Button btnNext;
        private AntdUI.Panel panel1;
        private AntdUI.Label label13;
        private AntdUI.DatePicker StartDate;
        private AntdUI.Label label12;
        private AntdUI.Select selectContractStatus;
        private AntdUI.Input inEjarContractNumber;
        private AntdUI.Label label3;
        private AntdUI.Label label9;
        private AntdUI.Select selectClient;
        private AntdUI.Label label7;
        private AntdUI.DatePicker EndDate;
        private AntdUI.Divider divider2;
        private AntdUI.Input inSecurityDeposit;
        private AntdUI.Input inInstallmentsCount;
        private AntdUI.Input inRentAmount;
        private AntdUI.Label label5;
        private AntdUI.Label label8;
        private AntdUI.Label label6;
        private AntdUI.Label label4;
        private AntdUI.Input inNotes;
        private AntdUI.Divider divider1;
        private AntdUI.Button btnSave;
        private AntdUI.Button btnCancel;
        private AntdUI.Select selectCompleteProperty;
    }
}
