namespace PropertyManagement.UserControlsForms.Users
{
    partial class frmChangePassword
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
            this.pnlPasswords = new AntdUI.Panel();
            this.btnChangePassword = new AntdUI.Button();
            this.label1 = new AntdUI.Label();
            this.inCurrentPassword = new AntdUI.Input();
            this.label8 = new AntdUI.Label();
            this.inNewPasswordConfirme = new AntdUI.Input();
            this.label7 = new AntdUI.Label();
            this.inNewPassword = new AntdUI.Input();
            this.label13 = new AntdUI.Label();
            this.pnlPasswords.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlPasswords
            // 
            this.pnlPasswords.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlPasswords.Controls.Add(this.btnChangePassword);
            this.pnlPasswords.Controls.Add(this.label1);
            this.pnlPasswords.Controls.Add(this.inCurrentPassword);
            this.pnlPasswords.Controls.Add(this.label8);
            this.pnlPasswords.Controls.Add(this.inNewPasswordConfirme);
            this.pnlPasswords.Controls.Add(this.label7);
            this.pnlPasswords.Controls.Add(this.inNewPassword);
            this.pnlPasswords.Controls.Add(this.label13);
            this.pnlPasswords.Location = new System.Drawing.Point(12, 49);
            this.pnlPasswords.Name = "pnlPasswords";
            this.pnlPasswords.Radius = 8;
            this.pnlPasswords.Shadow = 5;
            this.pnlPasswords.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlPasswords.Size = new System.Drawing.Size(394, 480);
            this.pnlPasswords.TabIndex = 33;
            this.pnlPasswords.Text = "panel1";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.Location = new System.Drawing.Point(116, 417);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(155, 42);
            this.btnChangePassword.TabIndex = 34;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.Toggle = true;
            this.btnChangePassword.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnChangePassword.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label1.Location = new System.Drawing.Point(46, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 22);
            this.label1.TabIndex = 33;
            this.label1.Text = "Current Password *";
            // 
            // inCurrentPassword
            // 
            this.inCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inCurrentPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inCurrentPassword.Location = new System.Drawing.Point(37, 93);
            this.inCurrentPassword.Name = "inCurrentPassword";
            this.inCurrentPassword.PlaceholderText = "";
            this.inCurrentPassword.SelectionColor = System.Drawing.Color.Black;
            this.inCurrentPassword.Size = new System.Drawing.Size(320, 44);
            this.inCurrentPassword.TabIndex = 32;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label8.Location = new System.Drawing.Point(46, 267);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(205, 22);
            this.label8.TabIndex = 31;
            this.label8.Text = "Confirme New Password *";
            // 
            // inNewPasswordConfirme
            // 
            this.inNewPasswordConfirme.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inNewPasswordConfirme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inNewPasswordConfirme.Location = new System.Drawing.Point(37, 295);
            this.inNewPasswordConfirme.Name = "inNewPasswordConfirme";
            this.inNewPasswordConfirme.PlaceholderText = "";
            this.inNewPasswordConfirme.SelectionColor = System.Drawing.Color.Black;
            this.inNewPasswordConfirme.Size = new System.Drawing.Size(320, 44);
            this.inNewPasswordConfirme.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label7.Location = new System.Drawing.Point(46, 183);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(205, 22);
            this.label7.TabIndex = 29;
            this.label7.Text = "New Password *";
            // 
            // inNewPassword
            // 
            this.inNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inNewPassword.Location = new System.Drawing.Point(37, 211);
            this.inNewPassword.Name = "inNewPassword";
            this.inNewPassword.PlaceholderText = "";
            this.inNewPassword.SelectionColor = System.Drawing.Color.Black;
            this.inNewPassword.Size = new System.Drawing.Size(320, 44);
            this.inNewPassword.TabIndex = 28;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label13.Location = new System.Drawing.Point(15, 8);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(205, 22);
            this.label13.TabIndex = 13;
            this.label13.Text = "Passwords";
            // 
            // frmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(431, 541);
            this.Controls.Add(this.pnlPasswords);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.Name = "frmChangePassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "frmChangePassword";
            this.Load += new System.EventHandler(this.frmChangePassword_Load);
            this.pnlPasswords.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel pnlPasswords;
        private AntdUI.Label label8;
        private AntdUI.Input inNewPasswordConfirme;
        private AntdUI.Label label7;
        private AntdUI.Input inNewPassword;
        private AntdUI.Label label13;
        private AntdUI.Label label1;
        private AntdUI.Input inCurrentPassword;
        private AntdUI.Button btnChangePassword;
    }
}