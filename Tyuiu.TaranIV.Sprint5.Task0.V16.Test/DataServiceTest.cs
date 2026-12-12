using Tyuiu.TaranIV.Sprint5.Task0.V16.Lib;
using System.IO;

namespace Tyuiu.TaranIV.Sprint5.Task0.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(@"C:\Users\Иван\source\repos\Tyuiu.TaranIV.Sprint5\Tyuiu.TaranIV.Sprint5.Task0.V16\bin\Debug\net8.0\OutPutFileTask0.txt");
            FileInfo fileinfo = new FileInfo(path);
            bool fileExists = fileinfo.Exists;
            bool wait = true;

            DataService ds = new DataService();
            int x = 3;

            string res = ds.SaveToFileTextData(x);

            Assert.AreEqual(wait, fileExists);
        }
    }
}
