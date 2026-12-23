using Tyuiu.TaranIV.Sprint5.Task6.V14.Lib;

Console.Title = "Спринт #5 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Обработка текстовых файлов                                        *");
Console.WriteLine("* Задание #5.6                                                            *");
Console.WriteLine("* Вариант #14                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Найти количество знаков препинания в заданной строке, в файле.          *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds  = new DataService();
string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask6V14.txt");
int res = ds.LoadFromDataFile(path);
string content = File.ReadAllText(path);

Console.WriteLine($"Данные с файла: {content}");

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine($"Количество знаков препинаний: {res}");
