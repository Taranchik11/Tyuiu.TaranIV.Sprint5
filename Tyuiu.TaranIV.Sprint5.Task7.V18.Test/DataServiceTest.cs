using Tyuiu.TaranIV.Sprint5.Task7.V18.Lib;

namespace Tyuiu.TaranIV.Sprint5.Task7.V18.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask7V18.txt");

            FileInfo fileInfo = new FileInfo(path);
            bool fileexists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileexists);
        }
    }
    
}
