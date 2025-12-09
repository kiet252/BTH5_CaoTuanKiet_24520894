using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai09
{
    public partial class Form1 : Form
    {
        private ShapeType CurrentShapeType = ShapeType.None;
        private Shape CurrentShape = null;
        private Color CurrentColor = Color.DarkRed;
        enum ShapeType {None, Circle, Square, Ellipse, Pie, FilledCircle, FilledSquare, FilledEllipse, FilledPie}
        public Form1()
        {
            InitializeComponent();
        }

        private Rectangle GetCenteredRectangle(int ThisWidth, int ThisHeight, Control Container)
        {
            if (Container == null) Container = this;

            int CenterX = Container.Width / 2;
            int CenterY = Container.Height / 2;

            int x = CenterX - (ThisWidth / 2);
            int y = CenterY - (ThisHeight / 2);

            return new Rectangle(x, y, ThisWidth, ThisHeight);
        }

        private void comboBoxShapes_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxShapes.SelectedIndex) 
            {
                case 0:
                    CurrentShapeType = ShapeType.Circle;
                    break;
                case 1:
                    CurrentShapeType = ShapeType.Square;
                    break;
                case 2:
                    CurrentShapeType = ShapeType.Ellipse;
                    break;
                case 3:
                    CurrentShapeType = ShapeType.Pie;
                    break;
                case 4:
                    CurrentShapeType = ShapeType.FilledCircle;
                    break;
                case 5:
                    CurrentShapeType = ShapeType.FilledSquare;
                    break;
                case 6:
                    CurrentShapeType = ShapeType.FilledEllipse;
                    break;
                case 7:
                    CurrentShapeType = ShapeType.FilledPie;
                    break;
                default:
                    CurrentShapeType = ShapeType.None;
                    break;
            }

            panelDrawPanel.Invalidate();
        }

        private void panelDrawPanel_Paint(object sender, PaintEventArgs e)
        {
            Rectangle CenteredBounds = GetCenteredRectangle(300, 200, panelDrawPanel);
            switch (CurrentShapeType) 
            {
                case ShapeType.Circle:
                    CurrentShape = new EllipseShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                        IsCircle = true,
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                case ShapeType.Square:
                    CurrentShape = new RectangleShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                        IsSquare = true,
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                case ShapeType.Ellipse:
                    CurrentShape = new EllipseShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                case ShapeType.Pie:
                    CurrentShape = new PieShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                        StartAngle = 0,
                        SweepAngle = 270
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                case ShapeType.FilledCircle:
                    CurrentShape = new EllipseShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                        IsCircle = true,
                        HasFill = true,
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                case ShapeType.FilledSquare:
                    CurrentShape = new RectangleShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                        IsSquare = true,
                        HasFill = true,
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                case ShapeType.FilledEllipse:
                    CurrentShape = new EllipseShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                        HasFill = true,
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                case ShapeType.FilledPie:
                    CurrentShape = new PieShape
                    {
                        Bounds = CenteredBounds,
                        MyColor = CurrentColor,
                        HasFill = true,
                        StartAngle = 0,
                        SweepAngle = 270
                    };
                    CurrentShape.Draw(e.Graphics);
                    break;
                default:
                    CurrentShape = null;
                    break;
            }

        }

        private void panelDrawPanel_Resize(object sender, EventArgs e)
        {
            panelDrawPanel.Invalidate();
        }
    }
}
