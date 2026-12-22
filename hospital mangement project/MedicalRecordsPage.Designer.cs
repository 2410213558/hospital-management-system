#nullable disable
namespace hospital_mangement_project
{
    partial class MedicalRecordsPage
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
            deleteButton = new Button();
            editButton = new Button();
            addButton = new Button();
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
            dataGrid.CellDoubleClick += dataGrid_CellDoubleClick;
            dataGrid.DataBindingComplete += dataGrid_DataBindingComplete;
            // 
            // toolbarPanel
            // 
            toolbarPanel.Controls.Add(countLabel);
            toolbarPanel.Controls.Add(searchTextBox);
            toolbarPanel.Controls.Add(deleteButton);
            toolbarPanel.Controls.Add(editButton);
            toolbarPanel.Controls.Add(addButton);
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
            searchTextBox.PlaceholderText = "Search medical records…";
            searchTextBox.Size = new Size(320, 32);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.TabIndex = 1;
            searchTextBox.TextChanged += searchTextBox_TextChanged;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.White;
            deleteButton.Cursor = Cursors.Hand;
            deleteButton.Dock = DockStyle.Right;
            deleteButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            deleteButton.FlatAppearance.BorderSize = 1;
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            deleteButton.ForeColor = Color.FromArgb(146, 12, 52);
            deleteButton.Size = new Size(100, 36);
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Name = "deleteButton";
            deleteButton.TabIndex = 2;
            deleteButton.Click += deleteButton_Click;
            // 
            // editButton
            // 
            editButton.BackColor = Color.White;
            editButton.Cursor = Cursors.Hand;
            editButton.Dock = DockStyle.Right;
            editButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            editButton.FlatAppearance.BorderSize = 1;
            editButton.FlatStyle = FlatStyle.Flat;
            editButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            editButton.ForeColor = Color.FromArgb(146, 12, 52);
            editButton.Size = new Size(100, 36);
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = false;
            editButton.Name = "editButton";
            editButton.TabIndex = 3;
            editButton.Click += editButton_Click;
            // 
            // addButton
            // 
            addButton.BackColor = Color.FromArgb(146, 12, 52);
            addButton.Cursor = Cursors.Hand;
            addButton.Dock = DockStyle.Right;
            addButton.FlatAppearance.BorderSize = 0;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            addButton.ForeColor = Color.White;
            addButton.Size = new Size(190, 36);
            addButton.Text = "+  Add medical record";
            addButton.UseVisualStyleBackColor = false;
            addButton.Name = "addButton";
            addButton.TabIndex = 4;
            addButton.Click += addButton_Click;
            // 
            // MedicalRecordsPage
            // 
            Controls.Add(dataGrid);
            Controls.Add(toolbarPanel);
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(900, 500);
            Name = "MedicalRecordsPage";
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
        private Button deleteButton;
        private Button editButton;
        private Button addButton;
    }
}
