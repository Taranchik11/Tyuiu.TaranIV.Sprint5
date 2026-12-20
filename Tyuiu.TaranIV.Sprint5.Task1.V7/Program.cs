using Tyuiu.TaranIV.Sprint5.Task1.V7.Lib;

Console.Title = "Спринт #5 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
Console.WriteLine("* Задание #5.1                                                            *");
Console.WriteLine("* Вариант #7                                                              *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Произвести табулирование от -5 до 5                                      *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

int startValue = -5;
int endValue = 5;

DataService ds = new DataService();

Console.WriteLine($"начало: {startValue}");
Console.WriteLine($"конец: {endValue}");

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

string result = ds.SaveToFileTextData(startValue, endValue);
string[] lines = File.ReadAllLines(result);

Console.WriteLine($"Результат записан в файл: {result}");

for (int i = 0; i < lines.Length; i++) 
{ 
    Console.WriteLine($"{lines[i]}\n\t");
}

Console.ReadKey();