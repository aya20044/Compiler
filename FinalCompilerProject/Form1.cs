using CompilerProject;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalCompilerProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string code = txtSource.Text.Trim();

            if (string.IsNullOrEmpty(code))
            {
                ShowResult("No input provided.", false);
                return;
            }

            dgvTokens.Rows.Clear();
            txtParseTree.Clear();

            try
            {
                var scanner = new LexicalAnalysis(code);
                var tokens = scanner.Tokenize();

                lblStatus.Text = "Tokens: " + tokens.Count;

                foreach (var tok in tokens)
                    dgvTokens.Rows.Add(tok.Value, tok.Type.ToString(), tok.Position);

                var parser = new LL1Parser(tokens);
                Node root = parser.ParseProgram();  

                txtParseTree.ForeColor = Color.FromArgb(166, 227, 161);
                DrawTree(root, txtParseTree, "", true);

                ShowResult("Parsing successful — No syntax errors!", true);

                
            }
            catch (Exception ex)
            {
                txtParseTree.ForeColor = Color.FromArgb(243, 139, 168);
                txtParseTree.Text = ex.Message;

                ShowResult(ex.Message, false);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSource.Clear();
            dgvTokens.Rows.Clear();
            txtParseTree.Clear();

            txtParseTree.ForeColor = Color.FromArgb(205, 214, 244);
            lblResult.Text = "Ready";
            lblResult.ForeColor = Color.FromArgb(205, 214, 244);
            panelResult.BackColor = Color.FromArgb(24, 24, 37);
            lblStatus.Text = "Ready";
        }

        private void DrawTree(Node node, RichTextBox rtb, string indent, bool isLast)
        {
            if (node == null) return;

            string connector = isLast ? "└─ " : "├─ ";

            string text = node.Token != null
                ? $"{node.Name} ({node.Token.Value})"
                : node.Name;

            rtb.AppendText(indent + connector + text + "\n");

            string childIndent = indent + (isLast ? "    " : "│   ");

            for (int i = 0; i < node.Children.Count; i++)
                DrawTree(node.Children[i], rtb, childIndent, i == node.Children.Count - 1);
        }
        private void ShowResult(string message, bool success)
        {
            lblResult.Text =message;

            lblResult.ForeColor = success
                ? Color.FromArgb(166, 227, 161)
                : Color.FromArgb(243, 139, 168);

            panelResult.BackColor = success
                ? Color.FromArgb(30, 58, 45)
                : Color.FromArgb(58, 30, 35);
        }

        private void dgvTokens_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}