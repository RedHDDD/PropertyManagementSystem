namespace PropertyManagement.UserControlsForms
{
    partial class ucProperties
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
            this.panel1 = new AntdUI.Panel();
            this.selectMultipleDistricts = new AntdUI.SelectMultiple();
            this.selectMultipleCities = new AntdUI.SelectMultiple();
            this.btnReset = new AntdUI.Button();
            this.selectMultipleCategories = new AntdUI.SelectMultiple();
            this.txtSearch = new AntdUI.Input();
            this.panel2 = new AntdUI.Panel();
            this.table1 = new AntdUI.Table();
            this.panel3 = new AntdUI.Panel();
            this.lblRecord = new AntdUI.Label();
            this.pagination1 = new AntdUI.Pagination();
            this.btnAdd = new AntdUI.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(29, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(207, 55);
            this.label2.TabIndex = 3;
            this.label2.Text = "Properties";
            // 
            // panel1
            // 
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.selectMultipleDistricts);
            this.panel1.Controls.Add(this.selectMultipleCities);
            this.panel1.Controls.Add(this.btnReset);
            this.panel1.Controls.Add(this.selectMultipleCategories);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Location = new System.Drawing.Point(21, 63);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 8;
            this.panel1.Shadow = 5;
            this.panel1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Size = new System.Drawing.Size(1094, 71);
            this.panel1.TabIndex = 4;
            this.panel1.Text = "panel1";
            // 
            // selectMultipleDistricts
            // 
            this.selectMultipleDistricts.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectMultipleDistricts.Items.AddRange(new object[] {
            "All categories"});
            this.selectMultipleDistricts.Location = new System.Drawing.Point(769, 11);
            this.selectMultipleDistricts.Name = "selectMultipleDistricts";
            this.selectMultipleDistricts.PlaceholderText = "All Districts";
            this.selectMultipleDistricts.Size = new System.Drawing.Size(220, 49);
            this.selectMultipleDistricts.TabIndex = 10;
            this.selectMultipleDistricts.SelectedValueChanged += new AntdUI.ObjectsEventHandler(this.Filters_SelectedValueChanged);
            // 
            // selectMultipleCities
            // 
            this.selectMultipleCities.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectMultipleCities.Items.AddRange(new object[] {
            "All categories"});
            this.selectMultipleCities.Location = new System.Drawing.Point(587, 11);
            this.selectMultipleCities.Name = "selectMultipleCities";
            this.selectMultipleCities.PlaceholderText = "All Cities";
            this.selectMultipleCities.Size = new System.Drawing.Size(176, 49);
            this.selectMultipleCities.TabIndex = 9;
            this.selectMultipleCities.SelectedValueChanged += new AntdUI.ObjectsEventHandler(this.Filters_SelectedValueChanged);
            // 
            // btnReset
            // 
            this.btnReset.BorderWidth = 1F;
            this.btnReset.Font = new System.Drawing.Font("Segoe UI Black", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(995, 11);
            this.btnReset.Name = "btnReset";
            this.btnReset.Radius = 8;
            this.btnReset.Size = new System.Drawing.Size(87, 49);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Reset";
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // selectMultipleCategories
            // 
            this.selectMultipleCategories.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectMultipleCategories.Items.AddRange(new object[] {
            "All categories"});
            this.selectMultipleCategories.Location = new System.Drawing.Point(405, 11);
            this.selectMultipleCategories.Name = "selectMultipleCategories";
            this.selectMultipleCategories.PlaceholderText = "All Categories";
            this.selectMultipleCategories.Size = new System.Drawing.Size(176, 49);
            this.selectMultipleCategories.TabIndex = 5;
            this.selectMultipleCategories.SelectedValueChanged += new AntdUI.ObjectsEventHandler(this.Filters_SelectedValueChanged);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(8, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search by property ID or title";
            this.txtSearch.Size = new System.Drawing.Size(391, 49);
            this.txtSearch.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.table1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(21, 140);
            this.panel2.Name = "panel2";
            this.panel2.Radius = 8;
            this.panel2.Shadow = 5;
            this.panel2.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Size = new System.Drawing.Size(1094, 521);
            this.panel2.TabIndex = 5;
            this.panel2.Text = "panel2";
            // 
            // table1
            // 
            this.table1.AutoSizeColumnsMode = AntdUI.ColumnsMode.Fill;
            this.table1.BackColor = System.Drawing.Color.Transparent;
            this.table1.Bordered = true;
            this.table1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table1.EmptyHeader = true;
            this.table1.EmptyText = "No Data";
            this.table1.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.table1.Gap = 12;
            this.table1.Location = new System.Drawing.Point(5, 5);
            this.table1.Name = "table1";
            this.table1.RowHeight = 48;
            this.table1.Size = new System.Drawing.Size(1084, 465);
            this.table1.TabIndex = 7;
            // 
            // panel3
            // 
            this.panel3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel3.Controls.Add(this.lblRecord);
            this.panel3.Controls.Add(this.pagination1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(5, 470);
            this.panel3.Name = "panel3";
            this.panel3.Radius = 8;
            this.panel3.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel3.Size = new System.Drawing.Size(1084, 46);
            this.panel3.TabIndex = 6;
            this.panel3.Text = "panel3";
            // 
            // lblRecord
            // 
            this.lblRecord.BackColor = System.Drawing.Color.Transparent;
            this.lblRecord.Location = new System.Drawing.Point(68, 11);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(201, 23);
            this.lblRecord.TabIndex = 1;
            this.lblRecord.Text = "Showing 1-6 of 36 records";
            // 
            // pagination1
            // 
            this.pagination1.BackColor = System.Drawing.Color.Transparent;
            this.pagination1.Location = new System.Drawing.Point(429, 13);
            this.pagination1.Name = "pagination1";
            this.pagination1.PageSize = 6;
            this.pagination1.Size = new System.Drawing.Size(249, 23);
            this.pagination1.TabIndex = 0;
            this.pagination1.Text = "pagination1";
            this.pagination1.Total = 35;
            // 
            // btnAdd
            // 
            this.btnAdd.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(932, 15);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(191, 42);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "+ Add Property";
            this.btnAdd.Toggle = true;
            this.btnAdd.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnAdd.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            // 
            // ucProperties
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Name = "ucProperties";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Tag = "Properties";
            this.Load += new System.EventHandler(this.ucProperties_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label label2;
        private AntdUI.Panel panel1;
        private AntdUI.Input txtSearch;
        private AntdUI.SelectMultiple selectMultipleCategories;
        private AntdUI.Button btnReset;
        private AntdUI.Panel panel2;
        private AntdUI.Panel panel3;
        private AntdUI.Table table1;
        private AntdUI.Label lblRecord;
        private AntdUI.Pagination pagination1;
        private AntdUI.Button btnAdd;
        private AntdUI.SelectMultiple selectMultipleCities;
        private AntdUI.SelectMultiple selectMultipleDistricts;
    }
}
