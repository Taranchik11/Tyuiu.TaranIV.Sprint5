using Tyuiu.TaranIV.Sprint5.Task2.V4.Lib;
using System.IO;


namespace Tyuiu.TaranIV.Sprint5.Task2.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            int[,] mtrx = new int[3, 3]
            { {5, -5, -6},

              {-5, 6, -7},

               {7, 3, 5} };

            string res = ds.SaveToFileTextData(mtrx);
            bool fileExists = File.Exists(res);
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}
