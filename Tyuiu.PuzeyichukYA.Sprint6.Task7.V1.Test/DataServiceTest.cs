using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.PuzeyichukYA.Sprint6.Task7.V1.Lib;
using System.IO;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task7.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void GetMatrix_ReplaceNegativeValuesInSecondColumn()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "4,-5,7\n2,-8,3\n6,9,1\n"
                );

                DataService ds = new DataService();

                int[,] result = ds.GetMatrix(path);

                int[,] expected =
                {
                    { 4, 1, 7 },
                    { 2, 1, 3 },
                    { 6, 9, 1 }
                };

                Assert.AreEqual(
                    expected.GetLength(0),
                    result.GetLength(0)
                );

                Assert.AreEqual(
                    expected.GetLength(1),
                    result.GetLength(1)
                );

                for (int i = 0; i < expected.GetLength(0); i++)
                {
                    for (int j = 0; j < expected.GetLength(1); j++)
                    {
                        Assert.AreEqual(
                            expected[i, j],
                            result[i, j]
                        );
                    }
                }
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void GetMatrix_KeepPositiveValues()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "1,5,3\n4,8,2\n"
                );

                DataService ds = new DataService();

                int[,] result = ds.GetMatrix(path);

                Assert.AreEqual(5, result[0, 1]);
                Assert.AreEqual(8, result[1, 1]);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
