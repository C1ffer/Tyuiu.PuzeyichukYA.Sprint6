using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ScottPlot;
using Tyuiu.PuzeyichukYA.Sprint6.Task4.V29.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task4.V29
{
    public partial class FormMain : Form
    {
        private ScottPlot.WinForms.FormsPlot formsPlot_PYA;

        public FormMain()
        {
            InitializeComponent();

            // Создание области графика
            formsPlot_PYA = new ScottPlot.WinForms.FormsPlot();

            formsPlot_PYA.Location =
                new System.Drawing.Point(340, 80);

            formsPlot_PYA.Size =
                new System.Drawing.Size(620, 450);

            Controls.Add(formsPlot_PYA);
        }

        private void buttonDone_PYA_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                int startValue = -5;
                int stopValue = 5;

                double[] values =
                    ds.GetMassFunction(startValue, stopValue);

                double[] x = new double[values.Length];

                StringBuilder output = new StringBuilder();

                output.AppendLine("Таблица значений функции");
                output.AppendLine(
                    "F(x) = (2x - 3) / (cos(x) - 2x) + 5x - 6");
                output.AppendLine("--------------------------------");
                output.AppendLine("   X       F(X)");
                output.AppendLine("--------------------------------");

                for (int i = 0; i < values.Length; i++)
                {
                    x[i] = startValue + i;

                    output.AppendLine(
                        $"{x[i],5:F0}    {values[i],8:F2}");
                }

                // Вывод результатов в TextBox
                textBoxResult_PYA.Text = output.ToString();

                // Построение графика
                formsPlot_PYA.Plot.Clear();

                formsPlot_PYA.Plot.Add.Scatter(x, values);

                formsPlot_PYA.Plot.Title("График функции F(x)");
                formsPlot_PYA.Plot.XLabel("X");
                formsPlot_PYA.Plot.YLabel("F(X)");

                formsPlot_PYA.Refresh();

                // Сохранение результатов в файл
                string path = Path.Combine(
                    Application.StartupPath,
                    "OutPutFileTask4V29.txt");

                File.WriteAllText(
                    path,
                    output.ToString(),
                    Encoding.UTF8);

                MessageBox.Show(
                    "Вычисления выполнены успешно!\n\n" +
                    "Файл сохранён:\n" + path,
                    "Результат",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка: " + ex.Message,
                    "Ошибка выполнения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}