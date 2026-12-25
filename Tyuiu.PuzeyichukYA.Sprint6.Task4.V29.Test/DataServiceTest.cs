using Tyuiu.PuzeyichukYA.Sprint6.Task4.V29.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task4.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            double[] expected =
            {
                -32.26,
                -27.50,
                -22.80,
                -17.95,
                -12.97,
                -9.00,
                -0.31,
                3.77,
                8.57,
                13.42,
                18.28
            };

            double[] actual = ds.GetMassFunction(-5, 5);
 
            Assert.AreEqual(expected.Length, actual.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(
                    expected[i],
                    actual[i],
                    0.01,
                    "Ошибка в элементе массива с индексом " + i);
            }
        }

        [TestMethod]
        public void ValidGetMassFunctionSingleValue()
        {
            DataService ds = new DataService();

            double[] actual = ds.GetMassFunction(2, 2);
 
            Assert.AreEqual(1, actual.Length);
            Assert.AreEqual(3.77, actual[0], 0.01);
        }

        [TestMethod]
        public void ValidGetMassFunctionLength()
        {
            DataService ds = new DataService();

            double[] actual = ds.GetMassFunction(-5, 5);

            Assert.AreEqual(11, actual.Length);
        }
    }
}
