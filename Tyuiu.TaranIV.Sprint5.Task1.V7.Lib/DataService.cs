using tyuiu.cources.programming.interfaces.Sprint5;

using System.IO;

namespace Tyuiu.TaranIV.Sprint5.Task1.V7.Lib
{
    public class DataService : ISprint5Task1V7
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string folder = Path.GetTempPath();
            string file = Path.Combine(folder, "OutPutFileTask1.txt");

            FileInfo fileInfo = new FileInfo(file);
            bool fileExists = fileInfo.Exists;

            if (fileExists)
            {
                File.Delete(file);
            }

            double result;
            string str;

            for (int x = startValue; x <= stopValue; x++)
            {
                result = (Math.Sin(x)) / (x + 1.2) - Math.Sin(x) * 2 - 2 * x;

                if (double.IsNaN(result) || double.IsInfinity(result))
                {
                    result = 0;
                }

                str = Convert.ToString(Math.Round(result, 2));

                if (x != stopValue)
                {
                    File.AppendAllText(file, str + Environment.NewLine);
                }
                else
                {
                    File.AppendAllText(file, str);
                }
                
            }

            return file;
        }
    }
}
