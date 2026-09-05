namespace PropertyManagement
{
    partial class frmMain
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AntdUI.MenuItem menuItem1 = new AntdUI.MenuItem();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            AntdUI.MenuItem menuItem2 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem3 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem4 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem5 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem6 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem7 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem8 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem9 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem10 = new AntdUI.MenuItem();
            this.menu1 = new AntdUI.Menu();
            this.pageHeader1 = new AntdUI.PageHeader();
            this.PagesPath = new AntdUI.Breadcrumb();
            this.pnlMain = new AntdUI.In.Panel();
            this.pageHeader2 = new AntdUI.PageHeader();
            this.label1 = new AntdUI.Label();
            this.image3D1 = new AntdUI.Image3D();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.menu3 = new AntdUI.Menu();
            this.menu2 = new AntdUI.Menu();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.pageHeader1.SuspendLayout();
            this.pageHeader2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu1
            // 
            this.menu1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.menu1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menu1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menu1.ForeActive = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.menu1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.menu1.Gap = 10;
            this.menu1.HandCursor = System.Windows.Forms.Cursors.Arrow;
            this.menu1.itemMargin = 10;
            menuItem1.IconSvg = resources.GetString("menuItem1.IconSvg");
            menuItem1.ID = "menuDashboard";
            menuItem1.Name = "menuDashboard";
            menuItem1.Select = true;
            menuItem1.Text = "Dashboard";
            menuItem2.IconSvg = resources.GetString("menuItem2.IconSvg");
            menuItem2.ID = "menuProperties";
            menuItem2.Name = "menuProperties";
            menuItem2.Text = "Properties";
            menuItem3.IconSvg = resources.GetString("menuItem3.IconSvg");
            menuItem3.ID = "menuOwners";
            menuItem3.Name = "menuOwners";
            menuItem3.Text = "Owners";
            menuItem4.IconSvg = resources.GetString("menuItem4.IconSvg");
            menuItem4.ID = "menuClients";
            menuItem4.Name = "menuClients";
            menuItem4.Text = "Clients";
            menuItem5.IconSvg = resources.GetString("menuItem5.IconSvg");
            menuItem5.ID = "menuSaleContracts";
            menuItem5.Name = "menuSaleContracts";
            menuItem5.Text = "Sale Contracts";
            menuItem6.IconSvg = resources.GetString("menuItem6.IconSvg");
            menuItem6.ID = "menuRentalContracts";
            menuItem6.Name = "menuRentalContracts";
            menuItem6.Text = "Rental Contracts";
            menuItem7.IconSvg = resources.GetString("menuItem7.IconSvg");
            menuItem7.ID = "menuPayments";
            menuItem7.Name = "menuPayments";
            menuItem7.Text = "Rental Payments";
            menuItem8.IconSvg = resources.GetString("menuItem8.IconSvg");
            menuItem8.ID = "menuUsers";
            menuItem8.Name = "menuUsers";
            menuItem8.Text = "Users";
            this.menu1.Items.Add(menuItem1);
            this.menu1.Items.Add(menuItem2);
            this.menu1.Items.Add(menuItem3);
            this.menu1.Items.Add(menuItem4);
            this.menu1.Items.Add(menuItem5);
            this.menu1.Items.Add(menuItem6);
            this.menu1.Items.Add(menuItem7);
            this.menu1.Items.Add(menuItem8);
            this.menu1.Location = new System.Drawing.Point(3, 99);
            this.menu1.Name = "menu1";
            this.menu1.Radius = 8;
            this.menu1.Size = new System.Drawing.Size(219, 407);
            this.menu1.TabIndex = 0;
            this.menu1.Text = "menu1";
            this.menu1.SelectChanged += new AntdUI.SelectEventHandler(this.menu1_SelectChanged);
            // 
            // pageHeader1
            // 
            this.pageHeader1.BackColor = System.Drawing.Color.White;
            this.pageHeader1.Controls.Add(this.PagesPath);
            this.pageHeader1.DividerShow = true;
            this.pageHeader1.DividerThickness = 3F;
            this.pageHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader1.Location = new System.Drawing.Point(3, 3);
            this.pageHeader1.Name = "pageHeader1";
            this.pageHeader1.Size = new System.Drawing.Size(1153, 89);
            this.pageHeader1.TabIndex = 2;
            this.pageHeader1.Text = "";
            // 
            // PagesPath
            // 
            this.PagesPath.HandCursor = System.Windows.Forms.Cursors.Arrow;
            this.PagesPath.Location = new System.Drawing.Point(36, 26);
            this.PagesPath.Name = "PagesPath";
            this.PagesPath.Size = new System.Drawing.Size(835, 33);
            this.PagesPath.TabIndex = 2;
            this.PagesPath.Text = "breadcrumb1";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(3, 119);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1153, 739);
            this.pnlMain.TabIndex = 3;
            this.pnlMain.Text = "panel1";
            // 
            // pageHeader2
            // 
            this.pageHeader2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.pageHeader2.Controls.Add(this.label1);
            this.pageHeader2.Controls.Add(this.image3D1);
            this.pageHeader2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageHeader2.Location = new System.Drawing.Point(3, 3);
            this.pageHeader2.Name = "pageHeader2";
            this.pageHeader2.Size = new System.Drawing.Size(219, 90);
            this.pageHeader2.TabIndex = 4;
            this.pageHeader2.Text = "";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label1.Location = new System.Drawing.Point(44, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Property Management";
            // 
            // image3D1
            // 
            this.image3D1.Image = ((System.Drawing.Image)(resources.GetObject("image3D1.Image")));
            this.image3D1.ImageFit = AntdUI.TFit.Contain;
            this.image3D1.Location = new System.Drawing.Point(2, 26);
            this.image3D1.Name = "image3D1";
            this.image3D1.Size = new System.Drawing.Size(40, 38);
            this.image3D1.TabIndex = 0;
            this.image3D1.Text = "image3D1";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(62)))), ((int)(((byte)(85)))));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.menu3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.menu2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.menu1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.pageHeader2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 413F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 281F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(225, 861);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // menu3
            // 
            this.menu3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.menu3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menu3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menu3.ForeActive = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.menu3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.menu3.Gap = 10;
            this.menu3.HandCursor = System.Windows.Forms.Cursors.Arrow;
            this.menu3.itemMargin = 10;
            menuItem9.Font = new System.Drawing.Font("Segoe UI Black", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            menuItem9.IconSvg = resources.GetString("menuItem9.IconSvg");
            menuItem9.ID = "CurrentUser";
            menuItem9.Select = true;
            menuItem9.Text = "Username";
            this.menu3.Items.Add(menuItem9);
            this.menu3.Location = new System.Drawing.Point(3, 793);
            this.menu3.Name = "menu3";
            this.menu3.Radius = 8;
            this.menu3.Size = new System.Drawing.Size(219, 65);
            this.menu3.TabIndex = 6;
            this.menu3.Text = "menu3";
            this.menu3.SelectChanged += new AntdUI.SelectEventHandler(this.menu3_SelectChanged);
            // 
            // menu2
            // 
            this.menu2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.menu2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menu2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menu2.ForeActive = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.menu2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.menu2.Gap = 10;
            this.menu2.HandCursor = System.Windows.Forms.Cursors.Arrow;
            this.menu2.itemMargin = 10;
            menuItem10.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            menuItem10.IconSvg = resources.GetString("menuItem10.IconSvg");
            menuItem10.ID = "1";
            menuItem10.Name = "menuAdminPanel";
            menuItem10.Text = "About";
            this.menu2.Items.Add(menuItem10);
            this.menu2.Location = new System.Drawing.Point(3, 512);
            this.menu2.Name = "menu2";
            this.menu2.Radius = 8;
            this.menu2.Size = new System.Drawing.Size(219, 275);
            this.menu2.TabIndex = 5;
            this.menu2.Text = "menu2";
            this.menu2.SelectChanged += new AntdUI.SelectEventHandler(this.menu2_SelectChanged);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.pageHeader1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.pnlMain, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(225, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13.50211F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 86.49789F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1159, 861);
            this.tableLayoutPanel2.TabIndex = 6;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1384, 861);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Property Management System";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pageHeader1.ResumeLayout(false);
            this.pageHeader2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Menu menu1;
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.In.Panel pnlMain;
        private AntdUI.PageHeader pageHeader2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private AntdUI.Menu menu2;
        private AntdUI.Menu menu3;
        private AntdUI.Image3D image3D1;
        private AntdUI.Label label1;
        private AntdUI.Breadcrumb PagesPath;
    }
}