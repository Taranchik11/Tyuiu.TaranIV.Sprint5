using tyuiu.cources.programming.interfaces.Sprint5;

using System;
using System.Globalization; // Добавьте это для безопасного перевода чисел в строку
using System.IO;

namespace Tyuiu.TaranIV.Sprint5.Task0.V16.Lib
{
    public class DataService : ISprint5Task0V16
    {
        public string SaveToFileTextData(int x)
        {
            // 1. Получаем путь к папке
            string tempDir = Path.GetTempPath();

            // 2. Формируем путь к конкретному файлу
            string fileName = "OutPutFileTask0.txt"; // Имя файла (можно взять из задания)
            string path = Path.Combine(tempDir, fileName);

            // 3. Считаем результат
            double result = ((2 * Math.Pow(x, 2) - 1) / (Math.Sqrt(Math.Pow(x, 2) - 2)));
            result = Math.Round(result, 3);

            // 4. Записываем текст в файл
            // Используем InvariantCulture, чтобы десятичным разделителем была точка, а не запятая
            File.WriteAllText(path, result.ToString(CultureInfo.InvariantCulture));

            // 5. Возвращаем путь к созданному файлу (чтобы тест мог его проверить)
            return path;
        }
    }
}