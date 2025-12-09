using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai09
{
    internal abstract class Shape
    {
        public Color MyColor {  get; set; }
        public int MyStrokeWidth { get; set; } = 2;

        public abstract void Draw(Graphics g);
    }

    internal class RectangleShape : Shape
    {
        public Rectangle Bounds { get; set; }
        public bool IsSquare { get; set; } = false;
        public bool HasFill { get; set; } = false;

        private Rectangle MakeSquare(Rectangle rectangle)
        {
            int width = Math.Min(rectangle.Width, rectangle.Height);
            return new Rectangle(rectangle.X, rectangle.Y, width, width);
        }
        public override void Draw(Graphics g)
        {
            Rectangle RectArea = IsSquare ? MakeSquare(Bounds) : Bounds;
            if (HasFill)
            {
                using (Brush brush = new SolidBrush(MyColor))
                {
                    g.FillRectangle(brush, RectArea);
                }
            }

            using (Pen pen = new Pen(MyColor, MyStrokeWidth))
            {
                g.DrawRectangle(pen, RectArea);
            }
        }
    }

    internal class EllipseShape : Shape 
    {
        public Rectangle Bounds { get; set;}
        public bool IsCircle { get; set; }
        public bool HasFill { get; set; }

        protected Rectangle MakeCircle(Rectangle ellipse)
        {
            int width = Math.Min(ellipse.Width, ellipse.Height);
            return new Rectangle(ellipse.X, ellipse.Y, width, width);
        }
        public override void Draw(Graphics g)
        {
            Rectangle EllipseArea = IsCircle ? MakeCircle(Bounds) : Bounds;

            if (HasFill) 
            {
                using (Brush brush = new SolidBrush(MyColor))
                {
                    g.FillEllipse(brush, EllipseArea);
                }
            }

            using (Pen pen = new Pen(MyColor, MyStrokeWidth))
            {
                g.DrawEllipse(pen, EllipseArea);
            }

        }
    }

    internal class PieShape : EllipseShape
    {
        public float StartAngle { get; set; } = 0;
        public float SweepAngle { get; set; } = 90;

        public override void Draw(Graphics g)
        {
            Rectangle PieArea = IsCircle ? MakeCircle(Bounds) : Bounds;
            if (HasFill)
            {
                using (Brush brush = new SolidBrush(MyColor))
                {
                    g.FillPie(brush, PieArea, StartAngle, SweepAngle);
                }
            }

            using (Pen pen = new Pen(MyColor, MyStrokeWidth))
            {
                g.DrawPie(pen, PieArea, StartAngle, SweepAngle);
            }
        }
    }
}
