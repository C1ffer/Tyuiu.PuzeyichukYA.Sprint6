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
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { -32.26, -27.5, -22.8, -17.95, -12.97, -9, -0.31, 3.77, 8.57, 13.42, 18.28 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
