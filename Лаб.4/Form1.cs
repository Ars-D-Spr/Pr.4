using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лаб._4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string function = listBox1.SelectedItem.ToString();
            double result = 0;
            if (!double.TryParse(textBox1.Text, out double x)) //Объявление переменной Х и проверка на правильность ввода
            {
                textBox2.Text = "Ошибка ввода";
                return; // Прерываем выполнение
            }
            switch (function)//Выбор функции для расчета 
            {
                case "Тангенс":
                    result = Math.Tan(x);
                    textBox2.Text = result.ToString();//Вывод результата
                    break;
                case "Синус":
                    result = Math.Sin(x);
                    textBox2.Text = result.ToString();//Вывод результата
                    break;
                case "Логарифм":
                    if (x <= 0) 
                    {
                        string y = "Логорифм может быть только <0";
                        textBox2.Text = y;
                        break;
                    }
                    result = Math.Log(x);
                    textBox2.Text = result.ToString();//Вывод результата
                    break;
            } 
        }
    }
}
