using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai06
{
    public partial class Form1 : Form
    {
        private const string TextToAppend = ".VnAarabia";
        private const int FontSize = 30;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox1.ReadOnly = true;

            FontFamily[] fontFamilies = FontFamily.Families;

            foreach (FontFamily fontFamily in fontFamilies)
            {
                if (fontFamily.IsStyleAvailable(FontStyle.Regular))
                {
                    int start = richTextBox1.TextLength;

                    richTextBox1.AppendText(TextToAppend + "\n");
                    richTextBox1.Select(start, TextToAppend.Length);
                    richTextBox1.SelectionFont = new Font(fontFamily, FontSize);
                    richTextBox1.Select(richTextBox1.TextLength, 0);
                }
            }
        }
    }
}
