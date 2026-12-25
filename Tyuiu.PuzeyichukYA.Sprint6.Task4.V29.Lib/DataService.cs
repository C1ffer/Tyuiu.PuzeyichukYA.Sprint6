using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PuzeyichukYA.Sprint6.Task4.V29.Lib
{
    public class DataService : ISprint6Task4V29
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] values = new double[length];

            for (int i = 0; i < length; i++)
            {
                double x = startValue + i;
                double denominator = Math.Cos(x) - 2 * x;

                if (Math.Abs(denominator) < 1e-10)
                {
                    values[i] = 0;
                }
                else
                {
                    double result = (2 * x - 3) / denominator + 5 * x - 6;
                    values[i] = Math.Round(result, 2);
                }
            }

            return values;
        }
    }
}