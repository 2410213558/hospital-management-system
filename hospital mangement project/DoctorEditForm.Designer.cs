#nullable disable
namespace hospital_mangement_project
{
    partial class DoctorEditForm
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
            nameLabel = new Label();
            nameTextBox = new TextBox();
            specialtyLabel = new Label();
            specialtyComboBox = new ComboBox();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            emailLabel = new Label();
            emailTextBox = new TextBox();
            statusLabel = new Label();
            statusComboBox = new ComboBox();
            cancelButton = new Button();
            saveButton = new Button();
            SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.ForeColor = Color.FromArgb(25, 38, 63);
            nameLabel.Location = new Point(24, 28);
            nameLabel.Text = "Full name *";
            nameLabel.Name = "nameLabel";
            nameLabel.TabIndex = 0;
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(190, 24);
            nameTextBox.Size = new Size(300, 30);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.TabIndex = 1;
            // 
            // specialtyLabel
            // 
            specialtyLabel.AutoSize = true;
            specialtyLabel.ForeColor = Color.FromArgb(25, 38, 63);
            specialtyLabel.Location = new Point(24, 74);
            specialtyLabel.Text = "Specialty *";
            specialtyLabel.Name = "specialtyLabel";
            specialtyLabel.TabIndex = 2;
            // 
            // specialtyComboBox
            // 
            specialtyComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            specialtyComboBox.FormattingEnabled = true;
            specialtyComboBox.Items.AddRange(new object[] { "General Medicine", "Cardiology", "Pediatrics", "Neurology", "Orthopedics", "Dermatology", "Gynecology", "Surgery", "Radiology", "Psychiatry" });
            specialtyComboBox.Location = new Point(190, 70);
            specialtyComboBox.Size = new Size(300, 31);
            specialtyComboBox.Name = "specialtyComboBox";
            specialtyComboBox.TabIndex = 3;
            // 
            // phoneLabel
            // 
            phoneLabel.AutoSize = true;
            phoneLabel.ForeColor = Color.FromArgb(25, 38, 63);
            phoneLabel.Location = new Point(24, 120);
            phoneLabel.Text = "Phone *";
            phoneLabel.Name = "phoneLabel";
            phoneLabel.TabIndex = 4;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Location = new Point(190, 116);
            phoneTextBox.Size = new Size(300, 30);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.TabIndex = 5;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.ForeColor = Color.FromArgb(25, 38, 63);
            emailLabel.Location = new Point(24, 166);
            emailLabel.Text = "Email *";
            emailLabel.Name = "emailLabel";
            emailLabel.TabIndex = 6;
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(190, 162);
            emailTextBox.Size = new Size(300, 30);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.TabIndex = 7;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.ForeColor = Color.FromArgb(25, 38, 63);
            statusLabel.Location = new Point(24, 212);
            statusLabel.Text = "Status *";
            statusLabel.Name = "statusLabel";
            statusLabel.TabIndex = 8;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Items.AddRange(new object[] { "Available", "On leave", "Off duty" });
            statusComboBox.Location = new Point(190, 208);
            statusComboBox.Size = new Size(300, 31);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.TabIndex = 9;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(146, 12, 52);
            cancelButton.Location = new Point(256, 262);
            cancelButton.Size = new Size(110, 36);
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 10;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(146, 12, 52);
            saveButton.Cursor = Cursors.Hand;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(380, 262);
            saveButton.Size = new Size(110, 36);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 11;
            saveButton.Click += saveButton_Click;
            // 
            // DoctorEditForm
            // 
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(specialtyLabel);
            Controls.Add(specialtyComboBox);
            Controls.Add(phoneLabel);
            Controls.Add(phoneTextBox);
            Controls.Add(emailLabel);
            Controls.Add(emailTextBox);
            Controls.Add(statusLabel);
            Controls.Add(statusComboBox);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 326);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add doctor";
            Name = "DoctorEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameTextBox;
        private Label specialtyLabel;
        private ComboBox specialtyComboBox;
        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Label emailLabel;
        private TextBox emailTextBox;
        private Label statusLabel;
        private ComboBox statusComboBox;
        private Button cancelButton;
        private Button saveButton;
    }
}
