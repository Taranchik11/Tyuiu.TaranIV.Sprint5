using tyuiu.cources.programming.interfaces.Sprint5;
using System.Globalization;

namespace Tyuiu.TaranIV.Sprint5.Task4.V15.Lib
{
    public class DataService : ISprint5Task4V15
    {

        public double LoadFromDataFile(string path)
        {
            string str = File.ReadAllText(path);
            double x = double.Parse(str.Replace(',', '.'), CultureInfo.InvariantCulture);

            double y = Math.Sin(x) + Math.Pow(x, 2) / 2;

            return Math.Round(y, 3);
        }
    }
}
