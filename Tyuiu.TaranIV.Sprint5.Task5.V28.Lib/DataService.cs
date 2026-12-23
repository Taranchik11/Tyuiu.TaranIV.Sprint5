using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.TaranIV.Sprint5.Task5.V28.Lib
{
    public class DataService : ISprint5Task5V28
    {
        public double LoadFromDataFile(string path)
        {
            double factorial = 1;
            int min = int.MaxValue;

            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (int.TryParse(line, out int number))
                    {
                        if (number > 0 && number % 5 == 0 && number < min)
                        {
                            min = number;
                        }
                    }
                }
            }

            if (min == int.MaxValue)
            {
                return 0;
            }

            for (int i = 1; i <= min; i++)
            {
                factorial *= i;
            }

            return factorial;
        }
    }
}
