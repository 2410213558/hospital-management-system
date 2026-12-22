#nullable disable
namespace hospital_mangement_project
{
    partial class AppointmentEditForm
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
            doctorLabel = new Label();
            doctorComboBox = new ComboBox();
            dateLabel = new Label();
            datePicker = new DateTimePicker();
            timeLabel = new Label();
            timePicker = new DateTimePicker();
            statusLabel = new Label();
            statusComboBox = new ComboBox();
            cancelButton = new Button();
            saveButton = new Button();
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
            // doctorLabel
            // 
            doctorLabel.AutoSize = true;
            doctorLabel.ForeColor = Color.FromArgb(25, 38, 63);
            doctorLabel.Location = new Point(24, 74);
            doctorLabel.Text = "Doctor *";
            doctorLabel.Name = "doctorLabel";
            doctorLabel.TabIndex = 2;
            // 
            // doctorComboBox
            // 
            doctorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            doctorComboBox.FormattingEnabled = true;
            doctorComboBox.Location = new Point(190, 70);
            doctorComboBox.Size = new Size(300, 31);
            doctorComboBox.Name = "doctorComboBox";
            doctorComboBox.TabIndex = 3;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.ForeColor = Color.FromArgb(25, 38, 63);
            dateLabel.Location = new Point(24, 120);
            dateLabel.Text = "Date *";
            dateLabel.Name = "dateLabel";
            dateLabel.TabIndex = 4;
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(190, 116);
            datePicker.Size = new Size(300, 30);
            datePicker.Name = "datePicker";
            datePicker.TabIndex = 5;
            // 
            // timeLabel
            // 
            timeLabel.AutoSize = true;
            timeLabel.ForeColor = Color.FromArgb(25, 38, 63);
            timeLabel.Location = new Point(24, 166);
            timeLabel.Text = "Time *";
            timeLabel.Name = "timeLabel";
            timeLabel.TabIndex = 6;
            // 
            // timePicker
            // 
            timePicker.CustomFormat = "HH:mm";
            timePicker.Format = DateTimePickerFormat.Custom;
            timePicker.Location = new Point(190, 162);
            timePicker.ShowUpDown = true;
            timePicker.Size = new Size(300, 30);
            timePicker.Name = "timePicker";
            timePicker.TabIndex = 7;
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
            statusComboBox.Items.AddRange(new object[] { "Scheduled", "Confirmed", "Pending", "Completed", "Cancelled" });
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
            // AppointmentEditForm
            // 
            Controls.Add(patientLabel);
            Controls.Add(patientComboBox);
            Controls.Add(doctorLabel);
            Controls.Add(doctorComboBox);
            Controls.Add(dateLabel);
            Controls.Add(datePicker);
            Controls.Add(timeLabel);
            Controls.Add(timePicker);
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
            Text = "Add appointment";
            Name = "AppointmentEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label patientLabel;
        private ComboBox patientComboBox;
        private Label doctorLabel;
        private ComboBox doctorComboBox;
        private Label dateLabel;
        private DateTimePicker datePicker;
        private Label timeLabel;
        private DateTimePicker timePicker;
        private Label statusLabel;
        private ComboBox statusComboBox;
        private Button cancelButton;
        private Button saveButton;
    }
}
