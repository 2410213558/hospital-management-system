#nullable disable
namespace hospital_mangement_project
{
    partial class PatientEditForm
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
            genderLabel = new Label();
            genderComboBox = new ComboBox();
            dateOfBirthLabel = new Label();
            dateOfBirthPicker = new DateTimePicker();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            bloodGroupLabel = new Label();
            bloodGroupComboBox = new ComboBox();
            addressLabel = new Label();
            addressTextBox = new TextBox();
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
            // genderLabel
            // 
            genderLabel.AutoSize = true;
            genderLabel.ForeColor = Color.FromArgb(25, 38, 63);
            genderLabel.Location = new Point(24, 74);
            genderLabel.Text = "Gender *";
            genderLabel.Name = "genderLabel";
            genderLabel.TabIndex = 2;
            // 
            // genderComboBox
            // 
            genderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genderComboBox.FormattingEnabled = true;
            genderComboBox.Items.AddRange(new object[] { "Female", "Male", "Other" });
            genderComboBox.Location = new Point(190, 70);
            genderComboBox.Size = new Size(300, 31);
            genderComboBox.Name = "genderComboBox";
            genderComboBox.TabIndex = 3;
            // 
            // dateOfBirthLabel
            // 
            dateOfBirthLabel.AutoSize = true;
            dateOfBirthLabel.ForeColor = Color.FromArgb(25, 38, 63);
            dateOfBirthLabel.Location = new Point(24, 120);
            dateOfBirthLabel.Text = "Date of birth *";
            dateOfBirthLabel.Name = "dateOfBirthLabel";
            dateOfBirthLabel.TabIndex = 4;
            // 
            // dateOfBirthPicker
            // 
            dateOfBirthPicker.Format = DateTimePickerFormat.Short;
            dateOfBirthPicker.Location = new Point(190, 116);
            dateOfBirthPicker.Size = new Size(300, 30);
            dateOfBirthPicker.Name = "dateOfBirthPicker";
            dateOfBirthPicker.TabIndex = 5;
            // 
            // phoneLabel
            // 
            phoneLabel.AutoSize = true;
            phoneLabel.ForeColor = Color.FromArgb(25, 38, 63);
            phoneLabel.Location = new Point(24, 166);
            phoneLabel.Text = "Phone *";
            phoneLabel.Name = "phoneLabel";
            phoneLabel.TabIndex = 6;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Location = new Point(190, 162);
            phoneTextBox.Size = new Size(300, 30);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.TabIndex = 7;
            // 
            // bloodGroupLabel
            // 
            bloodGroupLabel.AutoSize = true;
            bloodGroupLabel.ForeColor = Color.FromArgb(25, 38, 63);
            bloodGroupLabel.Location = new Point(24, 212);
            bloodGroupLabel.Text = "Blood group";
            bloodGroupLabel.Name = "bloodGroupLabel";
            bloodGroupLabel.TabIndex = 8;
            // 
            // bloodGroupComboBox
            // 
            bloodGroupComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            bloodGroupComboBox.FormattingEnabled = true;
            bloodGroupComboBox.Items.AddRange(new object[] { "Unknown", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            bloodGroupComboBox.Location = new Point(190, 208);
            bloodGroupComboBox.Size = new Size(300, 31);
            bloodGroupComboBox.Name = "bloodGroupComboBox";
            bloodGroupComboBox.TabIndex = 9;
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.ForeColor = Color.FromArgb(25, 38, 63);
            addressLabel.Location = new Point(24, 258);
            addressLabel.Text = "Address";
            addressLabel.Name = "addressLabel";
            addressLabel.TabIndex = 10;
            // 
            // addressTextBox
            // 
            addressTextBox.Location = new Point(190, 254);
            addressTextBox.Multiline = true;
            addressTextBox.ScrollBars = ScrollBars.Vertical;
            addressTextBox.Size = new Size(300, 74);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.TabIndex = 11;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(146, 12, 52);
            cancelButton.Location = new Point(256, 352);
            cancelButton.Size = new Size(110, 36);
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 12;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(146, 12, 52);
            saveButton.Cursor = Cursors.Hand;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(380, 352);
            saveButton.Size = new Size(110, 36);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 13;
            saveButton.Click += saveButton_Click;
            // 
            // PatientEditForm
            // 
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(genderLabel);
            Controls.Add(genderComboBox);
            Controls.Add(dateOfBirthLabel);
            Controls.Add(dateOfBirthPicker);
            Controls.Add(phoneLabel);
            Controls.Add(phoneTextBox);
            Controls.Add(bloodGroupLabel);
            Controls.Add(bloodGroupComboBox);
            Controls.Add(addressLabel);
            Controls.Add(addressTextBox);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 416);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add patient";
            Name = "PatientEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameTextBox;
        private Label genderLabel;
        private ComboBox genderComboBox;
        private Label dateOfBirthLabel;
        private DateTimePicker dateOfBirthPicker;
        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Label bloodGroupLabel;
        private ComboBox bloodGroupComboBox;
        private Label addressLabel;
        private TextBox addressTextBox;
        private Button cancelButton;
        private Button saveButton;
    }
}
