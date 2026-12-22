#nullable disable
namespace hospital_mangement_project
{
    partial class PortalProfilePage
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
            editContactButton = new Button();
            spacerPanel = new Panel();
            profileLabel = new Label();
            spacerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // editContactButton
            // 
            editContactButton.BackColor = Color.FromArgb(146, 12, 52);
            editContactButton.Cursor = Cursors.Hand;
            editContactButton.Dock = DockStyle.Top;
            editContactButton.FlatAppearance.BorderSize = 0;
            editContactButton.FlatStyle = FlatStyle.Flat;
            editContactButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            editContactButton.ForeColor = Color.White;
            editContactButton.Size = new Size(900, 42);
            editContactButton.Text = "Edit contact details";
            editContactButton.UseVisualStyleBackColor = false;
            editContactButton.Name = "editContactButton";
            editContactButton.TabIndex = 0;
            editContactButton.Click += editContactButton_Click;
            // 
            // spacerPanel
            // 
            spacerPanel.Dock = DockStyle.Top;
            spacerPanel.Size = new Size(900, 12);
            spacerPanel.Name = "spacerPanel";
            spacerPanel.TabIndex = 1;
            // 
            // profileLabel
            // 
            profileLabel.Dock = DockStyle.Top;
            profileLabel.Font = new Font("Segoe UI", 12F);
            profileLabel.ForeColor = Color.FromArgb(25, 38, 63);
            profileLabel.Size = new Size(900, 320);
            profileLabel.Text = "Patient ID:\nName:";
            profileLabel.BackColor = Color.White;
            profileLabel.Padding = new Padding(24, 24, 24, 24);
            profileLabel.Name = "profileLabel";
            profileLabel.TabIndex = 2;
            // 
            // PortalProfilePage
            // 
            Controls.Add(editContactButton);
            Controls.Add(spacerPanel);
            Controls.Add(profileLabel);
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(900, 500);
            Name = "PortalProfilePage";
            spacerPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button editContactButton;
        private Panel spacerPanel;
        private Label profileLabel;
    }
}
