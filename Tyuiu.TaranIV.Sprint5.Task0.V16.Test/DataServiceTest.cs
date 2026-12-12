using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.TaranIV.Sprint5.Task0.V16.Lib;

namespace Tyuiu.TaranIV.Sprint5.Task0.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            DataService ds = new DataService();
            int x = 3;

            // 1. Вызываем метод, который должен создать файл и вернуть путь к нему
            string actualPath = ds.SaveToFileTextData(x);

            // 2. Проверяем, что файл реально создался по этому пути
            bool fileExists = File.Exists(actualPath);

            // 3. Делаем проверку (Assert)
            Assert.IsTrue(fileExists, "Файл не был создан по указанному пути.");
        }
    }
}