#nullable disable
namespace hospital_mangement_project
{
    partial class RoomEditForm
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
            roomNumberLabel = new Label();
            roomNumberTextBox = new TextBox();
            roomTypeLabel = new Label();
            roomTypeComboBox = new ComboBox();
            bedsLabel = new Label();
            bedsNumeric = new NumericUpDown();
            occupiedLabel = new Label();
            occupiedNumeric = new NumericUpDown();
            statusLabel = new Label();
            statusComboBox = new ComboBox();
            cancelButton = new Button();
            saveButton = new Button();
            ((System.ComponentModel.ISupportInitialize)bedsNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)occupiedNumeric).BeginInit();
            SuspendLayout();
            // 
            // roomNumberLabel
            // 
            roomNumberLabel.AutoSize = true;
            roomNumberLabel.ForeColor = Color.FromArgb(25, 38, 63);
            roomNumberLabel.Location = new Point(24, 28);
            roomNumberLabel.Text = "Room number *";
            roomNumberLabel.Name = "roomNumberLabel";
            roomNumberLabel.TabIndex = 0;
            // 
            // roomNumberTextBox
            // 
            roomNumberTextBox.Location = new Point(190, 24);
            roomNumberTextBox.Size = new Size(300, 30);
            roomNumberTextBox.Name = "roomNumberTextBox";
            roomNumberTextBox.TabIndex = 1;
            // 
            // roomTypeLabel
            // 
            roomTypeLabel.AutoSize = true;
            roomTypeLabel.ForeColor = Color.FromArgb(25, 38, 63);
            roomTypeLabel.Location = new Point(24, 74);
            roomTypeLabel.Text = "Type *";
            roomTypeLabel.Name = "roomTypeLabel";
            roomTypeLabel.TabIndex = 2;
            // 
            // roomTypeComboBox
            // 
            roomTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            roomTypeComboBox.FormattingEnabled = true;
            roomTypeComboBox.Items.AddRange(new object[] { "General ward", "Private", "ICU", "Emergency", "Operating theatre" });
            roomTypeComboBox.Location = new Point(190, 70);
            roomTypeComboBox.Size = new Size(300, 31);
            roomTypeComboBox.Name = "roomTypeComboBox";
            roomTypeComboBox.TabIndex = 3;
            // 
            // bedsLabel
            // 
            bedsLabel.AutoSize = true;
            bedsLabel.ForeColor = Color.FromArgb(25, 38, 63);
            bedsLabel.Location = new Point(24, 120);
            bedsLabel.Text = "Beds *";
            bedsLabel.Name = "bedsLabel";
            bedsLabel.TabIndex = 4;
            // 
            // bedsNumeric
            // 
            bedsNumeric.Location = new Point(190, 116);
            bedsNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            bedsNumeric.Size = new Size(300, 30);
            bedsNumeric.Name = "bedsNumeric";
            bedsNumeric.TabIndex = 5;
            // 
            // occupiedLabel
            // 
            occupiedLabel.AutoSize = true;
            occupiedLabel.ForeColor = Color.FromArgb(25, 38, 63);
            occupiedLabel.Location = new Point(24, 166);
            occupiedLabel.Text = "Occupied beds *";
            occupiedLabel.Name = "occupiedLabel";
            occupiedLabel.TabIndex = 6;
            // 
            // occupiedNumeric
            // 
            occupiedNumeric.Location = new Point(190, 162);
            occupiedNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            occupiedNumeric.Size = new Size(300, 30);
            occupiedNumeric.Name = "occupiedNumeric";
            occupiedNumeric.TabIndex = 7;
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
            statusComboBox.Items.AddRange(new object[] { "Available", "Full", "Maintenance" });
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
            // RoomEditForm
            // 
            Controls.Add(roomNumberLabel);
            Controls.Add(roomNumberTextBox);
            Controls.Add(roomTypeLabel);
            Controls.Add(roomTypeComboBox);
            Controls.Add(bedsLabel);
            Controls.Add(bedsNumeric);
            Controls.Add(occupiedLabel);
            Controls.Add(occupiedNumeric);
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
            Text = "Add room";
            Name = "RoomEditForm";
            ((System.ComponentModel.ISupportInitialize)bedsNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)occupiedNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label roomNumberLabel;
        private TextBox roomNumberTextBox;
        private Label roomTypeLabel;
        private ComboBox roomTypeComboBox;
        private Label bedsLabel;
        private NumericUpDown bedsNumeric;
        private Label occupiedLabel;
        private NumericUpDown occupiedNumeric;
        private Label statusLabel;
        private ComboBox statusComboBox;
        private Button cancelButton;
        private Button saveButton;
    }
}
