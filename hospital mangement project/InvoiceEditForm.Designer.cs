#nullable disable
namespace hospital_mangement_project
{
    partial class InvoiceEditForm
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
            patientLabel = new Label();
            patientComboBox = new ComboBox();
            descriptionLabel = new Label();
            descriptionTextBox = new TextBox();
            amountLabel = new Label();
            amountNumeric = new NumericUpDown();
            statusLabel = new Label();
            statusComboBox = new ComboBox();
            dateLabel = new Label();
            datePicker = new DateTimePicker();
            cancelButton = new Button();
            saveButton = new Button();
            ((System.ComponentModel.ISupportInitialize)amountNumeric).BeginInit();
            SuspendLayout();
            // 
            // patientLabel
            // 
            patientLabel.AutoSize = true;
            patientLabel.ForeColor = Color.FromArgb(25, 38, 63);
            patientLabel.Location = new Point(24, 28);
            patientLabel.Text = "Patient *";
            patientLabel.Name = "patientLabel";
            patientLabel.TabIndex = 0;
            // 
            // patientComboBox
            // 
            patientComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            patientComboBox.FormattingEnabled = true;
            patientComboBox.Location = new Point(190, 24);
            patientComboBox.Size = new Size(300, 31);
            patientComboBox.Name = "patientComboBox";
            patientComboBox.TabIndex = 1;
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.ForeColor = Color.FromArgb(25, 38, 63);
            descriptionLabel.Location = new Point(24, 74);
            descriptionLabel.Text = "Description *";
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.TabIndex = 2;
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(190, 70);
            descriptionTextBox.Size = new Size(300, 30);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.TabIndex = 3;
            // 
            // amountLabel
            // 
            amountLabel.AutoSize = true;
            amountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            amountLabel.Location = new Point(24, 120);
            amountLabel.Text = "Amount *";
            amountLabel.Name = "amountLabel";
            amountLabel.TabIndex = 4;
            // 
            // amountNumeric
            // 
            amountNumeric.DecimalPlaces = 2;
            amountNumeric.Location = new Point(190, 116);
            amountNumeric.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            amountNumeric.Size = new Size(300, 30);
            amountNumeric.ThousandsSeparator = true;
            amountNumeric.Name = "amountNumeric";
            amountNumeric.TabIndex = 5;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.ForeColor = Color.FromArgb(25, 38, 63);
            statusLabel.Location = new Point(24, 166);
            statusLabel.Text = "Status *";
            statusLabel.Name = "statusLabel";
            statusLabel.TabIndex = 6;
            // 
            // statusComboBox
            // 
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.FormattingEnabled = true;
            statusComboBox.Items.AddRange(new object[] { "Unpaid", "Partial", "Paid" });
            statusComboBox.Location = new Point(190, 162);
            statusComboBox.Size = new Size(300, 31);
            statusComboBox.Name = "statusComboBox";
            statusComboBox.TabIndex = 7;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.ForeColor = Color.FromArgb(25, 38, 63);
            dateLabel.Location = new Point(24, 212);
            dateLabel.Text = "Date *";
            dateLabel.Name = "dateLabel";
            dateLabel.TabIndex = 8;
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(190, 208);
            datePicker.Size = new Size(300, 30);
            datePicker.Name = "datePicker";
            datePicker.TabIndex = 9;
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
            // InvoiceEditForm
            // 
            Controls.Add(patientLabel);
            Controls.Add(patientComboBox);
            Controls.Add(descriptionLabel);
            Controls.Add(descriptionTextBox);
            Controls.Add(amountLabel);
            Controls.Add(amountNumeric);
            Controls.Add(statusLabel);
            Controls.Add(statusComboBox);
            Controls.Add(dateLabel);
            Controls.Add(datePicker);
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
            Text = "Add invoice";
            Name = "InvoiceEditForm";
            ((System.ComponentModel.ISupportInitialize)amountNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label patientLabel;
        private ComboBox patientComboBox;
        private Label descriptionLabel;
        private TextBox descriptionTextBox;
        private Label amountLabel;
        private NumericUpDown amountNumeric;
        private Label statusLabel;
        private ComboBox statusComboBox;
        private Label dateLabel;
        private DateTimePicker datePicker;
        private Button cancelButton;
        private Button saveButton;
    }
}
