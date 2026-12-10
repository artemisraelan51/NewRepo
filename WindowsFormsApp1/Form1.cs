using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox1.Text, out double radius) || radius <= 0)
            {
                MessageBox.Show("Введите корректный радиус круга.");
                return;
            }
            double circleArea = Math.PI * radius * radius;
            label5.Text = "Площадь круга: " + circleArea.ToString("F2");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox2.Text, out double width) || width <= 0 || !double.TryParse(textBox3.Text, out double height) || height <= 0)
            {
                MessageBox.Show("Введите корректные ширину и высоту прямоугольника.");
                return;
            }
            double rectangleArea = width * height;
            label6.Text= "Площадь Квадрта: " + rectangleArea.ToString("F2");
        }
    }
}
