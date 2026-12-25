using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.PuzeyichukYA.Sprint6.Task5.V20.Lib;
using System;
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
                File.WriteAllText(path, "2 4.12345 -6.56789 7");

                DataService ds = new DataService();

                double[] result = ds.LoadFromDataFile(path);

                double[] expected = { 2, 4.123, -6.568, 7 };

                CollectionAssert.AreEqual(expected, result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}