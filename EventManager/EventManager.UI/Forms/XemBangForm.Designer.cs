namespace EventManager.UI.Forms
{
    partial class XemBangForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblSummary = new Label();
            grid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // lblSummary
            // 
            lblSummary.AutoEllipsis = true;
            lblSummary.Dock = DockStyle.Top;
            lblSummary.Location = new Point(16, 16);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(748, 40);
            lblSummary.TabIndex = 0;
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grid
            // 
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(16, 56);
            grid.Name = "grid";
            grid.Size = new Size(748, 388);
            grid.TabIndex = 1;
            // 
            // XemBangForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(780, 460);
            Controls.Add(grid);
            Controls.Add(lblSummary);
            Name = "XemBangForm";
            Padding = new Padding(16);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xem danh sách";
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        private Label lblSummary;
        private DataGridView grid;
    }
}
