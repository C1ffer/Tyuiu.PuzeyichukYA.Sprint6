using System;
using System.IO;
using System.Globalization;
using System.Windows.Forms;
using Tyuiu.PuzeyichukYA.Sprint6.Task7.V1.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task7.V1
{
    public partial class FormMain : Form
    {
        private string filePath_PYA = string.Empty;

        private int[,]? resultMatrix_PYA;

        private readonly DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();

            this.Text =
                "Спринт 6 | Таск 7 | Вариант 1 | Пузейчук Я.А.";

            openFileDialog_PYA.Filter =
                "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            openFileDialog_PYA.Title = "Выберите CSV файл";

            saveFileDialog_PYA.Filter =
                "CSV файлы (*.csv)|*.csv";

            saveFileDialog_PYA.Title = "Сохранить результат";

            saveFileDialog_PYA.FileName =
                "OutPutFileTask7.csv";
        }

        private string[] SplitLine(string line)
        {
            return line.Split(
                new char[] { ',', ';', '\t', ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );
        }

        private void buttonOpenFile_PYA_Click(
            object? sender, EventArgs e)
        {
            if (openFileDialog_PYA.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    filePath_PYA = openFileDialog_PYA.FileName;

                    dataGridViewIn_PYA.Rows.Clear();
                    dataGridViewIn_PYA.Columns.Clear();

                    string[] lines = File.ReadAllLines(filePath_PYA);

                    int columnCount = -1;

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        string[] values = SplitLine(line);

                        if (columnCount == -1)
                        {
                            columnCount = values.Length;

                            for (int i = 0; i < columnCount; i++)
                            {
                                dataGridViewIn_PYA.Columns.Add(
                                    "Column" + i,
                                    "Столбец " + (i + 1)
                                );
                            }
                        }

                        if (values.Length != columnCount)
                        {
                            throw new InvalidDataException(
                                "Количество столбцов различается."
                            );
                        }

                        dataGridViewIn_PYA.Rows.Add(values);
                    }

                    dataGridViewOut_PYA.Rows.Clear();
                    dataGridViewOut_PYA.Columns.Clear();

                    resultMatrix_PYA = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка при открытии файла: " + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void buttonExecute_PYA_Click(
            object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath_PYA))
            {
                MessageBox.Show("Сначала откройте CSV файл!");

                return;
            }

            try
            {
                resultMatrix_PYA = ds.GetMatrix(filePath_PYA);

                dataGridViewOut_PYA.Rows.Clear();
                dataGridViewOut_PYA.Columns.Clear();

                int rows = resultMatrix_PYA.GetLength(0);
                int columns = resultMatrix_PYA.GetLength(1);

                for (int j = 0; j < columns; j++)
                {
                    dataGridViewOut_PYA.Columns.Add(
                        "Column" + j,
                        "Столбец " + (j + 1)
                    );
                }

                for (int i = 0; i < rows; i++)
                {
                    object[] values = new object[columns];

                    for (int j = 0; j < columns; j++)
                    {
                        values[j] = resultMatrix_PYA[i, j];
                    }

                    dataGridViewOut_PYA.Rows.Add(values);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка обработки матрицы: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonSaveFile_PYA_Click(
            object? sender, EventArgs e)
        {
            if (resultMatrix_PYA == null)
            {
                MessageBox.Show("Сначала выполните обработку матрицы!");

                return;
            }

            if (saveFileDialog_PYA.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int rows = resultMatrix_PYA.GetLength(0);
                    int columns = resultMatrix_PYA.GetLength(1);

                    string[] lines = new string[rows];

                    for (int i = 0; i < rows; i++)
                    {
                        string[] values = new string[columns];

                        for (int j = 0; j < columns; j++)
                        {
                            values[j] = resultMatrix_PYA[i, j].ToString(
                                CultureInfo.InvariantCulture
                            );
                        }

                        lines[i] = string.Join(",", values);
                    }

                    File.WriteAllLines(
                        saveFileDialog_PYA.FileName,
                        lines
                    );

                    MessageBox.Show(
                        "Файл успешно сохранён!",
                        "Сохранение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка сохранения: " + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void labelOut_PYA_Click(object sender, EventArgs e)
        {

        }
    }
}
