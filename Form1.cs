using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab23
{
    public partial class Form1 : Form
    {
        double a = 5;

        public Form1()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
        }

        private void buttonDraw_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBoxA.Text, out a))
                this.Invalidate();
            else
                MessageBox.Show("Некоректне значення!");
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int centerX = ClientSize.Width / 2;
            int centerY = ClientSize.Height / 2;

            Pen axisPen = new Pen(Color.Black, 2);
            Pen graphPen = new Pen(Color.Blue, 2);
            Pen gridPen = new Pen(Color.LightGray, 1);

            Font font = new Font("Arial", 7);

            double scale = Math.Min(ClientSize.Width, ClientSize.Height) / 220.0;

            for (int xVal = -100; xVal <= 100; xVal += 10)
            {
                float x = (float)(centerX + xVal * scale);
                g.DrawLine(gridPen, x, 0, x, ClientSize.Height);
            }

            for (int yVal = -100; yVal <= 100; yVal += 10)
            {
                float y = (float)(centerY - yVal * scale);
                g.DrawLine(gridPen, 0, y, ClientSize.Width, y);
            }

            g.DrawLine(axisPen, 0, centerY, ClientSize.Width, centerY);
            g.DrawLine(axisPen, centerX, 0, centerX, ClientSize.Height);

            g.DrawString("X", this.Font, Brushes.Black, ClientSize.Width - 20, centerY - 20);
            g.DrawString("Y", this.Font, Brushes.Black, centerX + 5, 5);

            for (int xVal = -100; xVal <= 100; xVal += 20)
            {
                float x = (float)(centerX + xVal * scale);

                g.DrawLine(axisPen, x, centerY - 4, x, centerY + 4);

                if (xVal != 0)
                    g.DrawString(xVal.ToString(), font, Brushes.Black, x - 10, centerY + 5);
            }

            for (int yVal = -100; yVal <= 100; yVal += 20)
            {
                float y = (float)(centerY - yVal * scale);

                g.DrawLine(axisPen, centerX - 4, y, centerX + 4, y);

                if (yVal != 0)
                    g.DrawString(yVal.ToString(), font, Brushes.Black, centerX + 5, y - 7);
            }

            PointF? prev = null;

            for (double t = -10; t <= 10; t += 0.01)
            {
                double denom = 1 + Math.Pow(t, 3);

                if (Math.Abs(denom) < 0.0001)
                {
                    prev = null;
                    continue;
                }

                double x = (3 * a * t) / denom;
                double y = (3 * a * t * t) / denom;

                float drawX = (float)(centerX + x * scale);
                float drawY = (float)(centerY - y * scale);

                PointF current = new PointF(drawX, drawY);

                if (prev != null)
                    g.DrawLine(graphPen, prev.Value, current);

                prev = current;
            }
        }
    }
}