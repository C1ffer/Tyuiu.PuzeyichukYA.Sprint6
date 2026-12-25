
using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.PuzeyichukYA.Sprint6.Task6.V21.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task6.V21
{
    public partial class FormMain : Form
    {
        private string filePath_PYA = string.Empty;

        private readonly DataService ds = new DataService();

        public FormMain()
        {
            InitializeComponent();

            this.Text =
                "Спринт 6 | Таск 6 | Вариант 21 | Пузейчук Я.А.";

            openFileDialog_PYA.Filter =
                "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            openFileDialog_PYA.Title = "Выберите текстовый файл";

            openFileDialog_PYA.InitialDirectory =
                @"C:\Users\Asus\source\repos\Tyuiu.PuzeyichukYA.Sprint6";

            openFileDialog_PYA.FileName =
                "InPutDataFileTask6V21.txt";

            buttonOpenFile_PYA.Click += buttonOpenFile_PYA_Click;
            buttonExecute_PYA.Click += buttonExecute_PYA_Click;
        }

        private void buttonOpenFile_PYA_Click(
            object? sender, EventArgs e)
        {
            if (openFileDialog_PYA.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    filePath_PYA = openFileDialog_PYA.FileName;

                    textBoxIn_PYA.Text =
                        File.ReadAllText(filePath_PYA);

                    textBoxOut_PYA.Clear();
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
                MessageBox.Show(
                    "Сначала выберите файл!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                textBoxOut_PYA.Text =
                    ds.CollectTextFromFile(filePath_PYA);

                if (string.IsNullOrEmpty(textBoxOut_PYA.Text))
                {
                    MessageBox.Show(
                        "Слова со строчной буквой g не найдены.",
                        "Результат",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка обработки файла: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
