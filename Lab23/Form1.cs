using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Отримуємо коефіцієнт
            if (!double.TryParse(textBox1.Text, out double a))
            {
                MessageBox.Show("Будь ласка, введіть коректне число для 'a'");
                return;
            }

            Graphics g = pictureBox1.CreateGraphics();
            g.Clear(Color.White);

            int width = pictureBox1.Width;
            int height = pictureBox1.Height;
            int centerX = width / 2;
            int centerY = height / 2;
            int scale = 40; // Масштаб для візуалізації

            Pen axisPen = new Pen(Color.Black, 2);
            Pen graphPen = new Pen(Color.Blue, 2);

            // 1. Малюємо систему координат
            g.DrawLine(axisPen, 0, centerY, width, centerY); // Вісь X
            g.DrawLine(axisPen, centerX, 0, centerX, height); // Вісь Y

            // Написи осей
            g.DrawString("X", Font, Brushes.Black, width - 20, centerY + 5);
            g.DrawString("Y", Font, Brushes.Black, centerX + 5, 5);
            g.DrawString("0", Font, Brushes.Black, centerX + 5, centerY + 5);

            // 2. Побудова точок за параметричними рівняннями
            List<PointF> points = new List<PointF>();

            // Цикл по параметру t (наприклад, від -10 до 10)
            for (double t = -10; t <= 10; t += 0.01)
            {
                // Враховуємо область визначення
                if (Math.Abs(1 + Math.Pow(t, 3)) < 0.001) continue;

                double xVal = (3 * a * t) / (1 + Math.Pow(t, 3));
                double yVal = (3 * a * t * t) / (1 + Math.Pow(t, 2));

                // Перетворюємо в координати екрану (інвертуємо Y, бо в GUI він іде вниз)
                float screenX = (float)(centerX + xVal * scale);
                float screenY = (float)(centerY - yVal * scale);

                points.Add(new PointF(screenX, screenY));
            }

            // Малюємо графік, якщо є точки
            if (points.Count > 1)
            {
                // Малюємо по сегментах, щоб уникнути розривів при t = -1
                for (int i = 0; i < points.Count - 1; i++)
                {
                    // Перевірка на занадто великі стрибки (розрив функції)
                    if (Math.Abs(points[i].X - points[i + 1].X) < width)
                    {
                        g.DrawLine(graphPen, points[i], points[i + 1]);
                    }
                }
            }
        }
    }
}