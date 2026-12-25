using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.PuzeyichukYA.Sprint6.Task5.V20.Lib;
using System.IO;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task5.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "-17 0 12 -14,32 5 -7,84 35 0 -7"
                );

                DataService ds = new DataService();

                double[] result = ds.LoadFromDataFile(path);

                double[] expected = { 0.0, 12.0, 0.0 };

                CollectionAssert.AreEqual(expected, result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}