using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace MiniLCompiler2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ── Scan & Parse button ──
        private void btnRun_Click(object sender, EventArgs e)
        {
            string source = rtbSource.Text.Trim();

            if (string.IsNullOrEmpty(source))
            {
                ShowWarning("Please enter some miniL code first.");
                return;
            }

            // Step 1 – Scan
            List<TokenUnit> tokens = Scanner.Tokenize(source);

            // Step 2 – Populate token table
            PopulateGrid(tokens);

            if (tokens.Count == 0)
            {
                ShowWarning("No valid tokens were found in the input.");
                return;
            }

            // Step 3 – Parse
            try
            {
                var parser = new SyntaxParser(tokens);
                parser.Run();
                ShowSuccess("✅  Your miniL code is syntactically correct!");
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbSource.Clear();
            dgvTokens.DataSource = null;
            lblStatus.Text       = "";
            lblStatus.ForeColor  = Color.Black;
        }

        // ── Helpers ──
        private void PopulateGrid(List<TokenUnit> tokens)
        {
            var dt = new DataTable();
            dt.Columns.Add("Lexeme");
            dt.Columns.Add("Token Type");

            foreach (var t in tokens)
                dt.Rows.Add(t.Lexeme, t.Tag);

            dgvTokens.DataSource = dt;
        }

        private void ShowSuccess(string msg)
        {
            lblStatus.Text      = msg;
            lblStatus.ForeColor = Color.Green;
        }

        private void ShowError(string msg)
        {
            lblStatus.Text      = "❌  " + msg;
            lblStatus.ForeColor = Color.Crimson;
        }

        private void ShowWarning(string msg)
        {
            MessageBox.Show(msg, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
