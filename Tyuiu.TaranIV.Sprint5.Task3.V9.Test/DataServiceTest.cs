using Tyuiu.TaranIV.Sprint5.Task3.V9.Lib;

namespace Tyuiu.TaranIV.Sprint5.Task3.V9.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();

            int x = 3;

            string res = ds.SaveToFileTextData(x);
            bool fileExists = File.Exists(res);
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}
