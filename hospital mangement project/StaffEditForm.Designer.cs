#nullable disable
namespace hospital_mangement_project
{
    partial class StaffEditForm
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
            roleLabel = new Label();
            roleComboBox = new ComboBox();
            departmentLabel = new Label();
            departmentTextBox = new TextBox();
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            shiftLabel = new Label();
            shiftComboBox = new ComboBox();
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
            roleComboBox.Items.AddRange(new object[] { "Nurse", "Receptionist", "Pharmacist", "Lab technician", "Cleaner", "Security", "Other" });
            roleComboBox.Location = new Point(190, 70);
            roleComboBox.Size = new Size(300, 31);
            roleComboBox.Name = "roleComboBox";
            roleComboBox.TabIndex = 3;
            // 
            // departmentLabel
            // 
            departmentLabel.AutoSize = true;
            departmentLabel.ForeColor = Color.FromArgb(25, 38, 63);
            departmentLabel.Location = new Point(24, 120);
            departmentLabel.Text = "Department *";
            departmentLabel.Name = "departmentLabel";
            departmentLabel.TabIndex = 4;
            // 
            // departmentTextBox
            // 
            departmentTextBox.Location = new Point(190, 116);
            departmentTextBox.Size = new Size(300, 30);
            departmentTextBox.Name = "departmentTextBox";
            departmentTextBox.TabIndex = 5;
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
            // shiftLabel
            // 
            shiftLabel.AutoSize = true;
            shiftLabel.ForeColor = Color.FromArgb(25, 38, 63);
            shiftLabel.Location = new Point(24, 212);
            shiftLabel.Text = "Shift *";
            shiftLabel.Name = "shiftLabel";
            shiftLabel.TabIndex = 8;
            // 
            // shiftComboBox
            // 
            shiftComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            shiftComboBox.FormattingEnabled = true;
            shiftComboBox.Items.AddRange(new object[] { "Morning", "Evening", "Night" });
            shiftComboBox.Location = new Point(190, 208);
            shiftComboBox.Size = new Size(300, 31);
            shiftComboBox.Name = "shiftComboBox";
            shiftComboBox.TabIndex = 9;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.ForeColor = Color.FromArgb(25, 38, 63);
            statusLabel.Location = new Point(24, 258);
            statusLabel.Text = "Status *";
            statusLabel.Name = "statusLabel";
            statusLabel.TabIndex = 10;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Items.AddRange(new object[] { "Active", "On leave", "Inactive" });
            statusComboBox.Location = new Point(190, 254);
            statusComboBox.Size = new Size(300, 31);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.TabIndex = 11;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(146, 12, 52);
            cancelButton.Location = new Point(256, 308);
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
            saveButton.Location = new Point(380, 308);
            saveButton.Size = new Size(110, 36);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 13;
            saveButton.Click += saveButton_Click;
            // 
            // StaffEditForm
            // 
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(roleLabel);
            Controls.Add(roleComboBox);
            Controls.Add(departmentLabel);
            Controls.Add(departmentTextBox);
            Controls.Add(phoneLabel);
            Controls.Add(phoneTextBox);
            Controls.Add(shiftLabel);
            Controls.Add(shiftComboBox);
            Controls.Add(statusLabel);
            Controls.Add(statusComboBox);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 372);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add staff member";
            Name = "StaffEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameTextBox;
        private Label roleLabel;
        private ComboBox roleComboBox;
        private Label departmentLabel;
        private TextBox departmentTextBox;
        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Label shiftLabel;
        private ComboBox shiftComboBox;
        private Label statusLabel;
        private ComboBox statusComboBox;
        private Button cancelButton;
        private Button saveButton;
    }
}
