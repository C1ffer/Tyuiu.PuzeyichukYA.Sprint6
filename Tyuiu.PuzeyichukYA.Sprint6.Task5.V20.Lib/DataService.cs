using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task5.V20.Lib
{
    public class DataService : ISprint6Task5V20
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);

            string[] numbers = text.Split(
                new char[] { ' ', '\t', '\r', '\n', ';' },
                StringSplitOptions.RemoveEmptyEntries
            );

            List<double> result = new List<double>();

            foreach (string number in numbers)
            {
                double value;

                if (!double.TryParse(number, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out value) &&
                    !double.TryParse(number, NumberStyles.Float,
                    CultureInfo.GetCultureInfo("ru-RU"), out value))
                {
                    throw new FormatException(
                        "Неверный формат числа: " + number
                    );
                }

                // Оставляем только числа, кратные 2
                if (Math.Abs(value / 2.0 -
                    Math.Round(value / 2.0)) < 0.000000001)
                {
                    result.Add(Math.Round(value, 3));
                }
            }

            return result.ToArray();
        }
    }
}