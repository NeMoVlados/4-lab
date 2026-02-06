using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _4_лабб
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            // Пытаемся получить число из TextBox
            if (!double.TryParse(textBox1.Text, out double inputValue))
            {
                textBox2.Text = "Введите число";
                return;
            }

            string selectedFunction = listBox1.SelectedItem.ToString();
            double result = 0;

          
                switch (selectedFunction)
                {
                    case "Тангенс":
                        result = Math.Tan(inputValue);
                        break;
                    case "Синус":
                        result = Math.Sin(inputValue);
                        break;
                    case "Логарифм":
                        if (inputValue <= 0)
                            throw new ArgumentException("Логарифм определен только для положительных чисел");
                        result = Math.Log(inputValue); // натуральный логарифм
                        break;
                    default:
                        textBox2.Text = "Неизвестная функция";
                        return;
                }

                // Выводим результат с округлением
                textBox2.Text = Math.Round(result, 6).ToString();
            
           
        }
    }
}
