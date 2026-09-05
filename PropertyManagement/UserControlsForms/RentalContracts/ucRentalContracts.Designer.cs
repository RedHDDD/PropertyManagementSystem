namespace PropertyManagement.UserControlsForms.RentalContracts
{
    partial class ucRentalContracts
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
            this.btnAdd = new AntdUI.Button();
            this.panel2 = new AntdUI.Panel();
            this.table1 = new AntdUI.Table();
            this.panel3 = new AntdUI.Panel();
            this.label1 = new AntdUI.Label();
            this.pagination1 = new AntdUI.Pagination();
            this.panel1 = new AntdUI.Panel();
            this.EndDate = new AntdUI.DatePicker();
            this.StartDate = new AntdUI.DatePicker();
            this.selectStatus = new AntdUI.SelectMultiple();
            this.btnRest = new AntdUI.Button();
            this.txtSearch = new AntdUI.Input();
            this.label2 = new AntdUI.Label();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(922, 26);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(191, 42);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "+ Add Rental Contract";
            this.btnAdd.Toggle = true;
            this.btnAdd.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnAdd.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // panel2
            // 
            this.panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.table1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(19, 151);
            this.panel2.Name = "panel2";
            this.panel2.Radius = 8;
            this.panel2.Shadow = 5;
            this.panel2.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Size = new System.Drawing.Size(1094, 521);
            this.panel2.TabIndex = 17;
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
            this.table1.CellClick += new AntdUI.Table.ClickEventHandler(this.table1_CellClick);
            // 
            // panel3
            // 
            this.panel3.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel3.Controls.Add(this.label1);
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
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(68, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(201, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Showing 1-6 of 36 records";
            // 
            // pagination1
            // 
            this.pagination1.BackColor = System.Drawing.Color.Transparent;
            this.pagination1.Location = new System.Drawing.Point(429, 13);
            this.pagination1.Name = "pagination1";
            this.pagination1.PageSize = 6;
            this.pagination1.Size = new System.Drawing.Size(245, 23);
            this.pagination1.TabIndex = 0;
            this.pagination1.Text = "pagination1";
            this.pagination1.Total = 35;
            // 
            // panel1
            // 
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.EndDate);
            this.panel1.Controls.Add(this.StartDate);
            this.panel1.Controls.Add(this.selectStatus);
            this.panel1.Controls.Add(this.btnRest);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Location = new System.Drawing.Point(19, 74);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 8;
            this.panel1.Shadow = 5;
            this.panel1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Size = new System.Drawing.Size(1094, 71);
            this.panel1.TabIndex = 16;
            this.panel1.Text = "panel1";
            // 
            // EndDate
            // 
            this.EndDate.Location = new System.Drawing.Point(730, 11);
            this.EndDate.Name = "EndDate";
            this.EndDate.PlaceholderText = "Start End";
            this.EndDate.Size = new System.Drawing.Size(137, 49);
            this.EndDate.TabIndex = 11;
            this.EndDate.ValueChanged += new AntdUI.DateTimeNEventHandler(this.DateFilter_ValueChanged);
            // 
            // StartDate
            // 
            this.StartDate.Location = new System.Drawing.Point(587, 11);
            this.StartDate.Name = "StartDate";
            this.StartDate.PlaceholderText = "Start Date";
            this.StartDate.Size = new System.Drawing.Size(137, 49);
            this.StartDate.TabIndex = 10;
            this.StartDate.ValueChanged += new AntdUI.DateTimeNEventHandler(this.DateFilter_ValueChanged);
            // 
            // selectStatus
            // 
            this.selectStatus.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectStatus.Items.AddRange(new object[] {
            "All categories"});
            this.selectStatus.Location = new System.Drawing.Point(405, 11);
            this.selectStatus.Name = "selectStatus";
            this.selectStatus.PlaceholderText = "All Status";
            this.selectStatus.Size = new System.Drawing.Size(176, 49);
            this.selectStatus.TabIndex = 9;
            this.selectStatus.SelectedValueChanged += new AntdUI.ObjectsEventHandler(this.selectStatus_SelectedValueChanged);
            // 
            // btnRest
            // 
            this.btnRest.BorderWidth = 1F;
            this.btnRest.Font = new System.Drawing.Font("Segoe UI Black", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRest.Location = new System.Drawing.Point(995, 11);
            this.btnRest.Name = "btnRest";
            this.btnRest.Radius = 8;
            this.btnRest.Size = new System.Drawing.Size(87, 49);
            this.btnRest.TabIndex = 8;
            this.btnRest.Text = "Reset";
            this.btnRest.Click += new System.EventHandler(this.btnRest_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(8, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search contract, Ejar Number or client";
            this.txtSearch.Size = new System.Drawing.Size(391, 49);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(29, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(338, 55);
            this.label2.TabIndex = 15;
            this.label2.Text = "Rental Contracts";
            // 
            // ucRentalContracts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Name = "ucRentalContracts";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Tag = "Rental Contracts";
            this.Load += new System.EventHandler(this.ucRentalContracts_Load);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Button btnAdd;
        private AntdUI.Panel panel2;
        private AntdUI.Table table1;
        private AntdUI.Panel panel3;
        private AntdUI.Label label1;
        private AntdUI.Pagination pagination1;
        private AntdUI.Panel panel1;
        private AntdUI.Button btnRest;
        private AntdUI.Input txtSearch;
        private AntdUI.Label label2;
        private AntdUI.DatePicker EndDate;
        private AntdUI.DatePicker StartDate;
        private AntdUI.SelectMultiple selectStatus;
    }
}
