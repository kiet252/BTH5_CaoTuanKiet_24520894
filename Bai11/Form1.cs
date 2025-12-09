using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai11
{
    public partial class Form1 : Form
    {

        private DrawMode CurrentDrawMode = DrawMode.Line;
        private BrushType CurrentBrushType = BrushType.SolidBrush;
        private HatchStyle CurrentHatchStyle = HatchStyle.Horizontal;

        private Color CurrentStrokeColor = Color.Black;
        private Color CurrentFillColor1 = Color.Green;
        private Color CurrentFillColor2 = Color.Blue;
        private Bitmap CurrentTextureImage = null;

        private bool IsDrawing = false;
        private Point StartPoint;
        private Point CurrentPoint;
        private int CurrentStrokeWidth = 8;

        private Shape PreviewShape = null;
        private List<Shape> Shapes = new List<Shape>();
        private bool HasFill = true;

        public enum DrawMode {None, Line, Rectangle, Ellipse};
        public enum BrushType {None, SolidBrush, HatchBrush, TextureBrush, LinearGradientBrush}
        public Form1()
        {
            InitializeComponent();
            SetDoubleBuffered(panelDrawArea);
        }

        private void SetColorRequestForSolidBrush()
        {
            CurrentFillColor1 = Color.Green;
        }

        private void SetColorRequestForHatchBrush()
        {
            CurrentFillColor1 = Color.Blue;
            CurrentFillColor2 = Color.Green;
        }

        private void SetColorRequestForLinearGradientBrush()
        {
            CurrentFillColor1 = Color.Green;
            CurrentFillColor2 = Color.Red;
        }

        private void SetImageRequestForTextureBrush()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.tiff";
                openFileDialog.Title = "Select an Image File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    CurrentTextureImage = new Bitmap(openFileDialog.FileName);
                }
            }
        }

        private void SetDrawMode()
        {
            if (radioButtonLine.Checked)
            {
                CurrentDrawMode = DrawMode.Line;
            }
            else if (radioButtonRectangle.Checked)
            {
                CurrentDrawMode = DrawMode.Rectangle;
            }
            else if (radioButtonEllipse.Checked)
            {
                CurrentDrawMode = DrawMode.Ellipse;
            }
        }

        private void SetBrushType()
        {
            if (radioButtonSolidBrush.Checked)
            {
                CurrentBrushType = BrushType.SolidBrush;
                SetColorRequestForSolidBrush();
            } else if (radioButtonHatchBrush.Checked)
            {
                CurrentBrushType = BrushType.HatchBrush;
                SetColorRequestForHatchBrush();
            } else if (radioButtonTextureBrush.Checked)
            {
                CurrentBrushType = BrushType.TextureBrush;
                SetImageRequestForTextureBrush();

            } else if (radioButtonLinearGradientBrush.Checked)
            {
                CurrentBrushType = BrushType.LinearGradientBrush;
                SetColorRequestForLinearGradientBrush();
            }
        }

        private void SetDoubleBuffered(Control control)
        {
            System.Reflection.PropertyInfo property = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            property.SetValue(control, true, null);
        }
        private Shape CreateShape(Point p1, Point p2, bool isPreview)
        {
            Color previewStrokeColor = Color.FromArgb(150, CurrentStrokeColor);
            Color previewFillColor1 = Color.FromArgb(100, CurrentFillColor1);
            Color previewFillColor2 = Color.FromArgb(100, CurrentFillColor2);

            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int width = Math.Abs(p1.X - p2.X);
            int height = Math.Abs(p1.Y - p2.Y);

            Rectangle bounds = new Rectangle(x, y, width, height);

            Shape shape;
            switch (CurrentDrawMode)
            {
                case DrawMode.Rectangle:
                    shape = new RectangleShape
                    {
                        Bounds = bounds,
                        IsSquare = false,
                        HasFill = HasFill,
                        StrokeColor = isPreview ? previewStrokeColor : CurrentStrokeColor,
                        StrokeWidth = CurrentStrokeWidth,
                        StrokeStyle = DashStyle.Solid,
                        FillBrushType = CurrentBrushType,
                        FillColor1 = isPreview ? previewFillColor1 : CurrentFillColor1,
                        FillColor2 = isPreview ? previewFillColor2 : CurrentFillColor2,
                        HatchStyle = CurrentHatchStyle,
                        TextureImage = CurrentTextureImage
                    };
                    break;

                case DrawMode.Ellipse:
                    shape = new EllipseShape
                    {
                        Bounds = bounds,
                        IsCircle = false,
                        HasFill = HasFill,
                        StrokeColor = isPreview ? previewStrokeColor : CurrentStrokeColor,
                        StrokeWidth = CurrentStrokeWidth,
                        StrokeStyle = DashStyle.Solid,
                        FillBrushType = CurrentBrushType,
                        FillColor1 = isPreview ? previewFillColor1 : CurrentFillColor1,
                        FillColor2 = isPreview ? previewFillColor2 : CurrentFillColor2,
                        HatchStyle = CurrentHatchStyle,
                        TextureImage = CurrentTextureImage
                    };
                    break;

                default: // Line
                    shape = new LineShape
                    {
                        Start = p1,
                        End = p2,
                        StrokeColor = isPreview ? previewStrokeColor : CurrentStrokeColor,
                        StrokeWidth = CurrentStrokeWidth,
                        StrokeStyle = DashStyle.Solid,
                        FillBrushType = BrushType.None
                    };
                    break;
            }

            return shape;
        }

        private void panelDrawArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && CurrentDrawMode != DrawMode.None)
            {
                IsDrawing = true;

                StartPoint = e.Location;
                CurrentPoint = e.Location;

                panelDrawArea.Invalidate();
            }
        }
        private void panelDrawArea_MouseMove(object sender, MouseEventArgs e)
        {
            if (IsDrawing)
            {
                CurrentPoint = e.Location;

                PreviewShape = CreateShape(StartPoint, CurrentPoint, true);

                panelDrawArea.Invalidate();
            }
        }

        private void panelDrawArea_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && IsDrawing)
            {
                IsDrawing = false;

                Shape shape = CreateShape(StartPoint, CurrentPoint, false);
                Shapes.Add(shape);
                PreviewShape = null;

                panelDrawArea.Invalidate();
            }
        }

        private void panelDrawArea_Paint(object sender, PaintEventArgs e)
        {
            foreach (var shape in Shapes)
            {
                shape.Draw(e.Graphics);
            }

            if (IsDrawing && PreviewShape != null)
            {
                PreviewShape.Draw(e.Graphics);
            }
        }

        private void radioButtonLine_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonLine.Checked)
            {
                SetDrawMode();
            }
        }

        private void radioButtonRectangle_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonRectangle.Checked)
            {
                SetDrawMode();
            }
        }

        private void radioButtonEllipse_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonEllipse.Checked)
            {
                SetDrawMode();
            }
        }

        private void radioButtonSolidBrush_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonSolidBrush.Checked)
            {
                SetBrushType();
            }
        }

        private void radioButtonHatchBrush_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonHatchBrush.Checked)
            {
                SetBrushType();
            }
        }

        private void radioButtonTextureBrush_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonTextureBrush.Checked)
            {
                SetBrushType();
            }
        }

        private void radioButtonLinearGradientBrush_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButtonLinearGradientBrush.Checked)
            {
                SetBrushType();
            }
        }

        private void buttonColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            colorDialog.ShowDialog();
            CurrentStrokeColor = colorDialog.Color;
        }

        private void textBoxWidth_TextChanged(object sender, EventArgs e)
        {
            if (textBoxWidth.Text.Length == 0) return;
            if (!int.TryParse(textBoxWidth.Text, out CurrentStrokeWidth) || CurrentStrokeWidth <= 0)
            {
                CurrentStrokeWidth = 8;
                MessageBox.Show("Invalid width, please type another width!", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
