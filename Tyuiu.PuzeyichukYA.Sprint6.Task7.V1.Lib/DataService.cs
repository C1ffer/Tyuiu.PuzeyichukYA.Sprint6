
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task7.V1.Lib
{
    public class DataService : ISprint6Task7V1
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            List<int[]> rows = new List<int[]>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] numbers = line.Split(
                    new char[] { ',', ';', '\t', ' ' },
                    StringSplitOptions.RemoveEmptyEntries
                );

                int[] row = new int[numbers.Length];

                for (int j = 0; j < numbers.Length; j++)
                {
                    row[j] = int.Parse(
                        numbers[j],
                        CultureInfo.InvariantCulture
                    );
                }

                rows.Add(row);
            }

            if (rows.Count == 0)
            {
                throw new InvalidDataException("Файл пуст.");
            }

            int columnCount = rows[0].Length;

            if (columnCount < 2)
            {
                throw new InvalidDataException(
                    "В матрице должно быть минимум два столбца."
                );
            }

            foreach (int[] row in rows)
            {
                if (row.Length != columnCount)
                {
                    throw new InvalidDataException(
                        "Количество столбцов в строках различается."
                    );
                }
            }

            int[,] matrix = new int[rows.Count, columnCount];

            for (int i = 0; i < rows.Count; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    matrix[i, j] = rows[i][j];
                }
            }

            // Изменяем отрицательные значения второго столбца
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, 1] < 0)
                {
                    matrix[i, 1] = 1;
                }
            }

            return matrix;
        }
    }
}
