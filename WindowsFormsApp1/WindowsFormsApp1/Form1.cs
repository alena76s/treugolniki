using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

          private void button1_Click(object sender, EventArgs e)
          {
                bool isParsedA = int.TryParse(TextBox1.Text, out int a);
                bool isParsedB = int.TryParse(TextBox2.Text, out int b);
                bool isParsedC = int.TryParse(TextBox3.Text, out int c);

            if (!isParsedA || !isParsedB || !isParsedC || a <= 0 || b <= 0 || c <= 0)
            {
                MessageBox.Show("Ошибка. Можно вводить только положительные числа", " ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if ((a + b <= c) || (a + c <= b) || (b + c <= a))
            {
                MessageBox.Show("Треугольника с такими сторонами нет.", " ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string result;

            if (a == b && b == c)
            {
                result = "Это равносторонний треугольник.";
            }

            else if (a == b || b == c || a == c)
            {
                result = "Это равнобедренный треугольник.";
            }

            else
            {
                result = "Это разносторонний треугольник.";
            }


            MessageBox.Show(result, "Результат проверки", MessageBoxButtons.OK, MessageBoxIcon.Information);
        
          }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
