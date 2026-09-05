namespace PropertyManagement.UserControlsForms
{
    partial class ucSaleContracts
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
            this.dtpEnd = new AntdUI.DatePicker();
            this.dtpStart = new AntdUI.DatePicker();
            this.selectStatus = new AntdUI.SelectMultiple();
            this.btnReset = new AntdUI.Button();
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
            this.btnAdd.Location = new System.Drawing.Point(928, 25);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(191, 42);
            this.btnAdd.TabIndex = 22;
            this.btnAdd.Text = "+ Add Sale Contract";
            this.btnAdd.Toggle = true;
            this.btnAdd.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnAdd.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            // 
            // panel2
            // 
            this.panel2.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.table1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(25, 150);
            this.panel2.Name = "panel2";
            this.panel2.Radius = 8;
            this.panel2.Shadow = 5;
            this.panel2.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Size = new System.Drawing.Size(1094, 521);
            this.panel2.TabIndex = 21;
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
            this.pagination1.Size = new System.Drawing.Size(237, 23);
            this.pagination1.TabIndex = 0;
            this.pagination1.Text = "pagination1";
            this.pagination1.Total = 35;
            // 
            // panel1
            // 
            this.panel1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.dtpEnd);
            this.panel1.Controls.Add(this.dtpStart);
            this.panel1.Controls.Add(this.selectStatus);
            this.panel1.Controls.Add(this.btnReset);
            this.panel1.Controls.Add(this.txtSearch);
            this.panel1.Location = new System.Drawing.Point(25, 73);
            this.panel1.Name = "panel1";
            this.panel1.Radius = 8;
            this.panel1.Shadow = 5;
            this.panel1.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel1.Size = new System.Drawing.Size(1094, 71);
            this.panel1.TabIndex = 20;
            this.panel1.Text = "panel1";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new System.Drawing.Point(730, 11);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.PlaceholderText = "Start End";
            this.dtpEnd.Size = new System.Drawing.Size(137, 49);
            this.dtpEnd.TabIndex = 11;
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(587, 11);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.PlaceholderText = "Start Date";
            this.dtpStart.Size = new System.Drawing.Size(137, 49);
            this.dtpStart.TabIndex = 10;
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
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(8, 11);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Search contract, property or client";
            this.txtSearch.Size = new System.Drawing.Size(391, 49);
            this.txtSearch.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(29, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(338, 55);
            this.label2.TabIndex = 19;
            this.label2.Text = "Sale Contracts";
            // 
            // ucSaleContracts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label2);
            this.Name = "ucSaleContracts";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Tag = "Sale Contracts";
            this.Load += new System.EventHandler(this.ucSaleContracts_Load);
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
        private AntdUI.DatePicker dtpEnd;
        private AntdUI.DatePicker dtpStart;
        private AntdUI.SelectMultiple selectStatus;
        private AntdUI.Button btnReset;
        private AntdUI.Input txtSearch;
        private AntdUI.Label label2;
    }
}
