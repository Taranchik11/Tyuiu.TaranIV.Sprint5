using Tyuiu.TaranIV.Sprint5.Task3.V9.Lib;
using System.Text;
using System.IO;
using System.Threading.Tasks;


Console.Title = "Спринт #5 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл                     *");
Console.WriteLine("* Задание #5.3                                                            *");
Console.WriteLine("* Вариант #9                                                              *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Вычислить выражение при x = 3,вывести в консоль и записать в бинарный файл *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");


int x = 3;

DataService ds = new DataService();

Console.WriteLine($"X = {x}");

double result = (Math.Pow(x, 3)) / (Math.Pow(x, 2) - 1);
result = Math.Round(result, 3);

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

string res = ds.SaveToFileTextData(x);

Console.WriteLine($"Файл: {res}");
Console.WriteLine("Создан!");

Console.WriteLine($"Результат выражения: {result}");