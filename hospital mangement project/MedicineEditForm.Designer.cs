#nullable disable
namespace hospital_mangement_project
{
    partial class MedicineEditForm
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
            categoryLabel = new Label();
            categoryTextBox = new TextBox();
            stockLabel = new Label();
            stockNumeric = new NumericUpDown();
            unitPriceLabel = new Label();
            unitPriceNumeric = new NumericUpDown();
            expiryLabel = new Label();
            expiryPicker = new DateTimePicker();
            cancelButton = new Button();
            saveButton = new Button();
            ((System.ComponentModel.ISupportInitialize)stockNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitPriceNumeric).BeginInit();
            SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.ForeColor = Color.FromArgb(25, 38, 63);
            nameLabel.Location = new Point(24, 28);
            nameLabel.Text = "Medicine *";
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
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.ForeColor = Color.FromArgb(25, 38, 63);
            categoryLabel.Location = new Point(24, 74);
            categoryLabel.Text = "Category *";
            categoryLabel.Name = "categoryLabel";
            categoryLabel.TabIndex = 2;
            // 
            // categoryTextBox
            // 
            categoryTextBox.Location = new Point(190, 70);
            categoryTextBox.Size = new Size(300, 30);
            categoryTextBox.Name = "categoryTextBox";
            categoryTextBox.TabIndex = 3;
            // 
            // stockLabel
            // 
            stockLabel.AutoSize = true;
            stockLabel.ForeColor = Color.FromArgb(25, 38, 63);
            stockLabel.Location = new Point(24, 120);
            stockLabel.Text = "Stock *";
            stockLabel.Name = "stockLabel";
            stockLabel.TabIndex = 4;
            // 
            // stockNumeric
            // 
            stockNumeric.Location = new Point(190, 116);
            stockNumeric.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            stockNumeric.Size = new Size(300, 30);
            stockNumeric.Name = "stockNumeric";
            stockNumeric.TabIndex = 5;
            // 
            // unitPriceLabel
            // 
            unitPriceLabel.AutoSize = true;
            unitPriceLabel.ForeColor = Color.FromArgb(25, 38, 63);
            unitPriceLabel.Location = new Point(24, 166);
            unitPriceLabel.Text = "Unit price *";
            unitPriceLabel.Name = "unitPriceLabel";
            unitPriceLabel.TabIndex = 6;
            // 
            // unitPriceNumeric
            // 
            unitPriceNumeric.DecimalPlaces = 2;
            unitPriceNumeric.Location = new Point(190, 162);
            unitPriceNumeric.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            unitPriceNumeric.Size = new Size(300, 30);
            unitPriceNumeric.ThousandsSeparator = true;
            unitPriceNumeric.Name = "unitPriceNumeric";
            unitPriceNumeric.TabIndex = 7;
            // 
            // expiryLabel
            // 
            expiryLabel.AutoSize = true;
            expiryLabel.ForeColor = Color.FromArgb(25, 38, 63);
            expiryLabel.Location = new Point(24, 212);
            expiryLabel.Text = "Expiry date *";
            expiryLabel.Name = "expiryLabel";
            expiryLabel.TabIndex = 8;
            // 
            // expiryPicker
            // 
            expiryPicker.Format = DateTimePickerFormat.Short;
            expiryPicker.Location = new Point(190, 208);
            expiryPicker.Size = new Size(300, 30);
            expiryPicker.Name = "expiryPicker";
            expiryPicker.TabIndex = 9;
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
            // MedicineEditForm
            // 
            Controls.Add(nameLabel);
            Controls.Add(nameTextBox);
            Controls.Add(categoryLabel);
            Controls.Add(categoryTextBox);
            Controls.Add(stockLabel);
            Controls.Add(stockNumeric);
            Controls.Add(unitPriceLabel);
            Controls.Add(unitPriceNumeric);
            Controls.Add(expiryLabel);
            Controls.Add(expiryPicker);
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
            Text = "Add medicine";
            Name = "MedicineEditForm";
            ((System.ComponentModel.ISupportInitialize)stockNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitPriceNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        private TextBox nameTextBox;
        private Label categoryLabel;
        private TextBox categoryTextBox;
        private Label stockLabel;
        private NumericUpDown stockNumeric;
        private Label unitPriceLabel;
        private NumericUpDown unitPriceNumeric;
        private Label expiryLabel;
        private DateTimePicker expiryPicker;
        private Button cancelButton;
        private Button saveButton;
    }
}
