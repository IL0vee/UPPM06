namespace UPPM06
{
    partial class Registration
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.TitleLabel = new System.Windows.Forms.Label();
            this.LoginTextBox = new System.Windows.Forms.TextBox();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.AuthorizationButton = new System.Windows.Forms.Button();
            this.RegistrationButton = new System.Windows.Forms.Button();
            this.ExitForm = new System.Windows.Forms.Button();
            this.RollUpForm = new System.Windows.Forms.Button();
            this.PassVisibleButton = new System.Windows.Forms.Button();
            this.LoginLable = new System.Windows.Forms.Label();
            this.PassLable = new System.Windows.Forms.Label();
            this.AdminCheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // TitleLabel
            // 
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.White;
            this.TitleLabel.Location = new System.Drawing.Point(2, 54);
            this.TitleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(362, 21);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.Text = "Авторизуйтесь или зарегистрируйтесь ниже";
            this.TitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoginTextBox
            // 
            this.LoginTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.LoginTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LoginTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.LoginTextBox.ForeColor = System.Drawing.Color.White;
            this.LoginTextBox.Location = new System.Drawing.Point(94, 127);
            this.LoginTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.LoginTextBox.Name = "LoginTextBox";
            this.LoginTextBox.Size = new System.Drawing.Size(180, 25);
            this.LoginTextBox.TabIndex = 1;
            // 
            // PasswordTextBox
            // 
            this.PasswordTextBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.PasswordTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PasswordTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.PasswordTextBox.ForeColor = System.Drawing.Color.White;
            this.PasswordTextBox.Location = new System.Drawing.Point(94, 189);
            this.PasswordTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.Size = new System.Drawing.Size(180, 25);
            this.PasswordTextBox.TabIndex = 2;
            this.PasswordTextBox.TextChanged += new System.EventHandler(this.PasswordTextBox_TextChanged);
            // 
            // AuthorizationButton
            // 
            this.AuthorizationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.AuthorizationButton.FlatAppearance.BorderSize = 0;
            this.AuthorizationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AuthorizationButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.AuthorizationButton.ForeColor = System.Drawing.Color.White;
            this.AuthorizationButton.Location = new System.Drawing.Point(94, 248);
            this.AuthorizationButton.Margin = new System.Windows.Forms.Padding(2);
            this.AuthorizationButton.Name = "AuthorizationButton";
            this.AuthorizationButton.Size = new System.Drawing.Size(180, 28);
            this.AuthorizationButton.TabIndex = 3;
            this.AuthorizationButton.Text = "Авторизация";
            this.AuthorizationButton.UseVisualStyleBackColor = false;
            this.AuthorizationButton.Click += new System.EventHandler(this.AuthorizationButton_Click);
            // 
            // RegistrationButton
            // 
            this.RegistrationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.RegistrationButton.FlatAppearance.BorderSize = 0;
            this.RegistrationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RegistrationButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.RegistrationButton.ForeColor = System.Drawing.Color.White;
            this.RegistrationButton.Location = new System.Drawing.Point(94, 306);
            this.RegistrationButton.Margin = new System.Windows.Forms.Padding(2);
            this.RegistrationButton.Name = "RegistrationButton";
            this.RegistrationButton.Size = new System.Drawing.Size(180, 28);
            this.RegistrationButton.TabIndex = 4;
            this.RegistrationButton.Text = "Регистрация";
            this.RegistrationButton.UseVisualStyleBackColor = false;
            this.RegistrationButton.Click += new System.EventHandler(this.RegistrationButton_Click);
            // 
            // ExitForm
            // 
            this.ExitForm.BackColor = System.Drawing.Color.Transparent;
            this.ExitForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.ExitForm.ForeColor = System.Drawing.Color.White;
            this.ExitForm.Location = new System.Drawing.Point(334, 11);
            this.ExitForm.Margin = new System.Windows.Forms.Padding(2);
            this.ExitForm.Name = "ExitForm";
            this.ExitForm.Size = new System.Drawing.Size(30, 29);
            this.ExitForm.TabIndex = 5;
            this.ExitForm.Text = "✕";
            this.ExitForm.UseVisualStyleBackColor = false;
            this.ExitForm.Click += new System.EventHandler(this.ExitForm_Click);
            // 
            // RollUpForm
            // 
            this.RollUpForm.BackColor = System.Drawing.Color.Transparent;
            this.RollUpForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.RollUpForm.ForeColor = System.Drawing.Color.DarkGray;
            this.RollUpForm.Location = new System.Drawing.Point(301, 11);
            this.RollUpForm.Margin = new System.Windows.Forms.Padding(2);
            this.RollUpForm.Name = "RollUpForm";
            this.RollUpForm.Size = new System.Drawing.Size(29, 29);
            this.RollUpForm.TabIndex = 6;
            this.RollUpForm.Text = "—";
            this.RollUpForm.UseVisualStyleBackColor = false;
            this.RollUpForm.Click += new System.EventHandler(this.RollUpForm_Click);
            // 
            // PassVisibleButton
            // 
            this.PassVisibleButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.PassVisibleButton.FlatAppearance.BorderSize = 0;
            this.PassVisibleButton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.PassVisibleButton.Font = new System.Drawing.Font("Segoe UI Emoji", 10F);
            this.PassVisibleButton.ForeColor = System.Drawing.Color.Transparent;
            this.PassVisibleButton.Location = new System.Drawing.Point(279, 187);
            this.PassVisibleButton.Name = "PassVisibleButton";
            this.PassVisibleButton.Size = new System.Drawing.Size(30, 25);
            this.PassVisibleButton.TabIndex = 7;
            this.PassVisibleButton.Text = "👁";
            this.PassVisibleButton.UseVisualStyleBackColor = false;
            this.PassVisibleButton.Click += new System.EventHandler(this.PassVisibleButton_Click);
            // 
            // LoginLable
            // 
            this.LoginLable.AutoSize = true;
            this.LoginLable.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.LoginLable.ForeColor = System.Drawing.Color.White;
            this.LoginLable.Location = new System.Drawing.Point(90, 104);
            this.LoginLable.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LoginLable.Name = "LoginLable";
            this.LoginLable.Size = new System.Drawing.Size(63, 21);
            this.LoginLable.TabIndex = 8;
            this.LoginLable.Text = "Логин:";
            this.LoginLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PassLable
            // 
            this.PassLable.AutoSize = true;
            this.PassLable.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.PassLable.ForeColor = System.Drawing.Color.White;
            this.PassLable.Location = new System.Drawing.Point(90, 166);
            this.PassLable.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PassLable.Name = "PassLable";
            this.PassLable.Size = new System.Drawing.Size(74, 21);
            this.PassLable.TabIndex = 9;
            this.PassLable.Text = "Пароль:";
            this.PassLable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AdminCheckBox
            // 
            this.AdminCheckBox.AutoSize = true;
            this.AdminCheckBox.BackColor = System.Drawing.Color.Transparent;
            this.AdminCheckBox.ForeColor = System.Drawing.Color.White;
            this.AdminCheckBox.Location = new System.Drawing.Point(94, 351);
            this.AdminCheckBox.Name = "AdminCheckBox";
            this.AdminCheckBox.Size = new System.Drawing.Size(186, 17);
            this.AdminCheckBox.TabIndex = 10;
            this.AdminCheckBox.Text = "Регистрация администратором";
            this.AdminCheckBox.UseVisualStyleBackColor = false;
            // 
            // Registration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(375, 400);
            this.Controls.Add(this.AdminCheckBox);
            this.Controls.Add(this.PassLable);
            this.Controls.Add(this.LoginLable);
            this.Controls.Add(this.PassVisibleButton);
            this.Controls.Add(this.TitleLabel);
            this.Controls.Add(this.LoginTextBox);
            this.Controls.Add(this.PasswordTextBox);
            this.Controls.Add(this.AuthorizationButton);
            this.Controls.Add(this.RegistrationButton);
            this.Controls.Add(this.ExitForm);
            this.Controls.Add(this.RollUpForm);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Registration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registration";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.TextBox LoginTextBox;
        private System.Windows.Forms.Button AuthorizationButton;
        private System.Windows.Forms.Button RegistrationButton;
        private System.Windows.Forms.Button ExitForm;
        private System.Windows.Forms.Button RollUpForm;
        private System.Windows.Forms.Button PassVisibleButton;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.Label LoginLable;
        private System.Windows.Forms.Label PassLable;
        private System.Windows.Forms.CheckBox AdminCheckBox;
    }
}