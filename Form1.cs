using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDK0702Task1Forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click_1(object sender, EventArgs e)
        {
            // Очистка списка логов
            lstDebug.Items.Clear();

            try
            {
                // Точка останова 1 - Начало вычислений
                lstDebug.Items.Add("=== Точка останова 1: Начало вычислений ===");

                // Получение значений из текстовых полей
                double a = Convert.ToDouble(txtBase.Text);
                double b = Convert.ToDouble(txtSide.Text);
                double h = Convert.ToDouble(txtHeight.Text);

                // Точка останова 2 - После ввода данных
                lstDebug.Items.Add($"=== Точка останова 2: Введенные данные ===");
                lstDebug.Items.Add($"Основание (a): {a}");
                lstDebug.Items.Add($"Боковая сторона (b): {b}");
                lstDebug.Items.Add($"Высота (h): {h}");

                // Проверка корректности данных
                if (a <= 0 || b <= 0 || h <= 0)
                {
                    MessageBox.Show("Все значения должны быть положительными!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Вычисления
                double perimeter = CalculatePerimeter(a, b);
                double area = CalculateArea(a, h);

                // Точка останова 3 - После вычислений
                lstDebug.Items.Add($"=== Точка останова 3: Результаты вычислений ===");
                lstDebug.Items.Add($"Периметр = {perimeter:F2}");
                lstDebug.Items.Add($"Площадь = {area:F2}");

                // Вывод результатов
                lblPerimeter.Text = $"Периметр: {perimeter:F2}";
                lblArea.Text = $"Площадь: {area:F2}";

                // Дополнительная проверка
                if (h > b)
                {
                    lstDebug.Items.Add("ПРЕДУПРЕЖДЕНИЕ: Высота больше боковой стороны!");
                }

                lstDebug.Items.Add("=== Вычисления завершены ===");
            }
            catch (FormatException)
            {
                MessageBox.Show("Введите корректные числовые значения!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnClear_Click_1(object sender, EventArgs e)
        {
            // Очистка всех полей
            txtBase.Clear();
            txtSide.Clear();
            txtHeight.Clear();
            lblPerimeter.Text = "Периметр: ---";
            lblArea.Text = "Площадь: ---";
            lstDebug.Items.Clear();

            // Возврат фокуса на первое поле
            txtBase.Focus();
        }

        /// Вычисление периметра параллелограмма
        private double CalculatePerimeter(double baseLength, double sideLength)
        {
            return 2 * (baseLength + sideLength);
        }

        /// Вычисление площади параллелограмма
        private double CalculateArea(double baseLength, double height)
        {
            return baseLength * height;
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // Точка останова 0 - Загрузка формы
            lstDebug.Items.Add("=== Форма загружена, ожидание ввода данных ===");
        }

        
    }
}
