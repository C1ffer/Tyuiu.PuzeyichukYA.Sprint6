using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PuzeyichukYA.Sprint6.Task3.V18.Lib
{
    public class DataService : ISprint6Task3V18
    {
        public int[,] Calculate(int[,] matrix)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[3, j] % 2 == 0)
                {
                    matrix[3, j] = 0;
                }
            }

            return matrix;
        }
    }
}