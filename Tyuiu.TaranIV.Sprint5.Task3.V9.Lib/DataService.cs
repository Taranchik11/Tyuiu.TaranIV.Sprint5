using tyuiu.cources.programming.interfaces.Sprint5;
using System.Text;
using System.IO;
using System.Threading.Tasks;


namespace Tyuiu.TaranIV.Sprint5.Task3.V9.Lib
{
    public class DataService : ISprint5Task3V5
    {
        public string SaveToFileTextData(int x)
        {
            string tempDir = Path.GetTempPath();

            string fileName = "OutPutFileTask3.bin";
            string path = Path.Combine(tempDir, fileName);

            double result = (Math.Pow(x, 3)) / (Math.Pow(x, 2) - 1);

            result = Math.Round(result, 3);

            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.OpenOrCreate), Encoding.UTF8)) 
            { 
                writer.Write(BitConverter.GetBytes(result));
            }

                return path;
        }
    }
}
