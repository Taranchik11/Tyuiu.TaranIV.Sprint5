using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.TaranIV.Sprint5.Task6.V14.Lib
{
    public class DataService : ISprint5Task6V14
    {
        public int LoadFromDataFile(string path)
        {
            int count = 0;
            string content = File.ReadAllText(path);


            foreach (char c in content) 
            {
                if (char.IsPunctuation(c)) 
                { 
                    count ++;
                }
            }

            //using (StreamReader reader = new StreamReader(path)) 
            //{
            //    string line;
            //    while ((line = reader.ReadLine()) != null) 
            //    {
            //        for (int i = 0; i < line.Length; i++)
            //        {
            //            if (line[])
            //            {

            //            }
            //        }
            //    }
            //}

            
            return count;
        }
    }
}
