#nullable disable
namespace hospital_mangement_project
{
    partial class PortalAppointmentsPage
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
            dataGrid = new DataGridView();
            toolbarPanel = new Panel();
            countLabel = new Label();
            searchTextBox = new TextBox();
            cancelButton = new Button();
            bookButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGrid).BeginInit();
            toolbarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dataGrid
            // 
            DataGridViewCellStyle dataGridHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridCellStyle = new DataGridViewCellStyle();
            dataGridHeaderStyle.BackColor = Color.FromArgb(252, 237, 242);
            dataGridHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridHeaderStyle.ForeColor = Color.FromArgb(146, 12, 52);
            dataGridHeaderStyle.SelectionBackColor = Color.FromArgb(252, 237, 242);
            dataGridHeaderStyle.SelectionForeColor = Color.FromArgb(146, 12, 52);
            dataGridCellStyle.SelectionBackColor = Color.FromArgb(247, 224, 232);
            dataGridCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 63);
            dataGrid.AllowUserToAddRows = false;
            dataGrid.AllowUserToDeleteRows = false;
            dataGrid.AllowUserToResizeRows = false;
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.BackgroundColor = Color.White;
            dataGrid.BorderStyle = BorderStyle.FixedSingle;
            dataGrid.ColumnHeadersDefaultCellStyle = dataGridHeaderStyle;
            dataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid.DefaultCellStyle = dataGridCellStyle;
            dataGrid.Dock = DockStyle.Fill;
            dataGrid.EnableHeadersVisualStyles = false;
            dataGrid.MultiSelect = false;
            dataGrid.ReadOnly = true;
            dataGrid.RowHeadersVisible = false;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.Size = new Size(900, 400);
            dataGrid.Name = "dataGrid";
            dataGrid.TabIndex = 0;
            dataGrid.CellFormatting += dataGrid_CellFormatting;
            dataGrid.DataBindingComplete += dataGrid_DataBindingComplete;
            // 
            // toolbarPanel
            // 
            toolbarPanel.Controls.Add(countLabel);
            toolbarPanel.Controls.Add(searchTextBox);
            toolbarPanel.Controls.Add(cancelButton);
            toolbarPanel.Controls.Add(bookButton);
            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Padding = new Padding(0, 8, 0, 8);
            toolbarPanel.Size = new Size(900, 52);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.TabIndex = 1;
            // 
            // countLabel
            // 
            countLabel.AutoSize = true;
            countLabel.ForeColor = Color.FromArgb(111, 121, 139);
            countLabel.Location = new Point(340, 16);
            countLabel.Text = "0 shown";
            countLabel.Name = "countLabel";
            countLabel.TabIndex = 0;
            // 
            // searchTextBox
            // 
            searchTextBox.Dock = DockStyle.Left;
            searchTextBox.Font = new Font("Segoe UI", 11F);
            searchTextBox.PlaceholderText = "Search my appointments…";
            searchTextBox.Size = new Size(320, 32);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.TabIndex = 1;
            searchTextBox.TextChanged += searchTextBox_TextChanged;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.White;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.Dock = DockStyle.Right;
            cancelButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            cancelButton.FlatAppearance.BorderSize = 1;
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cancelButton.ForeColor = Color.FromArgb(146, 12, 52);
            cancelButton.Size = new Size(150, 36);
            cancelButton.Text = "Cancel selected";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Name = "cancelButton";
            cancelButton.TabIndex = 2;
            cancelButton.Click += cancelButton_Click;
            // 
            // bookButton
            // 
            bookButton.BackColor = Color.FromArgb(146, 12, 52);
            bookButton.Cursor = Cursors.Hand;
            bookButton.Dock = DockStyle.Right;
            bookButton.FlatAppearance.BorderSize = 0;
            bookButton.FlatStyle = FlatStyle.Flat;
            bookButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            bookButton.ForeColor = Color.White;
            bookButton.Size = new Size(190, 36);
            bookButton.Text = "+  Book appointment";
            bookButton.UseVisualStyleBackColor = false;
            bookButton.Name = "bookButton";
            bookButton.TabIndex = 3;
            bookButton.Click += bookButton_Click;
            // 
            // PortalAppointmentsPage
            // 
            Controls.Add(dataGrid);
            Controls.Add(toolbarPanel);
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(900, 500);
            Name = "PortalAppointmentsPage";
            ((System.ComponentModel.ISupportInitialize)dataGrid).EndInit();
            toolbarPanel.ResumeLayout(false);
            toolbarPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGrid;
        private Panel toolbarPanel;
        private Label countLabel;
        private TextBox searchTextBox;
        private Button cancelButton;
        private Button bookButton;
    }
}
