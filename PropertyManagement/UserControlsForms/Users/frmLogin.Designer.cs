namespace PropertyManagement.UserControlsForms.Users
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.inUsername = new AntdUI.Input();
            this.inPassword = new AntdUI.Input();
            this.btnLogin = new AntdUI.Button();
            this.label1 = new AntdUI.Label();
            this.label2 = new AntdUI.Label();
            this.ckRememberMe = new AntdUI.Checkbox();
            this.lblLog = new AntdUI.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(882, 496);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // inUsername
            // 
            this.inUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.inUsername.BadgeSize = 1F;
            this.inUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.inUsername.IconGap = 0F;
            this.inUsername.IconRatio = 1.5F;
            this.inUsername.Location = new System.Drawing.Point(512, 192);
            this.inUsername.Name = "inUsername";
            this.inUsername.PlaceholderText = "Username";
            this.inUsername.Prefix = ((System.Drawing.Image)(resources.GetObject("inUsername.Prefix")));
            this.inUsername.PrefixFormat = AntdUI.FormatFlags.Left;
            this.inUsername.SelectionColor = System.Drawing.SystemColors.ActiveCaption;
            this.inUsername.Size = new System.Drawing.Size(298, 44);
            this.inUsername.TabIndex = 29;
            this.inUsername.WaveSize = 0;
            // 
            // inPassword
            // 
            this.inPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.inPassword.BadgeSize = 1F;
            this.inPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inPassword.ForeColor = System.Drawing.Color.Black;
            this.inPassword.IconGap = 0F;
            this.inPassword.IconRatio = 1.5F;
            this.inPassword.IconRatioRight = 2.5F;
            this.inPassword.Location = new System.Drawing.Point(512, 269);
            this.inPassword.Name = "inPassword";
            this.inPassword.PlaceholderText = "Password";
            this.inPassword.Prefix = ((System.Drawing.Image)(resources.GetObject("inPassword.Prefix")));
            this.inPassword.SelectionColor = System.Drawing.SystemColors.ActiveCaption;
            this.inPassword.Size = new System.Drawing.Size(298, 44);
            this.inPassword.Suffix = ((System.Drawing.Image)(resources.GetObject("inPassword.Suffix")));
            this.inPassword.TabIndex = 30;
            this.inPassword.UseSystemPasswordChar = true;
            this.inPassword.WaveSize = 0;
            this.inPassword.SuffixClick += new System.Windows.Forms.MouseEventHandler(this.inPassword_SuffixClick);
            // 
            // btnLogin
            // 
            this.btnLogin.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(96)))), ((int)(((byte)(252)))));
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.Location = new System.Drawing.Point(512, 363);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.ShowArrow = true;
            this.btnLogin.Size = new System.Drawing.Size(298, 33);
            this.btnLogin.TabIndex = 31;
            this.btnLogin.Text = "Login";
            this.btnLogin.Toggle = true;
            this.btnLogin.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnLogin.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLogin.ToggleIconSvg = "";
            this.btnLogin.ToggleText = "Login";
            this.btnLogin.ToggleType = AntdUI.TTypeMini.Default;
            this.btnLogin.WaveSize = 0;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(521, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 40);
            this.label1.TabIndex = 32;
            this.label1.Text = "Login";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label2.Location = new System.Drawing.Point(521, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(247, 31);
            this.label2.TabIndex = 33;
            this.label2.Text = "Welcome back, please sign in to continue.\r\n";
            // 
            // ckRememberMe
            // 
            this.ckRememberMe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.ckRememberMe.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ckRememberMe.Location = new System.Drawing.Point(517, 319);
            this.ckRememberMe.Name = "ckRememberMe";
            this.ckRememberMe.Size = new System.Drawing.Size(149, 23);
            this.ckRememberMe.TabIndex = 34;
            this.ckRememberMe.Text = "Remember username";
            this.ckRememberMe.CheckedChanged += new AntdUI.BoolEventHandler(this.ckRememberMe_CheckedChanged);
            // 
            // lblLog
            // 
            this.lblLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.lblLog.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(67)))), ((int)(((byte)(54)))));
            this.lblLog.Location = new System.Drawing.Point(512, 409);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(298, 23);
            this.lblLog.TabIndex = 35;
            this.lblLog.Text = "error msgs";
            this.lblLog.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLog.Visible = false;
            this.lblLog.Click += new System.EventHandler(this.label3_Click);
            // 
            // frmLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(882, 496);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.ckRememberMe);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.inPassword);
            this.Controls.Add(this.inUsername);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Property Managment System (Login)";
            this.Load += new System.EventHandler(this.frmLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private AntdUI.Input inUsername;
        private AntdUI.Input inPassword;
        private AntdUI.Button btnLogin;
        private AntdUI.Label label1;
        private AntdUI.Label label2;
        private AntdUI.Checkbox ckRememberMe;
        private AntdUI.Label lblLog;
    }
}