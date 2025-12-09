using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai10
{
    public class Line
    {
        public Point StartPoint { get; set; }
        public Point EndPoint { get; set; }
        public Color MyColor { get; set; }
        public float MyWidth { get; set; }
        public DashStyle MyDashStyle { get; set; }
        public LineCap MyStartCap { get; set; }
        public LineCap MyEndCap { get; set; }
        public LineJoin MyLineJoin { get; set; }
        public DashCap MyDashCap { get; set; }


        public Line(Point startPoint, Point endPoint, Color myColor, float myWidth, DashStyle myDashStyle, LineCap myStartCap, LineCap myEndCap, LineJoin myLineJoin, DashCap myDashCap)
        {
            StartPoint = startPoint;
            EndPoint = endPoint;
            MyColor = myColor;
            MyWidth = myWidth;
            MyDashStyle = myDashStyle;
            MyStartCap = myStartCap;
            MyEndCap = myEndCap;
            MyLineJoin = myLineJoin;
            MyDashCap = myDashCap;
        }
    }
}
