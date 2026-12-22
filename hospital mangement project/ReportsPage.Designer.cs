#nullable disable
namespace hospital_mangement_project
{
    partial class ReportsPage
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
            reportGrid = new DataGridView();
            gapPanel = new Panel();
            chartPanel = new Panel();
            toolbarPanel = new Panel();
            summaryLabel = new Label();
            reportComboBox = new ComboBox();
            refreshButton = new Button();
            exportButton = new Button();
            ((System.ComponentModel.ISupportInitialize)reportGrid).BeginInit();
            gapPanel.SuspendLayout();
            chartPanel.SuspendLayout();
            toolbarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // reportGrid
            // 
            DataGridViewCellStyle reportGridHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle reportGridCellStyle = new DataGridViewCellStyle();
            reportGridHeaderStyle.BackColor = Color.FromArgb(252, 237, 242);
            reportGridHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            reportGridHeaderStyle.ForeColor = Color.FromArgb(146, 12, 52);
            reportGridHeaderStyle.SelectionBackColor = Color.FromArgb(252, 237, 242);
            reportGridHeaderStyle.SelectionForeColor = Color.FromArgb(146, 12, 52);
            reportGridCellStyle.SelectionBackColor = Color.FromArgb(247, 224, 232);
            reportGridCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 63);
            reportGrid.AllowUserToAddRows = false;
            reportGrid.AllowUserToDeleteRows = false;
            reportGrid.AllowUserToResizeRows = false;
            reportGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            reportGrid.BackgroundColor = Color.White;
            reportGrid.BorderStyle = BorderStyle.FixedSingle;
            reportGrid.ColumnHeadersDefaultCellStyle = reportGridHeaderStyle;
            reportGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            reportGrid.DefaultCellStyle = reportGridCellStyle;
            reportGrid.Dock = DockStyle.Fill;
            reportGrid.EnableHeadersVisualStyles = false;
            reportGrid.MultiSelect = false;
            reportGrid.ReadOnly = true;
            reportGrid.RowHeadersVisible = false;
            reportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            reportGrid.Size = new Size(900, 400);
            reportGrid.Name = "reportGrid";
            reportGrid.TabIndex = 0;
            reportGrid.CellFormatting += reportGrid_CellFormatting;
            // 
            // gapPanel
            // 
            gapPanel.Dock = DockStyle.Right;
            gapPanel.Size = new Size(12, 400);
            gapPanel.Name = "gapPanel";
            gapPanel.TabIndex = 1;
            // 
            // chartPanel
            // 
            chartPanel.BackColor = Color.White;
            chartPanel.Dock = DockStyle.Right;
            chartPanel.Size = new Size(460, 400);
            chartPanel.Name = "chartPanel";
            chartPanel.TabIndex = 2;
            chartPanel.Paint += chartPanel_Paint;
            chartPanel.Resize += chartPanel_Resize;
            // 
            // toolbarPanel
            // 
            toolbarPanel.Controls.Add(summaryLabel);
            toolbarPanel.Controls.Add(reportComboBox);
            toolbarPanel.Controls.Add(refreshButton);
            toolbarPanel.Controls.Add(exportButton);
            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Padding = new Padding(0, 8, 0, 8);
            toolbarPanel.Size = new Size(900, 52);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.TabIndex = 3;
            // 
            // summaryLabel
            // 
            summaryLabel.AutoSize = true;
            summaryLabel.ForeColor = Color.FromArgb(111, 121, 139);
            summaryLabel.Location = new Point(380, 16);
            summaryLabel.Text = "";
            summaryLabel.Name = "summaryLabel";
            summaryLabel.TabIndex = 0;
            // 
            // reportComboBox
            // 
            reportComboBox.Dock = DockStyle.Left;
            reportComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            reportComboBox.Font = new Font("Segoe UI", 11F);
            reportComboBox.FormattingEnabled = true;
            reportComboBox.Size = new Size(340, 33);
            reportComboBox.Name = "reportComboBox";
            reportComboBox.TabIndex = 1;
            reportComboBox.SelectedIndexChanged += reportComboBox_SelectedIndexChanged;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.White;
            refreshButton.Cursor = Cursors.Hand;
            refreshButton.Dock = DockStyle.Right;
            refreshButton.FlatAppearance.BorderColor = Color.FromArgb(146, 12, 52);
            refreshButton.FlatAppearance.BorderSize = 1;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            refreshButton.ForeColor = Color.FromArgb(146, 12, 52);
            refreshButton.Size = new Size(110, 36);
            refreshButton.Text = "Refresh";
            refreshButton.UseVisualStyleBackColor = false;
            refreshButton.Name = "refreshButton";
            refreshButton.TabIndex = 2;
            refreshButton.Click += refreshButton_Click;
            // 
            // exportButton
            // 
            exportButton.BackColor = Color.FromArgb(146, 12, 52);
            exportButton.Cursor = Cursors.Hand;
            exportButton.Dock = DockStyle.Right;
            exportButton.FlatAppearance.BorderSize = 0;
            exportButton.FlatStyle = FlatStyle.Flat;
            exportButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            exportButton.ForeColor = Color.White;
            exportButton.Size = new Size(140, 36);
            exportButton.Text = "Export CSV";
            exportButton.UseVisualStyleBackColor = false;
            exportButton.Name = "exportButton";
            exportButton.TabIndex = 3;
            exportButton.Click += exportButton_Click;
            // 
            // ReportsPage
            // 
            Controls.Add(reportGrid);
            Controls.Add(gapPanel);
            Controls.Add(chartPanel);
            Controls.Add(toolbarPanel);
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(900, 500);
            Name = "ReportsPage";
            ((System.ComponentModel.ISupportInitialize)reportGrid).EndInit();
            toolbarPanel.ResumeLayout(false);
            toolbarPanel.PerformLayout();
            chartPanel.ResumeLayout(false);
            gapPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView reportGrid;
        private Panel gapPanel;
        private Panel chartPanel;
        private Panel toolbarPanel;
        private Label summaryLabel;
        private ComboBox reportComboBox;
        private Button refreshButton;
        private Button exportButton;
    }
}
