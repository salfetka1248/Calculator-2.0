using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        float num = 0;
        float ans = 0;
        int count = 0;
        bool isNewOperation = false;

        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0"; // Инициализация
        }

        // Обработчик для цифровых кнопок
        private void AddDigit(int digit)
        {
            if (textBox1.Text == "0" || isNewOperation)
            {
                textBox1.Text = digit.ToString();
                isNewOperation = false;
            }
            else
            {
                textBox1.Text += digit.ToString();
            }
        }

        // Цифровые кнопки
        private void oneButton_Click(object sender, EventArgs e)
        {
            AddDigit(1);
        }

        private void twoButton_Click(object sender, EventArgs e)
        {
            AddDigit(2);
        }

        private void threeButton_Click(object sender, EventArgs e)
        {
            AddDigit(3);
        }

        private void fourButton_Click(object sender, EventArgs e)
        {
            AddDigit(4);
        }

        private void fiveButton_Click(object sender, EventArgs e)
        {
            AddDigit(5);
        }

        private void sixButton_Click(object sender, EventArgs e)
        {
            AddDigit(6);
        }

        private void sevenButton_Click(object sender, EventArgs e)
        {
            AddDigit(7);
        }

        private void eightButton_Click(object sender, EventArgs e)
        {
            AddDigit(8);
        }

        private void nineButton_Click(object sender, EventArgs e)
        {
            AddDigit(9);
        }

        private void zeroButton_Click(object sender, EventArgs e)
        {
            AddDigit(0);
        }

        // Операции
        private void addButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    num = float.Parse(textBox1.Text);
                    count = 1; // сложение
                    isNewOperation = true;
                }
                catch
                {
                    textBox1.Text = "Ошибка";
                }
            }
        }

        private void subtrackButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    num = float.Parse(textBox1.Text);
                    count = 2; // вычитание
                    isNewOperation = true;
                }
                catch
                {
                    textBox1.Text = "Ошибка";
                }
            }
        }

        private void multiplyButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    num = float.Parse(textBox1.Text);
                    count = 3; // умножение
                    isNewOperation = true;
                }
                catch
                {
                    textBox1.Text = "Ошибка";
                }
            }
        }

        private void divideButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                try
                {
                    num = float.Parse(textBox1.Text);
                    count = 4; // деление
                    isNewOperation = true;
                }
                catch
                {
                    textBox1.Text = "Ошибка";
                }
            }
        }

        private void equalsButton_Click(object sender, EventArgs e)
        {
            compute();
        }

        // Метод вычислений
        public void compute()
        {
            if (count == 0 || string.IsNullOrEmpty(textBox1.Text))
                return;

            try
            {
                float currentNum = float.Parse(textBox1.Text);

                switch (count)
                {
                    case 1: // сложение
                        ans = num + currentNum;
                        textBox1.Text = ans.ToString();
                        break;
                    case 2: // вычитание
                        ans = num - currentNum;
                        textBox1.Text = ans.ToString();
                        break;
                    case 3: // умножение
                        ans = num * currentNum;
                        textBox1.Text = ans.ToString();
                        break;
                    case 4: // деление
                        if (currentNum != 0)
                        {
                            ans = num / currentNum;
                            textBox1.Text = ans.ToString();
                        }
                        else
                        {
                            textBox1.Text = "Ошибка: деление на 0";
                        }
                        break;
                    default:
                        break;
                }

                // Подготовка для следующей операции
                num = ans;
                isNewOperation = true;
                count = 0; // сбрасываем операцию
            }
            catch (Exception ex)
            {
                textBox1.Text = "Ошибка";
            }
        }

        // Кнопка очистки
        private void clearButton_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            num = 0;
            ans = 0;
            count = 0;
            isNewOperation = false;
        }

        // Информация
        private void infoButton_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.Show();
        }

        // Выход
        private void exitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Опционально: кнопка для десятичной точки
        private void dotButton_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains(".") && !isNewOperation)
            {
                textBox1.Text += ".";
            }
            else if (isNewOperation)
            {
                textBox1.Text = "0.";
                isNewOperation = false;
            }
        }
    }
}