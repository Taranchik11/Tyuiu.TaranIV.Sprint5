using tyuiu.cources.programming.interfaces.Sprint5;
using System.IO;


namespace Tyuiu.TaranIV.Sprint5.Task0.V16.Lib
{
    public class DataService : ISprint5Task0V16
    {
        public string SaveToFileTextData(int x)
        {
            string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask0.txt";

            double result = ((2 * Math.Pow(x, 2) - 1) / (Math.Sqrt(Math.Pow(x, 2) - 2)));

            result = Math.Round(result, 3);

            File.WriteAllText(path, Convert.ToString(result));

            return path;
        }
    }
}
