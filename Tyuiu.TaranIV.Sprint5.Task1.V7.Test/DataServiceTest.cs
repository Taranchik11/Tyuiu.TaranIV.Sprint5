using Tyuiu.TaranIV.Sprint5.Task1.V7.Lib;

namespace Tyuiu.TaranIV.Sprint5.Task1.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckExistsFile()
        {
            DataService ds = new DataService();
            int x = -5;
            int y = 5;

            string actualPath = ds.SaveToFileTextData(x,y);
            bool fileExists = File.Exists(actualPath);

            Assert.IsTrue(fileExists, "Файл не был создан по указанному пути.");
        }
    }
}
