using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai11
{
    internal abstract class Shape
    {
        public Color StrokeColor { get; set; }
        public int StrokeWidth { get; set; }
        public DashStyle StrokeStyle { get; set; }
        public Form1.BrushType FillBrushType { get; set; }
        public Color FillColor1 { get; set; }
        public Color FillColor2 { get; set; }
        public HatchStyle HatchStyle { get; set; } = HatchStyle.Horizontal;
        public Bitmap TextureImage { get; set; } = null;
        public abstract void Draw(Graphics g);
        protected Brush CreateFillBrush(Rectangle Bounds)
        {
            if (Bounds.Width <= 0 || Bounds.Height <= 0)
            {
                return new SolidBrush(FillColor1);
            }

            switch (FillBrushType)
            {
                case Form1.BrushType.SolidBrush:
                    return new SolidBrush(FillColor1);
                case Form1.BrushType.HatchBrush:
                    return new HatchBrush(HatchStyle, FillColor1, FillColor2);
                case Form1.BrushType.LinearGradientBrush:
                    return new LinearGradientBrush(Bounds, FillColor1, FillColor2, LinearGradientMode.Vertical);
                case Form1.BrushType.TextureBrush:
                    if (TextureImage != null) return new TextureBrush(TextureImage);
                    return new SolidBrush(FillColor1);
                default:
                    return new SolidBrush(FillColor1);
            }
        }
    }

    internal class LineShape : Shape
    {
        public Point Start { get; set; }
        public Point End { get; set; }

        public override void Draw(Graphics g)
        {
            using (Pen pen = new Pen(StrokeColor, StrokeWidth))
            {
                pen.DashStyle = StrokeStyle;
                g.DrawLine(pen, Start, End);
            }
        }
    }

    internal class RectangleShape : Shape 
    {
        public Rectangle Bounds { get; set; }
        public bool IsSquare { get; set; }
        public bool HasFill { get; set; }

        private Rectangle MakeSquare(Rectangle rect)
        {
            int size = Math.Min(rect.Width, rect.Height);
            return new Rectangle(rect.X, rect.Y, size, size);
        }
        public override void Draw(Graphics g)
        {
            Rectangle rectArea = IsSquare ? MakeSquare(Bounds) : Bounds;

            if (HasFill && FillBrushType != Form1.BrushType.None)
            {
                using (Brush brush = CreateFillBrush(rectArea)) g.FillRectangle(brush, rectArea);
            }

            using (Pen pen = new Pen(StrokeColor, StrokeWidth))
            {
                pen.DashStyle = StrokeStyle;

                g.DrawRectangle(pen, rectArea);
            }
        }
    }

    internal class EllipseShape : Shape 
    {
        public Rectangle Bounds { get; set; }
        public bool IsCircle { get; set; }
        public bool HasFill { get; set; }
        private Rectangle MakeCircle(Rectangle ellipse)
        {
            int size = Math.Min(ellipse.Width, ellipse.Height);
            return new Rectangle(ellipse.X, ellipse.Y, size, size);
        }

        public override void Draw(Graphics g)
        {
            Rectangle EllipseArea = IsCircle ? MakeCircle(Bounds) : Bounds;

            if (HasFill && FillBrushType != Form1.BrushType.None)
            {
                using (Brush brush = CreateFillBrush(EllipseArea)) g.FillEllipse(brush, EllipseArea);
            }

            using (Pen pen = new Pen(StrokeColor, StrokeWidth))
            {
                pen.DashStyle = StrokeStyle;

                g.DrawEllipse(pen, EllipseArea);
            }
        }
    }

}
