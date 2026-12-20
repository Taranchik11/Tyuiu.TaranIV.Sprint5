using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.TaranIV.Sprint5.Task2.V4.Lib
{
    public class DataService : ISprint5Task2V4
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string folder = Path.GetTempPath();
            string file = Path.Combine(folder, "OutPutFileTask2.csv");

            FileInfo fileinfo = new FileInfo(file);
            bool fileExists = fileinfo.Exists;

            if (fileExists) 
            {
                File.Delete(file);
            }

            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            for (int i = 0; i < rows; i++) 
            {
                for (int j = 0; j < columns; j++) 
                {
                    if (matrix[i,j] > 0)
                    {
                        matrix[i, j] = 1;

                    }
                    if (matrix[i, j] < 0)
                    {
                        matrix[i, j] = 0;

                    }
                }
            }

            string str = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                    {
                        str = str + matrix[i, j] + ";";
                    }
                    else 
                    {
                        str = str + matrix[i, j];
                    }
                }

                if (i != rows - 1)
                {
                    File.AppendAllText(file, str + Environment.NewLine);
                }
                else 
                {
                    File.AppendAllText(file, str);
                }

                str = "";
            }



            return file;
        }
    }
}
