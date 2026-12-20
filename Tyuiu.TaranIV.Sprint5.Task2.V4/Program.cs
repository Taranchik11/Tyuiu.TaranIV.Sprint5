using Tyuiu.TaranIV.Sprint5.Task2.V4.Lib;

Console.Title = "Спринт #5 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #5                                                               *");
Console.WriteLine("* Тема: Класс File. Запись структурированных данных в текстовый файл      *");
Console.WriteLine("* Задание #5.2                                                            *");
Console.WriteLine("* Вариант #4                                                              *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Заменить положительные элементы массива на 1, отрицательные на 0.       *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();

int rows = 3;
int columns = 3;

int[,] mtrx = new int[rows,columns];

for (int i = 0; i < rows; i++) 
{
    for (int j = 0; j < columns; j++) 
    {
        Console.WriteLine($"Введите значение {i}{j} элемента матрицы: ");
        mtrx[i,j] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

string res = ds.SaveToFileTextData(mtrx);

Console.WriteLine("Ваша видоизмененная матрица: ");

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < columns; j++)
    {
        Console.Write($"{mtrx[i,j]}\t");

    }
    Console.WriteLine();
}

Console.ReadKey();