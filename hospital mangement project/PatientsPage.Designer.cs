#nullable disable
namespace hospital_mangement_project
{
    partial class PatientsPage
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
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
            dataGrid.AllowUserToAddRows = false;
            dataGrid.AllowUserToDeleteRows = false;
            dataGrid.AllowUserToResizeRows = false;
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid.BackgroundColor = Color.White;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 237, 242);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(146, 12, 52);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(252, 237, 242);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(146, 12, 52);
            dataGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(247, 224, 232);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(25, 38, 63);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGrid.DefaultCellStyle = dataGridViewCellStyle2;
            dataGrid.Dock = DockStyle.Fill;
            dataGrid.EnableHeadersVisualStyles = false;
            dataGrid.Location = new Point(0, 57);
            dataGrid.MultiSelect = false;
            dataGrid.Name = "dataGrid";
            dataGrid.ReadOnly = true;
            dataGrid.RowHeadersVisible = false;
            dataGrid.RowHeadersWidth = 62;
            dataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid.Size = new Size(1000, 486);
            dataGrid.TabIndex = 0;
            dataGrid.CellContentClick += dataGrid_CellContentClick;
            dataGrid.CellDoubleClick += dataGrid_CellDoubleClick;
            dataGrid.CellFormatting += dataGrid_CellFormatting;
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
            toolbarPanel.Location = new Point(0, 0);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.Padding = new Padding(0, 9, 0, 9);
            toolbarPanel.Size = new Size(1000, 57);
            toolbarPanel.TabIndex = 1;
            // 
            // countLabel
            // 
            countLabel.AutoSize = true;
            countLabel.ForeColor = Color.FromArgb(111, 121, 139);
            countLabel.Location = new Point(378, 17);
            countLabel.Name = "countLabel";
            countLabel.Size = new Size(79, 25);
            countLabel.TabIndex = 0;
            countLabel.Text = "0 shown";
            // 
            // searchTextBox
            // 
            searchTextBox.Dock = DockStyle.Left;
            searchTextBox.Font = new Font("Segoe UI", 11F);
            searchTextBox.Location = new Point(0, 9);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.PlaceholderText = "Search patients…";
            searchTextBox.Size = new Size(355, 37);
            searchTextBox.TabIndex = 1;
            searchTextBox.TextChanged += searchTextBox_TextChanged;
            // 
            // deleteButton
            // 
            deleteButton.BackColor = Color.White;
            deleteButton.Cursor = Cursors.Hand;
            deleteButton.Dock = DockStyle.Right;
            deleteButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            deleteButton.FlatStyle = FlatStyle.Flat;
            deleteButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            deleteButton.ForeColor = Color.FromArgb(146, 12, 52);
            deleteButton.Location = new Point(567, 9);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(111, 39);
            deleteButton.TabIndex = 2;
            deleteButton.Text = "Delete";
            deleteButton.UseVisualStyleBackColor = false;
            deleteButton.Click += deleteButton_Click;
            // 
            // editButton
            // 
            editButton.BackColor = Color.White;
            editButton.Cursor = Cursors.Hand;
            editButton.Dock = DockStyle.Right;
            editButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            editButton.FlatStyle = FlatStyle.Flat;
            editButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            editButton.ForeColor = Color.FromArgb(146, 12, 52);
            editButton.Location = new Point(678, 9);
            editButton.Name = "editButton";
            editButton.Size = new Size(111, 39);
            editButton.TabIndex = 3;
            editButton.Text = "Edit";
            editButton.UseVisualStyleBackColor = false;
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
            addButton.Location = new Point(789, 9);
            addButton.Name = "addButton";
            addButton.Size = new Size(211, 39);
            addButton.TabIndex = 4;
            addButton.Text = "+  Add patient";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // PatientsPage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dataGrid);
            Controls.Add(toolbarPanel);
            Name = "PatientsPage";
            Size = new Size(1000, 543);
            ((System.ComponentModel.ISupportInitialize)dataGrid).EndInit();
            toolbarPanel.ResumeLayout(false);
            toolbarPanel.PerformLayout();
            ResumeLayout(false);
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
