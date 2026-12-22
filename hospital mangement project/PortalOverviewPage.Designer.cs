#nullable disable
namespace hospital_mangement_project
{
    partial class PortalOverviewPage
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
            nextPanel = new Panel();
            nextGrid = new DataGridView();
            nextHeadingLabel = new Label();
            statsTable = new TableLayoutPanel();
            upcomingCard = new Panel();
            upcomingCaptionLabel = new Label();
            upcomingCountLabel = new Label();
            recordsCard = new Panel();
            recordsCaptionLabel = new Label();
            recordsCountLabel = new Label();
            billsCard = new Panel();
            billsCaptionLabel = new Label();
            billsCountLabel = new Label();
            greetingLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)nextGrid).BeginInit();
            nextPanel.SuspendLayout();
            statsTable.SuspendLayout();
            upcomingCard.SuspendLayout();
            recordsCard.SuspendLayout();
            billsCard.SuspendLayout();
            SuspendLayout();
            // 
            // nextPanel
            // 
            nextPanel.Controls.Add(nextGrid);
            nextPanel.Controls.Add(nextHeadingLabel);
            nextPanel.Dock = DockStyle.Fill;
            nextPanel.Padding = new Padding(0, 8, 0, 0);
            nextPanel.Size = new Size(900, 300);
            nextPanel.Name = "nextPanel";
            nextPanel.TabIndex = 0;
            // 
            // nextGrid
            // 
            DataGridViewCellStyle nextGridHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle nextGridCellStyle = new DataGridViewCellStyle();
            nextGridHeaderStyle.BackColor = Color.FromArgb(252, 237, 242);
            nextGridHeaderStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            nextGridHeaderStyle.ForeColor = Color.FromArgb(146, 12, 52);
            nextGridHeaderStyle.SelectionBackColor = Color.FromArgb(252, 237, 242);
            nextGridHeaderStyle.SelectionForeColor = Color.FromArgb(146, 12, 52);
            nextGridCellStyle.SelectionBackColor = Color.FromArgb(247, 224, 232);
            nextGridCellStyle.SelectionForeColor = Color.FromArgb(25, 38, 63);
            nextGrid.AllowUserToAddRows = false;
            nextGrid.AllowUserToDeleteRows = false;
            nextGrid.AllowUserToResizeRows = false;
            nextGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            nextGrid.BackgroundColor = Color.White;
            nextGrid.BorderStyle = BorderStyle.FixedSingle;
            nextGrid.ColumnHeadersDefaultCellStyle = nextGridHeaderStyle;
            nextGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            nextGrid.DefaultCellStyle = nextGridCellStyle;
            nextGrid.Dock = DockStyle.Fill;
            nextGrid.EnableHeadersVisualStyles = false;
            nextGrid.MultiSelect = false;
            nextGrid.ReadOnly = true;
            nextGrid.RowHeadersVisible = false;
            nextGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            nextGrid.Size = new Size(900, 400);
            nextGrid.Name = "nextGrid";
            nextGrid.TabIndex = 0;
            nextGrid.CellFormatting += nextGrid_CellFormatting;
            // 
            // nextHeadingLabel
            // 
            nextHeadingLabel.Dock = DockStyle.Top;
            nextHeadingLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            nextHeadingLabel.ForeColor = Color.FromArgb(25, 38, 63);
            nextHeadingLabel.Size = new Size(900, 34);
            nextHeadingLabel.Text = "My next appointments";
            nextHeadingLabel.Name = "nextHeadingLabel";
            nextHeadingLabel.TabIndex = 1;
            // 
            // statsTable
            // 
            statsTable.Controls.Add(upcomingCard, 0, 0);
            statsTable.Controls.Add(recordsCard, 1, 0);
            statsTable.Controls.Add(billsCard, 2, 0);
            statsTable.ColumnCount = 3;
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            statsTable.Dock = DockStyle.Top;
            statsTable.Padding = new Padding(0, 4, 0, 10);
            statsTable.RowCount = 1;
            statsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            statsTable.Size = new Size(900, 116);
            statsTable.Name = "statsTable";
            statsTable.TabIndex = 1;
            // 
            // upcomingCard
            // 
            upcomingCard.Controls.Add(upcomingCaptionLabel);
            upcomingCard.Controls.Add(upcomingCountLabel);
            upcomingCard.BackColor = Color.FromArgb(252, 237, 242);
            upcomingCard.Dock = DockStyle.Fill;
            upcomingCard.Margin = new Padding(0, 0, 12, 0);
            upcomingCard.Size = new Size(150, 100);
            upcomingCard.Name = "upcomingCard";
            upcomingCard.TabIndex = 0;
            // 
            // upcomingCaptionLabel
            // 
            upcomingCaptionLabel.AutoSize = true;
            upcomingCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            upcomingCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            upcomingCaptionLabel.Location = new Point(14, 14);
            upcomingCaptionLabel.Text = "Upcoming appointments";
            upcomingCaptionLabel.Name = "upcomingCaptionLabel";
            upcomingCaptionLabel.TabIndex = 0;
            // 
            // upcomingCountLabel
            // 
            upcomingCountLabel.AutoSize = true;
            upcomingCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            upcomingCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            upcomingCountLabel.Location = new Point(12, 46);
            upcomingCountLabel.Text = "—";
            upcomingCountLabel.Name = "upcomingCountLabel";
            upcomingCountLabel.TabIndex = 1;
            // 
            // recordsCard
            // 
            recordsCard.Controls.Add(recordsCaptionLabel);
            recordsCard.Controls.Add(recordsCountLabel);
            recordsCard.BackColor = Color.FromArgb(252, 237, 242);
            recordsCard.Dock = DockStyle.Fill;
            recordsCard.Margin = new Padding(0, 0, 12, 0);
            recordsCard.Size = new Size(150, 100);
            recordsCard.Name = "recordsCard";
            recordsCard.TabIndex = 1;
            // 
            // recordsCaptionLabel
            // 
            recordsCaptionLabel.AutoSize = true;
            recordsCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            recordsCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            recordsCaptionLabel.Location = new Point(14, 14);
            recordsCaptionLabel.Text = "Medical records";
            recordsCaptionLabel.Name = "recordsCaptionLabel";
            recordsCaptionLabel.TabIndex = 0;
            // 
            // recordsCountLabel
            // 
            recordsCountLabel.AutoSize = true;
            recordsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            recordsCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            recordsCountLabel.Location = new Point(12, 46);
            recordsCountLabel.Text = "—";
            recordsCountLabel.Name = "recordsCountLabel";
            recordsCountLabel.TabIndex = 1;
            // 
            // billsCard
            // 
            billsCard.Controls.Add(billsCaptionLabel);
            billsCard.Controls.Add(billsCountLabel);
            billsCard.BackColor = Color.FromArgb(252, 237, 242);
            billsCard.Dock = DockStyle.Fill;
            billsCard.Margin = new Padding(0, 0, 12, 0);
            billsCard.Size = new Size(150, 100);
            billsCard.Name = "billsCard";
            billsCard.TabIndex = 2;
            // 
            // billsCaptionLabel
            // 
            billsCaptionLabel.AutoSize = true;
            billsCaptionLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            billsCaptionLabel.ForeColor = Color.FromArgb(146, 12, 52);
            billsCaptionLabel.Location = new Point(14, 14);
            billsCaptionLabel.Text = "Outstanding bills";
            billsCaptionLabel.Name = "billsCaptionLabel";
            billsCaptionLabel.TabIndex = 0;
            // 
            // billsCountLabel
            // 
            billsCountLabel.AutoSize = true;
            billsCountLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            billsCountLabel.ForeColor = Color.FromArgb(25, 38, 63);
            billsCountLabel.Location = new Point(12, 46);
            billsCountLabel.Text = "—";
            billsCountLabel.Name = "billsCountLabel";
            billsCountLabel.TabIndex = 1;
            // 
            // greetingLabel
            // 
            greetingLabel.Dock = DockStyle.Top;
            greetingLabel.Font = new Font("Segoe UI", 13F);
            greetingLabel.ForeColor = Color.FromArgb(25, 38, 63);
            greetingLabel.Size = new Size(900, 40);
            greetingLabel.Text = "Hello.";
            greetingLabel.Name = "greetingLabel";
            greetingLabel.TabIndex = 2;
            // 
            // PortalOverviewPage
            // 
            Controls.Add(nextPanel);
            Controls.Add(statsTable);
            Controls.Add(greetingLabel);
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Size = new Size(900, 500);
            Name = "PortalOverviewPage";
            ((System.ComponentModel.ISupportInitialize)nextGrid).EndInit();
            billsCard.ResumeLayout(false);
            billsCard.PerformLayout();
            recordsCard.ResumeLayout(false);
            recordsCard.PerformLayout();
            upcomingCard.ResumeLayout(false);
            upcomingCard.PerformLayout();
            statsTable.ResumeLayout(false);
            statsTable.PerformLayout();
            nextPanel.ResumeLayout(false);
            nextPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel nextPanel;
        private DataGridView nextGrid;
        private Label nextHeadingLabel;
        private TableLayoutPanel statsTable;
        private Panel upcomingCard;
        private Label upcomingCaptionLabel;
        private Label upcomingCountLabel;
        private Panel recordsCard;
        private Label recordsCaptionLabel;
        private Label recordsCountLabel;
        private Panel billsCard;
        private Label billsCaptionLabel;
        private Label billsCountLabel;
        private Label greetingLabel;
    }
}
