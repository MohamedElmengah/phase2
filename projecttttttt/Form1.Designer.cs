using System.Drawing;
using System.Windows.Forms;

namespace MiniLCompiler2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rtbSource  = new RichTextBox();
            this.dgvTokens  = new DataGridView();
            this.btnRun     = new Button();
            this.btnClear   = new Button();
            this.lblSrc     = new Label();
            this.lblTok     = new Label();
            this.lblStatus  = new Label();
            this.pnlLeft    = new Panel();
            this.pnlRight   = new Panel();

            ((System.ComponentModel.ISupportInitialize)dgvTokens).BeginInit();
            this.SuspendLayout();

           
            Color accent    = Color.FromArgb(37, 99, 235);
            Color danger    = Color.FromArgb(220, 38, 38);
            Color surface   = Color.FromArgb(248, 250, 252);
            Color panelBg   = Color.White;

           
            this.Text            = "miniL Compiler  —  Phase 2: Scanner + Parser";
            this.ClientSize      = new Size(960, 540);
            this.BackColor       = surface;
            this.Font            = new Font("Segoe UI", 9.5f);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.MinimumSize     = new Size(960, 580);

           
            pnlLeft.Location  = new Point(16, 16);
            pnlLeft.Size      = new Size(440, 508);
            pnlLeft.BackColor = panelBg;
            pnlLeft.BorderStyle = BorderStyle.FixedSingle;

           
            lblSrc.Text      = "  miniL Source Code";
            lblSrc.Dock      = DockStyle.Top;
            lblSrc.Height    = 32;
            lblSrc.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblSrc.BackColor = accent;
            lblSrc.ForeColor = Color.White;
            lblSrc.TextAlign = ContentAlignment.MiddleLeft;

          
            rtbSource.Location   = new Point(0, 32);
            rtbSource.Size       = new Size(438, 360);
            rtbSource.Font       = new Font("Consolas", 11f);
            rtbSource.BorderStyle = BorderStyle.None;
            rtbSource.ScrollBars  = RichTextBoxScrollBars.Vertical;

           
            btnRun.Text      = "▶  Scan & Parse";
            btnRun.Location  = new Point(0, 400);
            btnRun.Size      = new Size(215, 42);
            btnRun.BackColor = accent;
            btnRun.ForeColor = Color.White;
            btnRun.FlatStyle = FlatStyle.Flat;
            btnRun.FlatAppearance.BorderSize = 0;
            btnRun.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnRun.Click    += btnRun_Click;

           
            btnClear.Text      = "🗑  Clear";
            btnClear.Location  = new Point(222, 400);
            btnClear.Size      = new Size(215, 42);
            btnClear.BackColor = danger;
            btnClear.ForeColor = Color.White;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnClear.Click    += btnClear_Click;

           
            lblStatus.Location  = new Point(0, 452);
            lblStatus.Size      = new Size(438, 50);
            lblStatus.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            pnlLeft.Controls.Add(lblSrc);
            pnlLeft.Controls.Add(rtbSource);
            pnlLeft.Controls.Add(btnRun);
            pnlLeft.Controls.Add(btnClear);
            pnlLeft.Controls.Add(lblStatus);

           
            pnlRight.Location   = new Point(472, 16);
            pnlRight.Size       = new Size(472, 508);
            pnlRight.BackColor  = panelBg;
            pnlRight.BorderStyle = BorderStyle.FixedSingle;

            lblTok.Text      = "  Token Table";
            lblTok.Dock      = DockStyle.Top;
            lblTok.Height    = 32;
            lblTok.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblTok.BackColor = accent;
            lblTok.ForeColor = Color.White;
            lblTok.TextAlign = ContentAlignment.MiddleLeft;

            
            dgvTokens.Location            = new Point(0, 32);
            dgvTokens.Size                = new Size(470, 474);
            dgvTokens.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTokens.ReadOnly            = true;
            dgvTokens.AllowUserToAddRows  = false;
            dgvTokens.BorderStyle         = BorderStyle.None;
            dgvTokens.BackgroundColor     = Color.White;
            dgvTokens.RowHeadersVisible   = false;
            dgvTokens.Font                = new Font("Consolas", 10f);
            dgvTokens.GridColor           = Color.FromArgb(226, 232, 240);
            dgvTokens.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvTokens.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvTokens.EnableHeadersVisualStyles = false;
            dgvTokens.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            pnlRight.Controls.Add(lblTok);
            pnlRight.Controls.Add(dgvTokens);

          
            this.Controls.Add(pnlLeft);
            this.Controls.Add(pnlRight);

            ((System.ComponentModel.ISupportInitialize)dgvTokens).EndInit();
            this.ResumeLayout(false);
        }

        private RichTextBox  rtbSource;
        private DataGridView dgvTokens;
        private Button       btnRun;
        private Button       btnClear;
        private Label        lblSrc;
        private Label        lblTok;
        private Label        lblStatus;
        private Panel        pnlLeft;
        private Panel        pnlRight;
    }
}
