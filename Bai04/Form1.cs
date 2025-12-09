using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai04
{
    public partial class Form1 : Form
    {
        private const string TextToDisplay = "Hello";
        private string FontName = "Arial";
        private int FontSize = 8;
        private Color FontColor = Color.Black;
        public Form1()
        {
            InitializeComponent();
            LoadAllFontsToComboBox();
        }

        private void LoadAllFontsToComboBox()
        {
            comboBoxFont.Items.Clear();

            FontFamily[] fontFamilies = FontFamily.Families;

            foreach (FontFamily fontFamily in fontFamilies)
            {
                comboBoxFont.Items.Add(fontFamily.Name);
            }
        }

        private PointF AlignmentToPoint(SizeF FontSize)
        {
            if (radioButtonCenterAlign.Checked)
            {
                return new PointF(
                    (panelShowFont.Width - FontSize.Width) / 2,
                    (panelShowFont.Height - FontSize.Height) / 2
                );
            }
            else if (radioButtonLeftAlign.Checked)
            {
                return new PointF(
                    0,
                    (panelShowFont.Height - FontSize.Height) / 2
                );
            }
            else if (radioButtonRightAlign.Checked)
            {
                return new PointF(
                    (panelShowFont.Width - FontSize.Width),
                    (panelShowFont.Height - FontSize.Height) / 2
                );
            }
            return new PointF(
                (panelShowFont.Width - FontSize.Width) / 2,
                (panelShowFont.Height - FontSize.Height) / 2
            );
        }

        private FontStyle AdjustFontStyle()
        {
            FontStyle currFontStyle = FontStyle.Regular;
            if (checkBoxBold.Checked) currFontStyle |= FontStyle.Bold;
            if (checkBoxItalic.Checked) currFontStyle |= FontStyle.Italic;
            if (checkBoxUnderline.Checked) currFontStyle |= FontStyle.Underline;
            return currFontStyle;
        }

        private void buttonChooseColor_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            dlg.ShowDialog();

            buttonChooseColor.BackColor = dlg.Color;
            FontColor = dlg.Color;

            panelShowFont.Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAllFontsToComboBox();
        }

        private void panelShowFont_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Font thisFont = new Font(FontName, FontSize, AdjustFontStyle());
            SolidBrush brush = new SolidBrush(FontColor);
            g.DrawString(TextToDisplay, thisFont, brush, AlignmentToPoint(g.MeasureString(TextToDisplay, thisFont)));
        }

        private void comboBoxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            FontName = comboBoxFont.Text.ToString();
            panelShowFont.Invalidate();
        }

        private void comboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(comboBoxSize.Text, out FontSize) || FontSize <= 0)
            {
                MessageBox.Show("Kích thước đã nhập không hợp lệ! Xin hãy nhập lại!", "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FontSize = 8;
                return;
            }
            panelShowFont.Invalidate();
        }

        private void comboBoxSize_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(comboBoxSize.Text, out FontSize) || FontSize <= 0)
            {
                MessageBox.Show("Kích thước đã nhập không hợp lệ! Xin hãy nhập lại!", "Không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FontSize = 8;
                return;
            }
            panelShowFont.Invalidate();
        }

        private void radioButtonCenterAlign_CheckedChanged(object sender, EventArgs e)
        {
            panelShowFont.Invalidate();
        }

        private void radioButtonLeftAlign_CheckedChanged(object sender, EventArgs e)
        {
            panelShowFont.Invalidate();
        }

        private void checkBoxUnderline_CheckedChanged(object sender, EventArgs e)
        {
            panelShowFont.Invalidate();
        }

        private void checkBoxItalic_CheckedChanged(object sender, EventArgs e)
        {
            panelShowFont.Invalidate();
        }

        private void checkBoxBold_CheckedChanged(object sender, EventArgs e)
        {
            panelShowFont.Invalidate();
        }
    }
}
