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

namespace Лаба_6
{
    public partial class Form1 : Form
    {
        private int[,] matrix;
        private int rows, cols;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out rows) || !int.TryParse(textBox2.Text, out cols))
            {
                MessageBox.Show("Введите корректные значения для количества строк и столбцов.", "Ошибка");
                return;
            }

            if (rows <= 0 || cols <= 0)
            {
                MessageBox.Show("Количество строк и столбцов должно быть больше нуля.", "Ошибка");
                return;
            }

            matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = random.Next(-10, 11); 
                }
            }
            dgvMatrix.RowCount = rows;
            dgvMatrix.ColumnCount = cols;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dgvMatrix[i, j].Value = matrix[i, j];
                }
            }
            dgvMatrix.AutoResizeColumns();
            textBox1.Enabled = false;
            textBox2.Enabled = false;
            button1.Enabled = false;
            EnableTaskCheckboxes(rows == 5 && cols == 5);
        }
        private void EnableTaskCheckboxes(bool enable)
        {
            checkBox1.Enabled = enable;
            checkBox2.Enabled = enable;
            checkBox3.Enabled = enable;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Сначала создайте матрицу.", "Ошибка");
                return;
            }

            if (checkBox1.Checked)
            {
                CalculateAndDisplayTaskA();
            }

            if (checkBox2.Checked)
            {
                CalculateAndDisplayTaskB();
            }

            if (checkBox3.Checked)
            {
                CalculateAndDisplayTaskC();
            }
        }
        private void CalculateAndDisplayTaskA()
        {
            long product = 1;
            bool found = false;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (matrix[i, j] < 0 && matrix[i, j] % 2 != 0)
                    {
                        product *= matrix[i, j];
                        found = true;
                    }
                }
            }
            if (found)
            {
                textBox3.Text = product.ToString(); 
            }
            else
            {
                textBox3.Text = "Нет подходящих элементов"; 
            }
        }

        private void CalculateAndDisplayTaskB()
        {
            int sum = 0;
            for (int i = 0; i < 5; i++)
            {
                if (matrix[i, i] % 2 == 0)
                {
                    sum += matrix[i, i];
                }
            }
            textBox4.Text = sum.ToString();  
        }

        private void CalculateAndDisplayTaskC()
        {
            int oddCount = 0;
            int negativeCount = 0;
            for (int i = 0; i < 5; i++)
            {
                if (matrix[i, 2] % 2 != 0)
                {
                    oddCount++;
                }
            }
            for (int j = 0; j < 5; j++)
            {
                if (matrix[2, j] < 0)
                {
                    negativeCount++;
                }
            }

            long product = (long)oddCount * negativeCount;
            textBox5.Text = product.ToString();
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}