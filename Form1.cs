using System.Drawing.Printing;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            richTextBox1.ContextMenuStrip = contextMenuStrip1;

        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {

        }

        private string currentFile = null;

        private void зберегтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFile))
            {
                зберегтиЯкToolStripMenuItem_Click(sender, e);
            }
            else
            {
                richTextBox1.SaveFile(currentFile,
                    RichTextBoxStreamType.RichText);
            }
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {

        }

        private void зберегтиЯкToolStripMenuItem_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Rich Text Format (*.rtf)|*.rtf|Текстові файли (*.txt)|*.txt";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                currentFile = saveFileDialog1.FileName;

                if (currentFile.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    richTextBox1.SaveFile(currentFile,
                        RichTextBoxStreamType.PlainText);
                }
                else
                {
                    richTextBox1.SaveFile(currentFile,
                        RichTextBoxStreamType.RichText);
                }
            }
        }

        private void toolStripMenuItem11_Click(object sender, EventArgs e)
        {

        }

        private void копіюватиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void вирізатиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void toolStripMenuItem13_Click(object sender, EventArgs e)
        {

        }

        private void вставитиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void contextMenuStrip1_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

        }
        private void створитиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {

        }
        private void відкритиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.LoadFile(openFileDialog1.FileName,
                    RichTextBoxStreamType.RichText);
            }
        }
        private void друкToolStripMenuItem_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += printDocument1_PrintPage;

            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.PrinterSettings = printDialog1.PrinterSettings;
                printDocument1.Print();
            }

            printDocument1.PrintPage -= printDocument1_PrintPage;
        }
        private void printDocument1_PrintPage(
        object sender,
        System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(
                richTextBox1.Text,
                richTextBox1.Font,
                Brushes.Black,
                e.MarginBounds
            );
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {

        }
        private void вихідToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripMenuItem15_Click(object sender, EventArgs e)
        {

        }
        private void шрифтToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;

            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                if (richTextBox1.SelectionLength > 0)
                {
                    richTextBox1.SelectionFont = fontDialog1.Font;
                }
                else
                {
                    richTextBox1.Font = fontDialog1.Font;
                }
            }
        }

        private void toolStripMenuItem14_Click(object sender, EventArgs e)
        {

        }
        private void проПрограмуToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Текстовий редактор\nВерсія 1.0\n\nПрограма для створення, редагування та збереження текстових документів.",
                "Про програму",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
