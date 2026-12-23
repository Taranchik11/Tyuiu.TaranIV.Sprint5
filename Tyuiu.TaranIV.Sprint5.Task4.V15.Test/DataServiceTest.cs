using Tyuiu.TaranIV.Sprint5.Task4.V15.Lib;
using System;
using System.IO;

namespace Tyuiu.TaranIV.Sprint5.Task4.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V15.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileexists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileexists);
        }
    }
}
