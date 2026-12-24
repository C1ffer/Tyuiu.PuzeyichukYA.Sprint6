using Tyuiu.PuzeyichukYA.Sprint6.Task1.V12.Lib;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task1.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            double[] wait = { -15.44, -10.93, -7.22, -5.04, 0, -0.3, 2.57, 6.4, 10.04, 12.72, 14.68 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}