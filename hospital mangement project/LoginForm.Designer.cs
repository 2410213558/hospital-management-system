namespace hospital_mangement_project
{
    partial class LoginForm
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
        private Panel loginCard;
        private Label brand;
        private Label heading;
        private Label subheading;
        private Label loginTitle;
        private Label loginHint;
        private Label usernameLabel;
        private Label passwordLabel;
        private Label demoLabel;
        private TextBox usernameBox;
        private TextBox passwordBox;
        private Button loginButton;
        private Label statusLabel;

        private void InitializeComponent()
        {
            loginCard = new Panel();
            loginTitle = new Label();
            loginHint = new Label();
            usernameLabel = new Label();
            usernameBox = new TextBox();
            passwordLabel = new Label();
            passwordBox = new TextBox();
            loginButton = new Button();
            statusLabel = new Label();
            brand = new Label();
            heading = new Label();
            subheading = new Label();
            demoLabel = new Label();
            loginCard.SuspendLayout();
            SuspendLayout();
            // 
            // loginCard
            // 
            loginCard.Anchor = AnchorStyles.None;
            loginCard.BackColor = Color.White;
            loginCard.BorderStyle = BorderStyle.FixedSingle;
            loginCard.Controls.Add(loginTitle);
            loginCard.Controls.Add(loginHint);
            loginCard.Controls.Add(usernameLabel);
            loginCard.Controls.Add(usernameBox);
            loginCard.Controls.Add(passwordLabel);
            loginCard.Controls.Add(passwordBox);
            loginCard.Controls.Add(loginButton);
            loginCard.Controls.Add(statusLabel);
            loginCard.Location = new Point(265, 160);
            loginCard.Name = "loginCard";
            loginCard.Size = new Size(470, 390);
            loginCard.TabIndex = 3;
            loginCard.Paint += loginCard_Paint;
            // 
            // loginTitle
            // 
            loginTitle.AutoSize = true;
            loginTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            loginTitle.ForeColor = Color.FromArgb(25, 38, 63);
            loginTitle.Location = new Point(38, 28);
            loginTitle.Name = "loginTitle";
            loginTitle.Size = new Size(281, 51);
            loginTitle.TabIndex = 0;
            loginTitle.Text = "Welcome back";
            // 
            // loginHint
            // 
            loginHint.AutoSize = true;
            loginHint.ForeColor = Color.FromArgb(111, 121, 139);
            loginHint.Location = new Point(40, 67);
            loginHint.Name = "loginHint";
            loginHint.Size = new Size(337, 28);
            loginHint.TabIndex = 1;
            loginHint.Text = "Sign in to continue to the dashboard.";
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            usernameLabel.ForeColor = Color.FromArgb(25, 38, 63);
            usernameLabel.Location = new Point(40, 119);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(101, 25);
            usernameLabel.TabIndex = 2;
            usernameLabel.Text = "Username";
            // 
            // usernameBox
            // 
            usernameBox.AccessibleName = "Username";
            usernameBox.Font = new Font("Segoe UI", 11F);
            usernameBox.Location = new Point(40, 144);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(386, 37);
            usernameBox.TabIndex = 3;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            passwordLabel.ForeColor = Color.FromArgb(25, 38, 63);
            passwordLabel.Location = new Point(40, 191);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(97, 25);
            passwordLabel.TabIndex = 4;
            passwordLabel.Text = "Password";
            // 
            // passwordBox
            // 
            passwordBox.AccessibleName = "Password";
            passwordBox.Font = new Font("Segoe UI", 11F);
            passwordBox.Location = new Point(40, 216);
            passwordBox.Name = "passwordBox";
            passwordBox.Size = new Size(386, 37);
            passwordBox.TabIndex = 5;
            passwordBox.UseSystemPasswordChar = true;
            passwordBox.KeyDown += PasswordBox_KeyDown;
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.FromArgb(146, 12, 52);
            loginButton.Cursor = Cursors.Hand;
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.FlatStyle = FlatStyle.Flat;
            loginButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(40, 267);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(386, 46);
            loginButton.TabIndex = 6;
            loginButton.Text = "Log in";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += LoginButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.Font = new Font("Segoe UI", 9F);
            statusLabel.ForeColor = Color.FromArgb(111, 121, 139);
            statusLabel.Location = new Point(40, 321);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(386, 24);
            statusLabel.TabIndex = 7;
            statusLabel.Text = "Ready";
            // 
            // brand
            // 
            brand.AutoSize = true;
            brand.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            brand.ForeColor = Color.FromArgb(146, 12, 52);
            brand.Location = new Point(60, 9);
            brand.Name = "brand";
            brand.Size = new Size(81, 74);
            brand.TabIndex = 0;
            brand.Text = "✚";
            // 
            // heading
            // 
            heading.AutoSize = true;
            heading.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(25, 38, 63);
            heading.Location = new Point(135, 9);
            heading.Name = "heading";
            heading.Size = new Size(647, 60);
            heading.TabIndex = 1;
            heading.Text = "Hospital Management System";
            // 
            // subheading
            // 
            subheading.AutoSize = true;
            subheading.Font = new Font("Segoe UI", 10F);
            subheading.ForeColor = Color.FromArgb(111, 121, 139);
            subheading.Location = new Point(135, 66);
            subheading.Name = "subheading";
            subheading.Size = new Size(370, 28);
            subheading.TabIndex = 2;
            subheading.Text = "Secure access to your hospital workspace";
            // 
            // demoLabel
            // 
            demoLabel.Anchor = AnchorStyles.None;
            demoLabel.AutoSize = true;
            demoLabel.Font = new Font("Segoe UI", 9F);
            demoLabel.ForeColor = Color.FromArgb(111, 121, 139);
            demoLabel.Location = new Point(397, 574);
            demoLabel.Name = "demoLabel";
            demoLabel.Size = new Size(301, 25);
            demoLabel.TabIndex = 4;
            demoLabel.Text = "Demo sign-in:  admin   /   admin123";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 250);
            ClientSize = new Size(1000, 700);
            Controls.Add(brand);
            Controls.Add(heading);
            Controls.Add(subheading);
            Controls.Add(loginCard);
            Controls.Add(demoLabel);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(860, 620);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital Management System — Login";
            loginCard.ResumeLayout(false);
            loginCard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
