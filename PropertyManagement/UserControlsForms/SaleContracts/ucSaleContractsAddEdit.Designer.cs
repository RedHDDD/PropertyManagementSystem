namespace PropertyManagement.UserControlsForms.SaleContracts
{
    partial class ucSaleContractsAddEdit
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
            this.label2 = new AntdUI.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panel2 = new AntdUI.Panel();
            this.btnNext = new AntdUI.Button();
            this.gbPropertyType = new System.Windows.Forms.GroupBox();
            this.label1 = new AntdUI.Label();
            this.rbComplete = new AntdUI.Radio();
            this.rbResidential = new AntdUI.Radio();
            this.rbCommercial = new AntdUI.Radio();
            this.gbSelectedProperty = new System.Windows.Forms.GroupBox();
            this.selectCompleteProperty = new AntdUI.Select();
            this.selectProperty = new AntdUI.Select();
            this.label11 = new AntdUI.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel1 = new AntdUI.Panel();
            this.btnCancel = new AntdUI.Button();
            this.btnSave = new AntdUI.Button();
            this.label6 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.inNotes = new AntdUI.Input();
            this.divider1 = new AntdUI.Divider();
            this.divider2 = new AntdUI.Divider();
            this.inDownPayment = new AntdUI.Input();
            this.inSalePrice = new AntdUI.Input();
            this.label13 = new AntdUI.Label();
            this.SaleDate = new AntdUI.DatePicker();
            this.label12 = new AntdUI.Label();
            this.selectContractStatus = new AntdUI.Select();
            this.inBrokerageContractNumber = new AntdUI.Input();
            this.label3 = new AntdUI.Label();
            this.label9 = new AntdUI.Label();
            this.selectClient = new AntdUI.Select();
            this.label7 = new AntdUI.Label();
            this.inTransferReferenceNumber = new AntdUI.Input();
            this.label10 = new AntdUI.Label();
            this.selectPaymentMethod = new AntdUI.Select();
            this.label5 = new AntdUI.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.gbPropertyType.SuspendLayout();
            this.gbSelectedProperty.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(29, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(338, 55);
            this.label2.TabIndex = 20;
            this.label2.Text = "Sale Contracts Add/Edit";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(9, 62);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1135, 666);
            this.tabControl1.TabIndex = 21;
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
            this.gbPropertyType.Controls.Add(this.label1);
            this.gbPropertyType.Controls.Add(this.rbComplete);
            this.gbPropertyType.Controls.Add(this.rbResidential);
            this.gbPropertyType.Controls.Add(this.rbCommercial);
            this.gbPropertyType.Location = new System.Drawing.Point(201, 29);
            this.gbPropertyType.Name = "gbPropertyType";
            this.gbPropertyType.Size = new System.Drawing.Size(800, 191);
            this.gbPropertyType.TabIndex = 34;
            this.gbPropertyType.TabStop = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label1.Location = new System.Drawing.Point(314, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 22);
            this.label1.TabIndex = 32;
            this.label1.Text = "Property Type";
            // 
            // rbComplete
            // 
            this.rbComplete.Location = new System.Drawing.Point(6, 67);
            this.rbComplete.Name = "rbComplete";
            this.rbComplete.Size = new System.Drawing.Size(220, 23);
            this.rbComplete.TabIndex = 24;
            this.rbComplete.Text = "Complete property";
            // 
            // rbResidential
            // 
            this.rbResidential.Location = new System.Drawing.Point(269, 67);
            this.rbResidential.Name = "rbResidential";
            this.rbResidential.Size = new System.Drawing.Size(220, 23);
            this.rbResidential.TabIndex = 25;
            this.rbResidential.Text = "Residential property";
            // 
            // rbCommercial
            // 
            this.rbCommercial.Location = new System.Drawing.Point(561, 67);
            this.rbCommercial.Name = "rbCommercial";
            this.rbCommercial.Size = new System.Drawing.Size(220, 23);
            this.rbCommercial.TabIndex = 26;
            this.rbCommercial.Text = "Commercial property";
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
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.selectPaymentMethod);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.inTransferReferenceNumber);
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.inNotes);
            this.panel1.Controls.Add(this.divider1);
            this.panel1.Controls.Add(this.divider2);
            this.panel1.Controls.Add(this.inDownPayment);
            this.panel1.Controls.Add(this.inSalePrice);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.SaleDate);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.selectContractStatus);
            this.panel1.Controls.Add(this.inBrokerageContractNumber);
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
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label6.Location = new System.Drawing.Point(402, 297);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(205, 22);
            this.label6.TabIndex = 45;
            this.label6.Text = "Down Payment";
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
            this.label4.Text = "Sale Price (Total) *";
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
            // divider1
            // 
            this.divider1.ColorSplit = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(152)))), ((int)(((byte)(152)))));
            this.divider1.Location = new System.Drawing.Point(37, 384);
            this.divider1.Name = "divider1";
            this.divider1.Size = new System.Drawing.Size(1045, 41);
            this.divider1.TabIndex = 42;
            this.divider1.Text = "Notes";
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
            // inDownPayment
            // 
            this.inDownPayment.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inDownPayment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inDownPayment.Location = new System.Drawing.Point(402, 325);
            this.inDownPayment.Name = "inDownPayment";
            this.inDownPayment.PlaceholderText = "e.g. 90000";
            this.inDownPayment.SelectionColor = System.Drawing.Color.Black;
            this.inDownPayment.Size = new System.Drawing.Size(320, 44);
            this.inDownPayment.TabIndex = 38;
            // 
            // inSalePrice
            // 
            this.inSalePrice.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inSalePrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inSalePrice.Location = new System.Drawing.Point(37, 325);
            this.inSalePrice.Name = "inSalePrice";
            this.inSalePrice.PlaceholderText = "e.g. 500000";
            this.inSalePrice.SelectionColor = System.Drawing.Color.Black;
            this.inSalePrice.Size = new System.Drawing.Size(320, 44);
            this.inSalePrice.TabIndex = 37;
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
            this.label13.Text = "Sale Date";
            // 
            // SaleDate
            // 
            this.SaleDate.Location = new System.Drawing.Point(402, 92);
            this.SaleDate.Name = "SaleDate";
            this.SaleDate.PlaceholderText = "Sale Date";
            this.SaleDate.Size = new System.Drawing.Size(320, 44);
            this.SaleDate.TabIndex = 33;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label12.Location = new System.Drawing.Point(762, 64);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(205, 22);
            this.label12.TabIndex = 32;
            this.label12.Text = "Contract Status *";
            // 
            // selectContractStatus
            // 
            this.selectContractStatus.DropDownArrow = true;
            this.selectContractStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectContractStatus.Location = new System.Drawing.Point(762, 92);
            this.selectContractStatus.Name = "selectContractStatus";
            this.selectContractStatus.PlaceholderText = "Status";
            this.selectContractStatus.Radius = 8;
            this.selectContractStatus.Size = new System.Drawing.Size(320, 44);
            this.selectContractStatus.TabIndex = 31;
            // 
            // inBrokerageContractNumber
            // 
            this.inBrokerageContractNumber.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inBrokerageContractNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inBrokerageContractNumber.Location = new System.Drawing.Point(37, 189);
            this.inBrokerageContractNumber.Name = "inBrokerageContractNumber";
            this.inBrokerageContractNumber.PlaceholderText = "e.g. 82392xxxx";
            this.inBrokerageContractNumber.SelectionColor = System.Drawing.Color.Black;
            this.inBrokerageContractNumber.Size = new System.Drawing.Size(320, 44);
            this.inBrokerageContractNumber.TabIndex = 30;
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
            this.label3.Text = "Brokerage Contract Number";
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
            // inTransferReferenceNumber
            // 
            this.inTransferReferenceNumber.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inTransferReferenceNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inTransferReferenceNumber.Location = new System.Drawing.Point(402, 189);
            this.inTransferReferenceNumber.Name = "inTransferReferenceNumber";
            this.inTransferReferenceNumber.PlaceholderText = "e.g. 82392xxxx";
            this.inTransferReferenceNumber.SelectionColor = System.Drawing.Color.Black;
            this.inTransferReferenceNumber.Size = new System.Drawing.Size(320, 44);
            this.inTransferReferenceNumber.TabIndex = 49;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label10.Location = new System.Drawing.Point(402, 161);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(205, 22);
            this.label10.TabIndex = 50;
            this.label10.Text = "Transfer Reference Number";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // selectPaymentMethod
            // 
            this.selectPaymentMethod.DropDownArrow = true;
            this.selectPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectPaymentMethod.Location = new System.Drawing.Point(762, 325);
            this.selectPaymentMethod.Name = "selectPaymentMethod";
            this.selectPaymentMethod.PlaceholderText = "Payment";
            this.selectPaymentMethod.Radius = 8;
            this.selectPaymentMethod.Size = new System.Drawing.Size(320, 44);
            this.selectPaymentMethod.TabIndex = 51;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label5.Location = new System.Drawing.Point(762, 297);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(205, 22);
            this.label5.TabIndex = 52;
            this.label5.Text = "Payment Method *";
            // 
            // ucSaleContractsAddEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label2);
            this.Name = "ucSaleContractsAddEdit";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Load += new System.EventHandler(this.ucSaleContractsAddEdit_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.gbPropertyType.ResumeLayout(false);
            this.gbSelectedProperty.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label label2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private AntdUI.Panel panel2;
        private AntdUI.Button btnNext;
        private System.Windows.Forms.GroupBox gbPropertyType;
        private AntdUI.Label label1;
        private AntdUI.Radio rbComplete;
        private AntdUI.Radio rbResidential;
        private AntdUI.Radio rbCommercial;
        private System.Windows.Forms.GroupBox gbSelectedProperty;
        private AntdUI.Select selectCompleteProperty;
        private AntdUI.Select selectProperty;
        private AntdUI.Label label11;
        private System.Windows.Forms.TabPage tabPage2;
        private AntdUI.Panel panel1;
        private AntdUI.Label label10;
        private AntdUI.Input inTransferReferenceNumber;
        private AntdUI.Button btnCancel;
        private AntdUI.Button btnSave;
        private AntdUI.Label label6;
        private AntdUI.Label label4;
        private AntdUI.Input inNotes;
        private AntdUI.Divider divider1;
        private AntdUI.Divider divider2;
        private AntdUI.Input inDownPayment;
        private AntdUI.Input inSalePrice;
        private AntdUI.Label label13;
        private AntdUI.DatePicker SaleDate;
        private AntdUI.Label label12;
        private AntdUI.Select selectContractStatus;
        private AntdUI.Input inBrokerageContractNumber;
        private AntdUI.Label label3;
        private AntdUI.Label label9;
        private AntdUI.Select selectClient;
        private AntdUI.Label label7;
        private AntdUI.Label label5;
        private AntdUI.Select selectPaymentMethod;
    }
}
