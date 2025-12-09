using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai10
{
    public partial class Form1 : Form
    {
        bool IsDrawing = false;
        private Point StartPoint;
        private Point CurrentPoint;
        private List<Line> Lines = new List<Line>();

        private int CurrentWidth = 8;
        private DashStyle CurrentDashStyle;
        private DashCap CurrentDashCap;
        private LineCap CurrentStartCap;
        private LineCap CurrentEndCap;
        private LineJoin CurrentLineJoin;

        public Form1()
        {
            InitializeComponent();
            SetDoubleBuffered(panelDrawArea);
        }

        private void SetDoubleBuffered(Control control)
        {
            System.Reflection.PropertyInfo property = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            property.SetValue(control, true, null);
        }

        private void panelDrawArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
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

                panelDrawArea.Invalidate();
            }
        }

        private void panelDrawArea_MouseUp(object sender, MouseEventArgs e)
        {
            if (IsDrawing && e.Button == MouseButtons.Left)
            {
                IsDrawing = false;

                Line line = new Line(
                    StartPoint,
                    e.Location,
                    Color.Red,
                    CurrentWidth,
                    CurrentDashStyle,
                    CurrentStartCap,
                    CurrentEndCap,
                    CurrentLineJoin,
                    CurrentDashCap
                );

                Lines.Add(line);

                panelDrawArea.Invalidate();
            }
        }
        private void DrawLine(Graphics g, Line line)
        {
            using (Pen pen = new Pen(line.MyColor, line.MyWidth))
            {
                pen.DashStyle = line.MyDashStyle;
                pen.StartCap = line.MyStartCap;
                pen.EndCap = line.MyEndCap;
                pen.LineJoin = line.MyLineJoin;
                pen.DashCap = line.MyDashCap;

                g.DrawLine(pen, line.StartPoint, line.EndPoint);
            }
        }
        private void panelDrawArea_Paint(object sender, PaintEventArgs e)
        {
            foreach (Line line in Lines)
            {
                DrawLine(e.Graphics, line);
            }

            if (IsDrawing)
            {
                Line PreviewLine = new Line(
                    StartPoint,
                    CurrentPoint,
                    Color.FromArgb(50, 255, 0, 0),
                    CurrentWidth,
                    CurrentDashStyle,
                    CurrentStartCap,
                    CurrentEndCap,
                    CurrentLineJoin,
                    CurrentDashCap
                );

                DrawLine(e.Graphics, PreviewLine);
            }
        }

        private void comboBoxDashStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxDashStyle.SelectedIndex)
            {
                case 0:
                    CurrentDashStyle = DashStyle.Solid;
                    break;
                case 1:
                    CurrentDashStyle = DashStyle.Dash;
                    break;
                case 2:
                    CurrentDashStyle = DashStyle.Dot;
                    break;
                case 3:
                    CurrentDashStyle = DashStyle.DashDot;
                    break;
                case 4:
                    CurrentDashStyle = DashStyle.DashDotDot;
                    break;
                case 5:
                    CurrentDashStyle = DashStyle.Custom;
                    break;
                default:
                    CurrentDashStyle = DashStyle.Solid;
                    break;
            }
        }

        private void comboBoxWidth_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxWidth.SelectedIndex)
            {
                case 0:
                    CurrentWidth = 8;
                    break;
                case 1:
                    CurrentWidth = 9;
                    break;
                case 2:
                    CurrentWidth = 10;
                    break;
                case 3:
                    CurrentWidth = 11;
                    break;
                case 4:
                    CurrentWidth = 12;
                    break;
                case 5:
                    CurrentWidth = 13;
                    break;
                case 6:
                    CurrentWidth = 14;
                    break;
                case 7:
                    CurrentWidth = 15;
                    break;
                case 8:
                    CurrentWidth = 16;
                    break;
                case 9:
                    CurrentWidth = 17;
                    break;
                case 10:
                    CurrentWidth = 18;
                    break;
                case 11:
                    CurrentWidth = 19;
                    break;
                case 12:
                    CurrentWidth = 20;
                    break;
                default:
                    CurrentWidth = 8;
                    break;
            }
        }

        private void comboBoxLineJoin_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxLineJoin.SelectedIndex)
            {
                case 0:
                    CurrentLineJoin = LineJoin.Bevel;
                    break;
                case 1:
                    CurrentLineJoin = LineJoin.Round;
                    break;
                case 2:
                    CurrentLineJoin = LineJoin.Miter;
                    break;
                default:
                    CurrentLineJoin = LineJoin.Bevel;
                    break;
            }
        }

        private void comboBoxDashCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxDashCap.SelectedIndex)
            {
                case 0:
                    CurrentDashCap = DashCap.Flat;
                    break; 
                case 1:
                    CurrentDashCap = DashCap.Round;
                    break; 
                case 2:
                    CurrentDashCap = DashCap.Triangle;
                    break;
                default:
                    CurrentDashCap = DashCap.Flat;
                    break;
            }
        }

        private void comboBoxStartCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxStartCap.SelectedIndex)
            {
                case 0:
                    CurrentStartCap = LineCap.Flat;
                    break;
                case 1:
                    CurrentStartCap = LineCap.Round;
                    break;
                case 2:
                    CurrentStartCap = LineCap.Square;
                    break;
                case 3:
                    CurrentStartCap = LineCap.Triangle;
                    break;
                case 4:
                    CurrentStartCap = LineCap.ArrowAnchor;
                    break;
                case 5:
                    CurrentStartCap = LineCap.DiamondAnchor;
                    break;
                default:
                    CurrentStartCap = LineCap.Flat;
                    break;
            }
        }

        private void comboBoxEndCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBoxEndCap.SelectedIndex)
            {
                case 0:
                    CurrentEndCap = LineCap.Flat;
                    break;
                case 1:
                    CurrentEndCap = LineCap.Round;
                    break;
                case 2:
                    CurrentEndCap = LineCap.Square;
                    break;
                case 3:
                    CurrentEndCap = LineCap.Triangle;
                    break;
                case 4:
                    CurrentEndCap = LineCap.ArrowAnchor;
                    break;
                case 5:
                    CurrentEndCap = LineCap.DiamondAnchor;
                    break;
                default:
                    CurrentEndCap = LineCap.Flat;
                    break;
            }
        }
    }
}
