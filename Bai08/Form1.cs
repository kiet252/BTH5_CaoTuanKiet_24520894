using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai08
{
    public partial class Form1 : Form
    {
        private int centerX, centerY;
        private float radius = 150;
        private DateTime currentTime = DateTime.Now;
        private ClockHands clockHands;

        private float bigDotSize = 12f;
        private float smallDotSize = 4f;
        public Form1()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            InitializeComponent();
            InitializeClockHands();
        }

        private void InitializeClockHands()
        {
            clockHands = new ClockHands();

            //Màu kim đồng hồ
            clockHands.HourHandColor = Color.White;
            clockHands.MinuteHandColor = Color.White;
            clockHands.SecondHandColor = Color.White;

            //Chiều rộng kim đồng hồ
            clockHands.HourHandWidth = 8f;
            clockHands.MinuteHandWidth = 6f;
            clockHands.SecondHandWidth = 2f;

            //Chiều dài kim đồng hồ (Theo phần trăm bán kính)
            clockHands.HourHandLength = 0.5f;
            clockHands.MinuteHandLength = 0.75f;
            clockHands.SecondHandLength = 0.85f;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            centerX = this.ClientSize.Width / 2;
            centerY = this.ClientSize.Height / 2;
            radius = Math.Min(centerX, centerY) * 0.8f;

            DrawClock(e.Graphics);

            clockHands.Draw(e.Graphics, currentTime, centerX, centerY, radius);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }

        private void DrawClock(Graphics g)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            //Vẽ tất cả 60 điểm trên đồng hồ
            for (int minuteMark = 0; minuteMark < 60; minuteMark++)
            {
                // Chỉnh hướng
                float angle = (minuteMark - 15) * 6 * (float)Math.PI / 180;
                float x = centerX + radius * (float)Math.Cos(angle);
                float y = centerY + radius * (float)Math.Sin(angle);

                // Kiểm tra xem thời gian hiện tại phải là điểm phút không
                if (minuteMark % 5 == 0)
                {
                    //Điểm hiện tại là điểm tiếng
                    using (Brush brush = new SolidBrush(Color.White))
                    {
                        g.FillEllipse(brush, x - bigDotSize / 2, y - bigDotSize / 2, bigDotSize, bigDotSize);
                    }
                }
                else
                {
                    //Điểm hiện tại là điểm phút
                    using (Brush brush = new SolidBrush(Color.White))
                    {
                        g.FillEllipse(brush, x - smallDotSize / 2, y - smallDotSize / 2, smallDotSize, smallDotSize);
                    }
                }
            }
        }

        private void timerGetCurrentTime_Tick(object sender, EventArgs e)
        {
            currentTime = DateTime.Now;

            this.Invalidate();
        }
    }
}
