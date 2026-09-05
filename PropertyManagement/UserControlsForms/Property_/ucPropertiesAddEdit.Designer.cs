namespace PropertyManagement.UserControlsForms.Properties
{
    partial class ucPropertiesAddEdit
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
            this.selectDistrict = new AntdUI.Select();
            this.label14 = new AntdUI.Label();
            this.selectCity = new AntdUI.Select();
            this.label12 = new AntdUI.Label();
            this.label8 = new AntdUI.Label();
            this.label7 = new AntdUI.Label();
            this.inLongitude = new AntdUI.Input();
            this.inLatitude = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.inStreetWidthMeters = new AntdUI.Input();
            this.label13 = new AntdUI.Label();
            this.dtpConstruction = new AntdUI.DatePicker();
            this.inOwnershipDocNo = new AntdUI.Input();
            this.label11 = new AntdUI.Label();
            this.selectCategory = new AntdUI.Select();
            this.label6 = new AntdUI.Label();
            this.label5 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.inFrontageDirection = new AntdUI.Input();
            this.inTitle = new AntdUI.Input();
            this.label2 = new AntdUI.Label();
            this.panel1 = new AntdUI.Panel();
            this.label10 = new AntdUI.Label();
            this.inAddress = new AntdUI.Input();
            this.panel3 = new AntdUI.Panel();
            this.label9 = new AntdUI.Label();
            this.inDescription = new AntdUI.Input();
            this.btnCancel = new AntdUI.Button();
            this.btnSave = new AntdUI.Button();
            this.selectOwner = new AntdUI.Select();
            this.label15 = new AntdUI.Label();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(29, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(326, 61);
            this.label1.TabIndex = 1;
            this.label1.Text = "Property Add/Edit";
            // 
            // panel2
            // 
            this.panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.selectOwner);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.selectDistrict);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.selectCity);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.inLongitude);
            this.panel2.Controls.Add(this.inLatitude);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.inStreetWidthMeters);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.dtpConstruction);
            this.panel2.Controls.Add(this.inOwnershipDocNo);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.selectCategory);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.inFrontageDirection);
            this.panel2.Controls.Add(this.inTitle);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(29, 70);
            this.panel2.Name = "panel2";
            this.panel2.Radius = 8;
            this.panel2.Shadow = 5;
            this.panel2.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Size = new System.Drawing.Size(1102, 386);
            this.panel2.TabIndex = 13;
            this.panel2.Text = "panel2";
            // 
            // selectDistrict
            // 
            this.selectDistrict.DropDownArrow = true;
            this.selectDistrict.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectDistrict.Location = new System.Drawing.Point(349, 294);
            this.selectDistrict.Name = "selectDistrict";
            this.selectDistrict.PlaceholderText = "e.g. King Fahd";
            this.selectDistrict.Radius = 8;
            this.selectDistrict.Size = new System.Drawing.Size(267, 44);
            this.selectDistrict.TabIndex = 44;
            this.selectDistrict.SelectedIndexChanged += new AntdUI.IntEventHandler(this.selectCategory_SelectedIndexChanged);
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label14.Location = new System.Drawing.Point(349, 266);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(152, 22);
            this.label14.TabIndex = 43;
            this.label14.Text = "District *";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // selectCity
            // 
            this.selectCity.DropDownArrow = true;
            this.selectCity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectCity.Location = new System.Drawing.Point(37, 294);
            this.selectCity.Name = "selectCity";
            this.selectCity.PlaceholderText = "e.g. Riyadh";
            this.selectCity.Radius = 8;
            this.selectCity.Size = new System.Drawing.Size(267, 44);
            this.selectCity.TabIndex = 42;
            this.selectCity.SelectedIndexChanged += new AntdUI.IntEventHandler(this.selectCity_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label12.Location = new System.Drawing.Point(37, 266);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(152, 22);
            this.label12.TabIndex = 41;
            this.label12.Text = "City *";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label8.Location = new System.Drawing.Point(865, 266);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(205, 22);
            this.label8.TabIndex = 40;
            this.label8.Text = "Longitude *";
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label7.Location = new System.Drawing.Point(642, 266);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(205, 22);
            this.label7.TabIndex = 39;
            this.label7.Text = "Latitude *";
            // 
            // inLongitude
            // 
            this.inLongitude.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inLongitude.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inLongitude.Location = new System.Drawing.Point(865, 294);
            this.inLongitude.Name = "inLongitude";
            this.inLongitude.PlaceholderText = "e.g. 46.675295";
            this.inLongitude.SelectionColor = System.Drawing.Color.Black;
            this.inLongitude.Size = new System.Drawing.Size(217, 44);
            this.inLongitude.TabIndex = 38;
            this.inLongitude.TextChanged += new System.EventHandler(this.inLongitude_TextChanged);
            // 
            // inLatitude
            // 
            this.inLatitude.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inLatitude.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inLatitude.Location = new System.Drawing.Point(642, 294);
            this.inLatitude.Name = "inLatitude";
            this.inLatitude.PlaceholderText = "e.g. 24.713551";
            this.inLatitude.SelectionColor = System.Drawing.Color.Black;
            this.inLatitude.Size = new System.Drawing.Size(217, 44);
            this.inLatitude.TabIndex = 37;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label3.Location = new System.Drawing.Point(762, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(205, 22);
            this.label3.TabIndex = 36;
            this.label3.Text = "Street Width Meters";
            // 
            // inStreetWidthMeters
            // 
            this.inStreetWidthMeters.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inStreetWidthMeters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inStreetWidthMeters.Location = new System.Drawing.Point(762, 189);
            this.inStreetWidthMeters.Name = "inStreetWidthMeters";
            this.inStreetWidthMeters.PlaceholderText = "e.g. 15";
            this.inStreetWidthMeters.SelectionColor = System.Drawing.Color.Black;
            this.inStreetWidthMeters.Size = new System.Drawing.Size(320, 44);
            this.inStreetWidthMeters.TabIndex = 35;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label13.Location = new System.Drawing.Point(402, 161);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(205, 22);
            this.label13.TabIndex = 34;
            this.label13.Text = "ConstructionDate";
            // 
            // dtpConstruction
            // 
            this.dtpConstruction.Location = new System.Drawing.Point(402, 189);
            this.dtpConstruction.Name = "dtpConstruction";
            this.dtpConstruction.PlaceholderText = "e.g. 2020-05-15";
            this.dtpConstruction.Size = new System.Drawing.Size(320, 44);
            this.dtpConstruction.TabIndex = 33;
            // 
            // inOwnershipDocNo
            // 
            this.inOwnershipDocNo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inOwnershipDocNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inOwnershipDocNo.Location = new System.Drawing.Point(37, 189);
            this.inOwnershipDocNo.Name = "inOwnershipDocNo";
            this.inOwnershipDocNo.PlaceholderText = "e.g. 310123456789";
            this.inOwnershipDocNo.SelectionColor = System.Drawing.Color.Black;
            this.inOwnershipDocNo.Size = new System.Drawing.Size(320, 44);
            this.inOwnershipDocNo.TabIndex = 30;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label11.Location = new System.Drawing.Point(37, 161);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(205, 22);
            this.label11.TabIndex = 29;
            this.label11.Text = "Owner ship document number";
            // 
            // selectCategory
            // 
            this.selectCategory.DropDownArrow = true;
            this.selectCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectCategory.Location = new System.Drawing.Point(675, 92);
            this.selectCategory.Name = "selectCategory";
            this.selectCategory.PlaceholderText = "e.g. Villa";
            this.selectCategory.Radius = 8;
            this.selectCategory.Size = new System.Drawing.Size(215, 44);
            this.selectCategory.TabIndex = 22;
            this.selectCategory.SelectedIndexChanged += new AntdUI.IntEventHandler(this.selectCategory_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label6.Location = new System.Drawing.Point(896, 64);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(205, 22);
            this.label6.TabIndex = 19;
            this.label6.Text = "Frontage Direction";
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label5.Location = new System.Drawing.Point(675, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(205, 22);
            this.label5.TabIndex = 18;
            this.label5.Text = "Category *";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label4.Location = new System.Drawing.Point(349, 64);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(205, 22);
            this.label4.TabIndex = 17;
            this.label4.Text = "Title";
            // 
            // inFrontageDirection
            // 
            this.inFrontageDirection.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inFrontageDirection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inFrontageDirection.Location = new System.Drawing.Point(896, 92);
            this.inFrontageDirection.Name = "inFrontageDirection";
            this.inFrontageDirection.PlaceholderText = "e.g. North";
            this.inFrontageDirection.SelectionColor = System.Drawing.Color.Black;
            this.inFrontageDirection.Size = new System.Drawing.Size(186, 44);
            this.inFrontageDirection.TabIndex = 16;
            // 
            // inTitle
            // 
            this.inTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inTitle.Location = new System.Drawing.Point(349, 92);
            this.inTitle.Name = "inTitle";
            this.inTitle.PlaceholderText = "e.g. Modern Luxury Villa";
            this.inTitle.SelectionColor = System.Drawing.Color.Black;
            this.inTitle.Size = new System.Drawing.Size(320, 44);
            this.inTitle.TabIndex = 14;
            this.inTitle.TextChanged += new System.EventHandler(this.inTitle_TextChanged);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(15, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(205, 22);
            this.label2.TabIndex = 13;
            this.label2.Text = "Property Information";
            // 
            // panel1
            // 
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.inAddress);
            this.panel1.Location = new System.Drawing.Point(582, 462);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 8;
            this.panel1.Shadow = 5;
            this.panel1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Size = new System.Drawing.Size(549, 211);
            this.panel1.TabIndex = 14;
            this.panel1.Text = "panel1";
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label10.Location = new System.Drawing.Point(29, 8);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(205, 22);
            this.label10.TabIndex = 20;
            this.label10.Text = "Address";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // inAddress
            // 
            this.inAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inAddress.Location = new System.Drawing.Point(29, 36);
            this.inAddress.Multiline = true;
            this.inAddress.Name = "inAddress";
            this.inAddress.PlaceholderText = "e.g. 1234 King Fahd Road, Olaya District, Riyadh 12211";
            this.inAddress.SelectionColor = System.Drawing.Color.Black;
            this.inAddress.Size = new System.Drawing.Size(500, 155);
            this.inAddress.TabIndex = 19;
            this.inAddress.TextChanged += new System.EventHandler(this.input5_TextChanged);
            // 
            // panel3
            // 
            this.panel3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.inDescription);
            this.panel3.Location = new System.Drawing.Point(29, 462);
            this.panel3.Name = "panel3";
            this.panel3.Radius = 8;
            this.panel3.Shadow = 5;
            this.panel3.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel3.Size = new System.Drawing.Size(547, 211);
            this.panel3.TabIndex = 15;
            this.panel3.Text = "panel3";
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label9.Location = new System.Drawing.Point(15, 8);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(205, 22);
            this.label9.TabIndex = 18;
            this.label9.Text = "Description";
            // 
            // inDescription
            // 
            this.inDescription.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inDescription.Location = new System.Drawing.Point(15, 36);
            this.inDescription.Multiline = true;
            this.inDescription.Name = "inDescription";
            this.inDescription.PlaceholderText = "e.g. A newly renovated villa featuring a private pool, spacious garden, and moder" +
    "n kitchen appliances...";
            this.inDescription.SelectionColor = System.Drawing.Color.Black;
            this.inDescription.Size = new System.Drawing.Size(500, 155);
            this.inDescription.TabIndex = 15;
            // 
            // btnCancel
            // 
            this.btnCancel.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(911, 679);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 42);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Toggle = true;
            this.btnCancel.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnCancel.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(1002, 679);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(129, 42);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Save Property";
            this.btnSave.Toggle = true;
            this.btnSave.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnSave.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // selectOwner
            // 
            this.selectOwner.DropDownArrow = true;
            this.selectOwner.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectOwner.Location = new System.Drawing.Point(37, 92);
            this.selectOwner.Name = "selectOwner";
            this.selectOwner.PlaceholderText = "Owner";
            this.selectOwner.Radius = 8;
            this.selectOwner.Size = new System.Drawing.Size(306, 44);
            this.selectOwner.TabIndex = 46;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.Color.Transparent;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label15.Location = new System.Drawing.Point(37, 64);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(296, 22);
            this.label15.TabIndex = 45;
            this.label15.Text = "Category *";
            // 
            // ucPropertiesAddEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label1);
            this.Name = "ucPropertiesAddEdit";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Load += new System.EventHandler(this.ucPropertiesAddEdit_Load);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label label1;
        private AntdUI.Panel panel2;
        private AntdUI.Label label13;
        private AntdUI.DatePicker dtpConstruction;
        private AntdUI.Input inOwnershipDocNo;
        private AntdUI.Label label11;
        private AntdUI.Select selectCategory;
        private AntdUI.Label label6;
        private AntdUI.Label label5;
        private AntdUI.Label label4;
        private AntdUI.Input inFrontageDirection;
        private AntdUI.Input inTitle;
        private AntdUI.Label label2;
        private AntdUI.Label label3;
        private AntdUI.Input inStreetWidthMeters;
        private AntdUI.Panel panel1;
        private AntdUI.Panel panel3;
        private AntdUI.Label label8;
        private AntdUI.Label label7;
        private AntdUI.Input inLongitude;
        private AntdUI.Input inLatitude;
        private AntdUI.Label label10;
        private AntdUI.Input inAddress;
        private AntdUI.Label label9;
        private AntdUI.Input inDescription;
        private AntdUI.Button btnCancel;
        private AntdUI.Button btnSave;
        private AntdUI.Select selectDistrict;
        private AntdUI.Label label14;
        private AntdUI.Select selectCity;
        private AntdUI.Label label12;
        private AntdUI.Select selectOwner;
        private AntdUI.Label label15;
    }
}
