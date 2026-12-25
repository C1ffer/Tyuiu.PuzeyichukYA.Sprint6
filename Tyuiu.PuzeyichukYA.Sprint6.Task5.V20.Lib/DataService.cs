using System.Globalization;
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

            double[] result = numbers.Select(x =>
            {
                double value;

                if (!double.TryParse(x, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out value) &&
                    !double.TryParse(x, NumberStyles.Float,
                    CultureInfo.GetCultureInfo("ru-RU"), out value))
                {
                    throw new FormatException("Неверный формат числа: " + x);
                }

                return Math.Round(value, 3);
            }).ToArray();

            return result;
        }
    }
}