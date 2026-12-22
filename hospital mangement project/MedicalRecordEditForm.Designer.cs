#nullable disable
namespace hospital_mangement_project
{
    partial class MedicalRecordEditForm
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
            diagnosisLabel = new Label();
            diagnosisTextBox = new TextBox();
            treatmentLabel = new Label();
            treatmentTextBox = new TextBox();
            notesLabel = new Label();
            notesTextBox = new TextBox();
            dateLabel = new Label();
            datePicker = new DateTimePicker();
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
            // diagnosisLabel
            // 
            diagnosisLabel.AutoSize = true;
            diagnosisLabel.ForeColor = Color.FromArgb(25, 38, 63);
            diagnosisLabel.Location = new Point(24, 74);
            diagnosisLabel.Text = "Diagnosis *";
            diagnosisLabel.Name = "diagnosisLabel";
            diagnosisLabel.TabIndex = 2;
            // 
            // diagnosisTextBox
            // 
            diagnosisTextBox.Location = new Point(190, 70);
            diagnosisTextBox.Size = new Size(300, 30);
            diagnosisTextBox.Name = "diagnosisTextBox";
            diagnosisTextBox.TabIndex = 3;
            // 
            // treatmentLabel
            // 
            treatmentLabel.AutoSize = true;
            treatmentLabel.ForeColor = Color.FromArgb(25, 38, 63);
            treatmentLabel.Location = new Point(24, 120);
            treatmentLabel.Text = "Treatment *";
            treatmentLabel.Name = "treatmentLabel";
            treatmentLabel.TabIndex = 4;
            // 
            // treatmentTextBox
            // 
            treatmentTextBox.Location = new Point(190, 116);
            treatmentTextBox.Multiline = true;
            treatmentTextBox.ScrollBars = ScrollBars.Vertical;
            treatmentTextBox.Size = new Size(300, 74);
            treatmentTextBox.Name = "treatmentTextBox";
            treatmentTextBox.TabIndex = 5;
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.ForeColor = Color.FromArgb(25, 38, 63);
            notesLabel.Location = new Point(24, 210);
            notesLabel.Text = "Notes";
            notesLabel.Name = "notesLabel";
            notesLabel.TabIndex = 6;
            // 
            // notesTextBox
            // 
            notesTextBox.Location = new Point(190, 206);
            notesTextBox.Multiline = true;
            notesTextBox.ScrollBars = ScrollBars.Vertical;
            notesTextBox.Size = new Size(300, 74);
            notesTextBox.Name = "notesTextBox";
            notesTextBox.TabIndex = 7;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.ForeColor = Color.FromArgb(25, 38, 63);
            dateLabel.Location = new Point(24, 300);
            dateLabel.Text = "Date *";
            dateLabel.Name = "dateLabel";
            dateLabel.TabIndex = 8;
            // 
            // datePicker
            // 
            datePicker.Format = DateTimePickerFormat.Short;
            datePicker.Location = new Point(190, 296);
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
            cancelButton.Location = new Point(256, 350);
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
            saveButton.Location = new Point(380, 350);
            saveButton.Size = new Size(110, 36);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 11;
            saveButton.Click += saveButton_Click;
            // 
            // MedicalRecordEditForm
            // 
            Controls.Add(patientLabel);
            Controls.Add(patientComboBox);
            Controls.Add(diagnosisLabel);
            Controls.Add(diagnosisTextBox);
            Controls.Add(treatmentLabel);
            Controls.Add(treatmentTextBox);
            Controls.Add(notesLabel);
            Controls.Add(notesTextBox);
            Controls.Add(dateLabel);
            Controls.Add(datePicker);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 414);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add medical record";
            Name = "MedicalRecordEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label patientLabel;
        private ComboBox patientComboBox;
        private Label diagnosisLabel;
        private TextBox diagnosisTextBox;
        private Label treatmentLabel;
        private TextBox treatmentTextBox;
        private Label notesLabel;
        private TextBox notesTextBox;
        private Label dateLabel;
        private DateTimePicker datePicker;
        private Button cancelButton;
        private Button saveButton;
    }
}
