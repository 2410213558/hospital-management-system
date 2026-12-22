#nullable disable
namespace hospital_mangement_project
{
    partial class UserEditForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            usernameLabel = new Label();
            usernameTextBox = new TextBox();
            roleLabel = new Label();
            roleComboBox = new ComboBox();
            patientLabel = new Label();
            patientComboBox = new ComboBox();
            passwordLabel = new Label();
            passwordTextBox = new TextBox();
            cancelButton = new Button();
            saveButton = new Button();
            SuspendLayout();
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.ForeColor = Color.FromArgb(25, 38, 63);
            usernameLabel.Location = new Point(24, 28);
            usernameLabel.Text = "Username *";
            usernameLabel.Name = "usernameLabel";
            usernameLabel.TabIndex = 0;
            // 
            // usernameTextBox
            // 
            usernameTextBox.Location = new Point(190, 24);
            usernameTextBox.Size = new Size(300, 30);
            usernameTextBox.Name = "usernameTextBox";
            usernameTextBox.TabIndex = 1;
            // 
            // roleLabel
            // 
            roleLabel.AutoSize = true;
            roleLabel.ForeColor = Color.FromArgb(25, 38, 63);
            roleLabel.Location = new Point(24, 74);
            roleLabel.Text = "Role *";
            roleLabel.Name = "roleLabel";
            roleLabel.TabIndex = 2;
            // 
            // roleComboBox
            // 
            roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roleComboBox.FormattingEnabled = true;
            roleComboBox.Items.AddRange(new object[] { "Admin", "Doctor", "Staff", "Patient" });
            roleComboBox.Location = new Point(190, 70);
            roleComboBox.Size = new Size(300, 31);
            roleComboBox.Name = "roleComboBox";
            roleComboBox.TabIndex = 3;
            // 
            // patientLabel
            // 
            patientLabel.AutoSize = true;
            patientLabel.ForeColor = Color.FromArgb(25, 38, 63);
            patientLabel.Location = new Point(24, 120);
            patientLabel.Text = "Linked patient (Patient role)";
            patientLabel.Name = "patientLabel";
            patientLabel.TabIndex = 4;
            // 
            // patientComboBox
            // 
            patientComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            patientComboBox.FormattingEnabled = true;
            patientComboBox.Location = new Point(190, 116);
            patientComboBox.Size = new Size(300, 31);
            patientComboBox.Name = "patientComboBox";
            patientComboBox.TabIndex = 5;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.ForeColor = Color.FromArgb(25, 38, 63);
            passwordLabel.Location = new Point(24, 166);
            passwordLabel.Text = "Password *";
            passwordLabel.Name = "passwordLabel";
            passwordLabel.TabIndex = 6;
            // 
            // passwordTextBox
            // 
            passwordTextBox.UseSystemPasswordChar = true;
            passwordTextBox.Location = new Point(190, 162);
            passwordTextBox.Size = new Size(300, 30);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.TabIndex = 7;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(146, 12, 52);
            cancelButton.Location = new Point(256, 216);
            cancelButton.Size = new Size(110, 36);
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 8;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(146, 12, 52);
            saveButton.Cursor = Cursors.Hand;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(380, 216);
            saveButton.Size = new Size(110, 36);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 9;
            saveButton.Click += saveButton_Click;
            // 
            // UserEditForm
            // 
            Controls.Add(usernameLabel);
            Controls.Add(usernameTextBox);
            Controls.Add(roleLabel);
            Controls.Add(roleComboBox);
            Controls.Add(patientLabel);
            Controls.Add(patientComboBox);
            Controls.Add(passwordLabel);
            Controls.Add(passwordTextBox);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 280);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add user";
            Name = "UserEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label usernameLabel;
        private TextBox usernameTextBox;
        private Label roleLabel;
        private ComboBox roleComboBox;
        private Label patientLabel;
        private ComboBox patientComboBox;
        private Label passwordLabel;
        private TextBox passwordTextBox;
        private Button cancelButton;
        private Button saveButton;
    }
}
