namespace PropertyManagement.UserControlsForms.Users
{
    partial class ucUsersAddEdit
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
            this.lblTitle = new AntdUI.Label();
            this.pnlPersonal = new AntdUI.Panel();
            this.label5 = new AntdUI.Label();
            this.selectRole = new AntdUI.Select();
            this.label3 = new AntdUI.Label();
            this.inUsername = new AntdUI.Input();
            this.badge1 = new AntdUI.Badge();
            this.label10 = new AntdUI.Label();
            this.switchStatus = new AntdUI.Switch();
            this.label6 = new AntdUI.Label();
            this.label4 = new AntdUI.Label();
            this.inLastName = new AntdUI.Input();
            this.inFirstName = new AntdUI.Input();
            this.label1 = new AntdUI.Label();
            this.btnCancel = new AntdUI.Button();
            this.btnSave = new AntdUI.Button();
            this.pnlPasswords = new AntdUI.Panel();
            this.label8 = new AntdUI.Label();
            this.inPasswordConfirm = new AntdUI.Input();
            this.label7 = new AntdUI.Label();
            this.inPassword = new AntdUI.Input();
            this.label13 = new AntdUI.Label();
            this.pnlAccountActions = new AntdUI.Panel();
            this.btnChangePassword = new AntdUI.Button();
            this.label12 = new AntdUI.Label();
            this.pnlPersonal.SuspendLayout();
            this.pnlPasswords.SuspendLayout();
            this.pnlAccountActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(29, 3);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(338, 55);
            this.lblTitle.TabIndex = 28;
            this.lblTitle.Text = "User Add/Edit";
            // 
            // pnlPersonal
            // 
            this.pnlPersonal.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlPersonal.Controls.Add(this.label5);
            this.pnlPersonal.Controls.Add(this.selectRole);
            this.pnlPersonal.Controls.Add(this.label3);
            this.pnlPersonal.Controls.Add(this.inUsername);
            this.pnlPersonal.Controls.Add(this.badge1);
            this.pnlPersonal.Controls.Add(this.label10);
            this.pnlPersonal.Controls.Add(this.switchStatus);
            this.pnlPersonal.Controls.Add(this.label6);
            this.pnlPersonal.Controls.Add(this.label4);
            this.pnlPersonal.Controls.Add(this.inLastName);
            this.pnlPersonal.Controls.Add(this.inFirstName);
            this.pnlPersonal.Controls.Add(this.label1);
            this.pnlPersonal.Location = new System.Drawing.Point(17, 64);
            this.pnlPersonal.Name = "pnlPersonal";
            this.pnlPersonal.Radius = 8;
            this.pnlPersonal.Shadow = 5;
            this.pnlPersonal.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlPersonal.Size = new System.Drawing.Size(1102, 261);
            this.pnlPersonal.TabIndex = 29;
            this.pnlPersonal.Text = "panel2";
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label5.Location = new System.Drawing.Point(392, 161);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(205, 22);
            this.label5.TabIndex = 29;
            this.label5.Text = "Role *";
            // 
            // selectRole
            // 
            this.selectRole.DropDownArrow = true;
            this.selectRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.selectRole.Location = new System.Drawing.Point(392, 189);
            this.selectRole.Name = "selectRole";
            this.selectRole.PlaceholderText = "Role";
            this.selectRole.Radius = 8;
            this.selectRole.Size = new System.Drawing.Size(320, 44);
            this.selectRole.TabIndex = 28;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label3.Location = new System.Drawing.Point(46, 61);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(205, 22);
            this.label3.TabIndex = 27;
            this.label3.Text = "Username *";
            // 
            // inUsername
            // 
            this.inUsername.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inUsername.Location = new System.Drawing.Point(46, 89);
            this.inUsername.Name = "inUsername";
            this.inUsername.PlaceholderText = "e.g. Abdullah";
            this.inUsername.SelectionColor = System.Drawing.Color.Black;
            this.inUsername.Size = new System.Drawing.Size(320, 44);
            this.inUsername.TabIndex = 26;
            // 
            // badge1
            // 
            this.badge1.BackColor = System.Drawing.Color.Transparent;
            this.badge1.Fill = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(138)))), ((int)(((byte)(9)))));
            this.badge1.Location = new System.Drawing.Point(973, 198);
            this.badge1.Name = "badge1";
            this.badge1.Size = new System.Drawing.Size(75, 23);
            this.badge1.TabIndex = 25;
            this.badge1.Text = "Active";
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label10.Location = new System.Drawing.Point(897, 161);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(205, 22);
            this.label10.TabIndex = 24;
            this.label10.Text = "Status *";
            // 
            // switchStatus
            // 
            this.switchStatus.BackColor = System.Drawing.Color.Transparent;
            this.switchStatus.Checked = true;
            this.switchStatus.Location = new System.Drawing.Point(882, 189);
            this.switchStatus.Name = "switchStatus";
            this.switchStatus.Size = new System.Drawing.Size(85, 44);
            this.switchStatus.TabIndex = 21;
            this.switchStatus.Text = "switch1";
            this.switchStatus.CheckedChanged += new AntdUI.BoolEventHandler(this.switchStatus_CheckedChanged);
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label6.Location = new System.Drawing.Point(742, 61);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(205, 22);
            this.label6.TabIndex = 19;
            this.label6.Text = "Last Name *";
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label4.Location = new System.Drawing.Point(392, 61);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(205, 22);
            this.label4.TabIndex = 17;
            this.label4.Text = "First Name *";
            // 
            // inLastName
            // 
            this.inLastName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inLastName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inLastName.Location = new System.Drawing.Point(742, 89);
            this.inLastName.Name = "inLastName";
            this.inLastName.PlaceholderText = "e.g. Al-Saad";
            this.inLastName.SelectionColor = System.Drawing.Color.Black;
            this.inLastName.Size = new System.Drawing.Size(320, 44);
            this.inLastName.TabIndex = 16;
            // 
            // inFirstName
            // 
            this.inFirstName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inFirstName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inFirstName.Location = new System.Drawing.Point(392, 89);
            this.inFirstName.Name = "inFirstName";
            this.inFirstName.PlaceholderText = "e.g. Abdullah";
            this.inFirstName.SelectionColor = System.Drawing.Color.Black;
            this.inFirstName.Size = new System.Drawing.Size(320, 44);
            this.inFirstName.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(15, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(205, 22);
            this.label1.TabIndex = 13;
            this.label1.Text = "Personal Information";
            // 
            // btnCancel
            // 
            this.btnCancel.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Location = new System.Drawing.Point(441, 663);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(108, 58);
            this.btnCancel.TabIndex = 31;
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
            this.btnSave.Location = new System.Drawing.Point(555, 663);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(155, 58);
            this.btnSave.TabIndex = 30;
            this.btnSave.Text = "Save User";
            this.btnSave.Toggle = true;
            this.btnSave.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnSave.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlPasswords
            // 
            this.pnlPasswords.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlPasswords.Controls.Add(this.label8);
            this.pnlPasswords.Controls.Add(this.inPasswordConfirm);
            this.pnlPasswords.Controls.Add(this.label7);
            this.pnlPasswords.Controls.Add(this.inPassword);
            this.pnlPasswords.Controls.Add(this.label13);
            this.pnlPasswords.Location = new System.Drawing.Point(17, 331);
            this.pnlPasswords.Name = "pnlPasswords";
            this.pnlPasswords.Radius = 8;
            this.pnlPasswords.Shadow = 5;
            this.pnlPasswords.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlPasswords.Size = new System.Drawing.Size(394, 261);
            this.pnlPasswords.TabIndex = 32;
            this.pnlPasswords.Text = "panel1";
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label8.Location = new System.Drawing.Point(46, 150);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(205, 22);
            this.label8.TabIndex = 31;
            this.label8.Text = "Password Confirme*";
            // 
            // inPasswordConfirm
            // 
            this.inPasswordConfirm.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inPasswordConfirm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inPasswordConfirm.Location = new System.Drawing.Point(46, 178);
            this.inPasswordConfirm.Name = "inPasswordConfirm";
            this.inPasswordConfirm.PlaceholderText = "";
            this.inPasswordConfirm.SelectionColor = System.Drawing.Color.Black;
            this.inPasswordConfirm.Size = new System.Drawing.Size(320, 44);
            this.inPasswordConfirm.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(158)))), ((int)(((byte)(158)))));
            this.label7.Location = new System.Drawing.Point(46, 66);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(205, 22);
            this.label7.TabIndex = 29;
            this.label7.Text = "Password *";
            // 
            // inPassword
            // 
            this.inPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(154)))), ((int)(((byte)(255)))));
            this.inPassword.Location = new System.Drawing.Point(46, 94);
            this.inPassword.Name = "inPassword";
            this.inPassword.PlaceholderText = "";
            this.inPassword.SelectionColor = System.Drawing.Color.Black;
            this.inPassword.Size = new System.Drawing.Size(320, 44);
            this.inPassword.TabIndex = 28;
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
            // pnlAccountActions
            // 
            this.pnlAccountActions.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlAccountActions.Controls.Add(this.btnChangePassword);
            this.pnlAccountActions.Controls.Add(this.label12);
            this.pnlAccountActions.Location = new System.Drawing.Point(725, 331);
            this.pnlAccountActions.Name = "pnlAccountActions";
            this.pnlAccountActions.Radius = 8;
            this.pnlAccountActions.Shadow = 5;
            this.pnlAccountActions.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.pnlAccountActions.Size = new System.Drawing.Size(394, 156);
            this.pnlAccountActions.TabIndex = 33;
            this.pnlAccountActions.Text = "panel3";
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BorderWidth = 2F;
            this.btnChangePassword.DefaultBack = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.Location = new System.Drawing.Point(34, 66);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Radius = 8;
            this.btnChangePassword.Size = new System.Drawing.Size(325, 58);
            this.btnChangePassword.TabIndex = 32;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.Toggle = true;
            this.btnChangePassword.ToggleBack = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnChangePassword.ToggleFore = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(59)))), ((int)(((byte)(86)))));
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(15, 8);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(205, 22);
            this.label12.TabIndex = 13;
            this.label12.Text = "Account Actions";
            // 
            // ucUsersAddEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlAccountActions);
            this.Controls.Add(this.pnlPasswords);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.pnlPersonal);
            this.Controls.Add(this.lblTitle);
            this.Name = "ucUsersAddEdit";
            this.Size = new System.Drawing.Size(1153, 739);
            this.Load += new System.EventHandler(this.ucUsersAddEdit_Load);
            this.pnlPersonal.ResumeLayout(false);
            this.pnlPasswords.ResumeLayout(false);
            this.pnlAccountActions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Label lblTitle;
        private AntdUI.Panel pnlPersonal;
        private AntdUI.Badge badge1;
        private AntdUI.Label label10;
        private AntdUI.Switch switchStatus;
        private AntdUI.Label label6;
        private AntdUI.Label label4;
        private AntdUI.Input inLastName;
        private AntdUI.Input inFirstName;
        private AntdUI.Label label1;
        private AntdUI.Button btnCancel;
        private AntdUI.Button btnSave;
        private AntdUI.Label label3;
        private AntdUI.Input inUsername;
        private AntdUI.Label label5;
        private AntdUI.Select selectRole;
        private AntdUI.Panel pnlPasswords;
        private AntdUI.Label label13;
        private AntdUI.Label label8;
        private AntdUI.Input inPasswordConfirm;
        private AntdUI.Label label7;
        private AntdUI.Input inPassword;
        private AntdUI.Panel pnlAccountActions;
        private AntdUI.Button btnChangePassword;
        private AntdUI.Label label12;
    }
}
