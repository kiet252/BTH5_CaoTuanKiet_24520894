using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai08
{
    internal class ClockHands
    {
        public Color HourHandColor { get; set; } = Color.White;
        public Color MinuteHandColor { get; set; } = Color.White;
        public Color SecondHandColor { get; set; } = Color.White;


        public float HourHandLength { get; set; } = 0.5f; 
        public float MinuteHandLength { get; set; } = 0.7f;
        public float SecondHandLength { get; set; } = 0.8f;


        public float HourHandWidth { get; set; } = 6f;
        public float MinuteHandWidth { get; set; } = 4f;
        public float SecondHandWidth { get; set; } = 2f;

        public ClockHands() { }

        public void Draw(Graphics g, DateTime time, int centerX, int centerY, float clockRadius)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float hourAngle = CalculateHourAngle(time);
            float minuteAngle = CalculateMinuteAngle(time);
            float secondAngle = CalculateSecondAngle(time);

            DrawHand(g, secondAngle, SecondHandLength, clockRadius,
                    SecondHandWidth, SecondHandColor, centerX, centerY);

            DrawHand(g, minuteAngle, MinuteHandLength, clockRadius,
                    MinuteHandWidth, MinuteHandColor, centerX, centerY);

            DrawHand(g, hourAngle, HourHandLength, clockRadius,
                    HourHandWidth, HourHandColor, centerX, centerY);
        }

        private float CalculateHourAngle(DateTime time)
        {
            float hour = time.Hour % 12;
            return (hour * 30 + time.Minute * 0.5f - 90) * (float)Math.PI / 180;
        }

        private float CalculateMinuteAngle(DateTime time)
        {
            return (time.Minute * 6 + time.Second * 0.1f - 90) * (float)Math.PI / 180;
        }

        private float CalculateSecondAngle(DateTime time)
        {
            return (time.Second * 6 - 90) * (float)Math.PI / 180;
        }

        private void DrawHand(Graphics g, float angle, float lengthPercentage, float clockRadius, float width, Color color, int centerX, int centerY)
        {
            float handLength = clockRadius * lengthPercentage;
            float endX = centerX + handLength * (float)Math.Cos(angle);
            float endY = centerY + handLength * (float)Math.Sin(angle);

            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                g.DrawLine(pen, centerX, centerY, endX, endY);
            }
        }

    }
}
