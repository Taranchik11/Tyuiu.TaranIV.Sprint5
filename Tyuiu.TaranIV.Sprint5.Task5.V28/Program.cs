using Tyuiu.TaranIV.Sprint5.Task5.V28.Lib;

Console.Title = "Спринт #5 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Чтение набора данных из текстового файла                          *");
Console.WriteLine("* Задание #5.5                                                            *");
Console.WriteLine("* Вариант #28                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Найти факториал наименьшего положительного целого числа,                *");
Console.WriteLine("* которое делится на 5, в файле.                                          *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds =  new DataService();
string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask5V28.txt");

string[] lines = File.ReadAllLines(path);
double[] arr = new double[lines.Length];
double res = ds.LoadFromDataFile(path);


for (int i = 0; i < lines.Length; i++)
{
    arr[i] = Convert.ToDouble(lines[i]);
}

Console.WriteLine($"Данные находятся в данном файле: {path}");
Console.WriteLine("");
Console.WriteLine("Файл содержит следующие данные: ");

for (int i = 0; i < arr.Length; i++) 
{
    Console.WriteLine(arr[i]);
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("Факториал наименьшего числа: ");

Console.WriteLine(res);



