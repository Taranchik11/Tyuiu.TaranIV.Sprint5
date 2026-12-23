using Tyuiu.TaranIV.Sprint5.Task4.V15.Lib;
using System.Text;
using System.IO;
using System.Threading.Tasks;

Console.Title = "Спринт #5 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Чтение данных из текстового файла                                 *");
Console.WriteLine("* Задание #5.4                                                            *");
Console.WriteLine("* Вариант #15                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Прочитать значение из файла и подставить вместо Х в формуле             *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");


DataService ds = new DataService();

string path = Path.Combine(@"C:\DataSprint5", "InPutDataFileTask4V15.txt");
string strX = File.ReadAllText(path);
int x = Convert.ToInt32(strX);
double res = ds.LoadFromDataFile(path);


Console.WriteLine($"Данные находятся в данном файле: {path}");
Console.WriteLine($"X = {x}");

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine($"Результат вычислений формулы: {res}");

Console.ReadKey();