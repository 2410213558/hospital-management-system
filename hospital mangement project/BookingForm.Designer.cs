#nullable disable
namespace hospital_mangement_project
{
    partial class BookingForm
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
            doctorLabel = new Label();
            doctorComboBox = new ComboBox();
            dateLabel = new Label();
            datePicker = new DateTimePicker();
            timeLabel = new Label();
            timePicker = new DateTimePicker();
            cancelButton = new Button();
            saveButton = new Button();
            SuspendLayout();
            // 
            // doctorLabel
            // 
            doctorLabel.AutoSize = true;
            doctorLabel.ForeColor = Color.FromArgb(25, 38, 63);
            doctorLabel.Location = new Point(24, 28);
            doctorLabel.Text = "Doctor *";
            doctorLabel.Name = "doctorLabel";
            doctorLabel.TabIndex = 0;
            // 
            // doctorComboBox
            // 
            doctorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            doctorComboBox.FormattingEnabled = true;
            doctorComboBox.Location = new Point(190, 24);
            doctorComboBox.Size = new Size(300, 31);
            doctorComboBox.Name = "doctorComboBox";
            doctorComboBox.TabIndex = 1;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.ForeColor = Color.FromArgb(25, 38, 63);
            dateLabel.Location = new Point(24, 74);
            dateLabel.Text = "Date *";
            dateLabel.Name = "dateLabel";
            dateLabel.TabIndex = 2;
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(190, 70);
            datePicker.Size = new Size(300, 30);
            datePicker.Name = "datePicker";
            datePicker.TabIndex = 3;
            // 
            // timeLabel
            // 
            timeLabel.AutoSize = true;
            timeLabel.ForeColor = Color.FromArgb(25, 38, 63);
            timeLabel.Location = new Point(24, 120);
            timeLabel.Text = "Time *";
            timeLabel.Name = "timeLabel";
            timeLabel.TabIndex = 4;
            // 
            // timePicker
            // 
            timePicker.CustomFormat = "HH:mm";
            timePicker.Format = DateTimePickerFormat.Custom;
            timePicker.Location = new Point(190, 116);
            timePicker.ShowUpDown = true;
            timePicker.Size = new Size(300, 30);
            timePicker.Name = "timePicker";
            timePicker.TabIndex = 5;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(146, 12, 52);
            cancelButton.Location = new Point(256, 170);
            cancelButton.Size = new Size(110, 36);
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 6;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(146, 12, 52);
            saveButton.Cursor = Cursors.Hand;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(380, 170);
            saveButton.Size = new Size(110, 36);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 7;
            saveButton.Click += saveButton_Click;
            // 
            // BookingForm
            // 
            Controls.Add(doctorLabel);
            Controls.Add(doctorComboBox);
            Controls.Add(dateLabel);
            Controls.Add(datePicker);
            Controls.Add(timeLabel);
            Controls.Add(timePicker);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 234);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Book appointment";
            Name = "BookingForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label doctorLabel;
        private ComboBox doctorComboBox;
        private Label dateLabel;
        private DateTimePicker datePicker;
        private Label timeLabel;
        private DateTimePicker timePicker;
        private Button cancelButton;
        private Button saveButton;
    }
}
