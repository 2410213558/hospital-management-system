#nullable disable
namespace hospital_mangement_project
{
    partial class ContactForm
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
            phoneLabel = new Label();
            phoneTextBox = new TextBox();
            addressLabel = new Label();
            addressTextBox = new TextBox();
            cancelButton = new Button();
            saveButton = new Button();
            SuspendLayout();
            // 
            // phoneLabel
            // 
            phoneLabel.AutoSize = true;
            phoneLabel.ForeColor = Color.FromArgb(25, 38, 63);
            phoneLabel.Location = new Point(24, 28);
            phoneLabel.Text = "Phone *";
            phoneLabel.Name = "phoneLabel";
            phoneLabel.TabIndex = 0;
            // 
            // phoneTextBox
            // 
            phoneTextBox.Location = new Point(190, 24);
            phoneTextBox.Size = new Size(300, 30);
            phoneTextBox.Name = "phoneTextBox";
            phoneTextBox.TabIndex = 1;
            // 
            // addressLabel
            // 
            addressLabel.AutoSize = true;
            addressLabel.ForeColor = Color.FromArgb(25, 38, 63);
            addressLabel.Location = new Point(24, 74);
            addressLabel.Text = "Address";
            addressLabel.Name = "addressLabel";
            addressLabel.TabIndex = 2;
            // 
            // addressTextBox
            // 
            addressTextBox.Location = new Point(190, 70);
            addressTextBox.Multiline = true;
            addressTextBox.ScrollBars = ScrollBars.Vertical;
            addressTextBox.Size = new Size(300, 74);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.TabIndex = 3;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.ForeColor = Color.FromArgb(146, 12, 52);
            cancelButton.Location = new Point(256, 168);
            cancelButton.Size = new Size(110, 36);
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 4;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(146, 12, 52);
            saveButton.Cursor = Cursors.Hand;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(380, 168);
            saveButton.Size = new Size(110, 36);
            saveButton.Text = "Save";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Name = "saveButton";
            saveButton.TabIndex = 5;
            saveButton.Click += saveButton_Click;
            // 
            // ContactForm
            // 
            Controls.Add(phoneLabel);
            Controls.Add(phoneTextBox);
            Controls.Add(addressLabel);
            Controls.Add(addressTextBox);
            Controls.Add(cancelButton);
            Controls.Add(saveButton);
            AcceptButton = saveButton;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = cancelButton;
            ClientSize = new Size(520, 232);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Edit contact details";
            Name = "ContactForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label phoneLabel;
        private TextBox phoneTextBox;
        private Label addressLabel;
        private TextBox addressTextBox;
        private Button cancelButton;
        private Button saveButton;
    }
}
