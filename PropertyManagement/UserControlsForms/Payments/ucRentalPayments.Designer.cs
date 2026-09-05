namespace PropertyManagement.UserControlsForms.Payments
{
    partial class ucRentalPayments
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
            this.panel2 = new AntdUI.Panel();
            this.table1 = new AntdUI.Table();
            this.panel3 = new AntdUI.Panel();
            this.lblRecord = new AntdUI.Label();
            this.pagination1 = new AntdUI.Pagination();
            this.panel1 = new AntdUI.Panel();
            this.dtpEnd = new AntdUI.DatePicker();
            this.dtpStart = new AntdUI.DatePicker();
            this.selectMethods = new AntdUI.SelectMultiple();
            this.btnReset = new AntdUI.Button();
            this.txtSearch = new AntdUI.Input();
            this.lblTitle = new AntdUI.Label();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.table1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(16, 154);
            this.panel2.Name = "panel2";
            this.panel2.Radius = 8;
            this.panel2.Shadow = 5;
            this.panel2.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Size = new System.Drawing.Size(1094, 521);
            this.panel2.TabIndex = 25;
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
            this.pagination1.Size = new System.Drawing.Size(251, 23);
            this.pagination1.TabIndex = 0;
            this.pagination1.Text = "pagination1";
            this.pagination1.Total = 35;
            // 
            // panel1
            // 
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.dtpEnd);
            this.panel1.Controls.Add(this.dtpStart);
            this.panel1.Controls.Add(this.selectMethods);
            this.panel1.Controls.Add(this.btnReset);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Location = new System.Drawing.Point(16, 77);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 8;
            this.panel1.Shadow = 5;
            this.panel1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Size = new System.Drawing.Size(1094, 71);
            this.panel1.TabIndex = 24;
            this.panel1.Text = "panel1";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new System.Drawing.Point(730, 11);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.PlaceholderText = "Start End";
            this.dtpEnd.Size = new System.Drawing.Size(137, 49);
            this.dtpEnd.TabIndex = 11;
            this.dtpEnd.ValueChanged += new AntdUI.DateTimeNEventHandler(this.DateFilter_ValueChanged);
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(587, 11);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.PlaceholderText = "Start Date";
            this.dtpStart.Size = new System.Drawing.Size(137, 49);
            this.dtpStart.TabIndex = 10;
            this.dtpStart.ValueChanged += new AntdUI.DateTimeNEventHandler(this.DateFilter_ValueChanged);
            // 
            // selectMethods
            // 
            this.selectMethods.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectMethods.Items.AddRange(new object[] {
            "All categories"});
            this.selectMethods.Location = new System.Drawing.Point(405, 11);
            this.selectMethods.Name = "selectMethods";
            this.selectMethods.PlaceholderText = "All methods";
            this.selectMethods.Size = new System.Drawing.Size(176, 49);
            this.selectMethods.TabIndex = 9;
            this.selectMethods.SelectedValueChanged += new AntdUI.ObjectsEventHandler(this.selectMethods_SelectedValueChanged);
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
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(8, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search payment, contract, client or reference";
            this.txtSearch.Size = new System.Drawing.Size(391, 49);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(29, 3);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(338, 55);
            this.lblTitle.TabIndex = 23;
            this.lblTitle.Text = "Payments";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // ucRentalPayments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTitle);
            this.Name = "ucRentalPayments";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Tag = "Payments";
            this.Load += new System.EventHandler(this.ucRentalPayments_Load);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private AntdUI.Panel panel2;
        private AntdUI.Table table1;
        private AntdUI.Panel panel3;
        private AntdUI.Label lblRecord;
        private AntdUI.Pagination pagination1;
        private AntdUI.Panel panel1;
        private AntdUI.DatePicker dtpEnd;
        private AntdUI.DatePicker dtpStart;
        private AntdUI.SelectMultiple selectMethods;
        private AntdUI.Button btnReset;
        private AntdUI.Input txtSearch;
        private AntdUI.Label lblTitle;
    }
}
