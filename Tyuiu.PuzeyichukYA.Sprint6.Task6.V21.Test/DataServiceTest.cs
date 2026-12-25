
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.PuzeyichukYA.Sprint6.Task6.V21.Lib;
using System.IO;

namespace Tyuiu.PuzeyichukYA.Sprint6.Task6.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CollectTextFromFile_ValidData()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "Green grass grows in the garden. A big dog runs. Cats are sleeping."
                );

                DataService ds = new DataService();

                string result = ds.CollectTextFromFile(path);

                string expected =
                    "grass grows garden big dog sleeping";

                Assert.AreEqual(expected, result);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void CollectTextFromFile_LowercaseGOnly()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "nXkwQYzgZ LlckTwkpaAGTvLPc XcNHugFmbsRgVVfsgHNGuUC"
                );

                DataService ds = new DataService();

                string result = ds.CollectTextFromFile(path);

                string expected =
                    "nXkwQYzgZ XcNHugFmbsRgVVfsgHNGuUC";

                Assert.AreEqual(expected, result);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void CollectTextFromFile_NoLowercaseG()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(
                    path,
                    "Green GARDEN BIG HELLO WORLD"
                );

                DataService ds = new DataService();

                string result = ds.CollectTextFromFile(path);

                Assert.AreEqual("", result);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void CollectTextFromFile_EmptyFile()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "");

                DataService ds = new DataService();

                string result = ds.CollectTextFromFile(path);

                Assert.AreEqual("", result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
