using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.PuzeyichukYA.Sprint6.Task5.V20.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task5.V20
{
    public partial class FormMain : Form
    {
        DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();

            // Создание столбца таблицы
            dataGridViewResult_PYA.Columns.Clear();

            dataGridViewResult_PYA.Columns.Add(
                "ColumnNumber_PYA",
                "Число, кратное 2"
            );

            dataGridViewResult_PYA.AllowUserToAddRows = false;
            dataGridViewResult_PYA.ReadOnly = true;
        }

        private void buttonDone_PYA_Click(object sender, EventArgs e)
        {
            string path = @"C:\Users\Asus\source\repos\Tyuiu.PuzeyichukYA.Sprint6\InPutDataFileTask5V20.txt";

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден!");
                return;
            }

            try
            {
                double[] numbers = ds.LoadFromDataFile(path);

                // Очищаем только строки, столбец сохраняем
                dataGridViewResult_PYA.Rows.Clear();

                chartResult_PYA.Series.Clear();
                chartResult_PYA.ChartAreas.Clear();
                chartResult_PYA.ChartAreas.Add(new ChartArea("MainArea"));

                Series series = chartResult_PYA.Series.Add("Числа, кратные 2");
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;

                int count = 0;

                foreach (double value in numbers)
                {
                    if (Math.Abs(value / 2 - Math.Round(value / 2)) < 0.000000001)
                    {
                        dataGridViewResult_PYA.Rows.Add(
                            value.ToString("F3", CultureInfo.InvariantCulture)
                        );

                        series.Points.AddXY(count + 1, value);
                        count++;
                    }
                }

                if (count == 0)
                {
                    MessageBox.Show("В файле нет чисел, кратных 2.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void dataGridViewResult_PYA_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}