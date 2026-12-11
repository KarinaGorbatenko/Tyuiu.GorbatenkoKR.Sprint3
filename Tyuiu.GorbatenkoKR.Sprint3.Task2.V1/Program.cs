using Tyuiu.GorbatenkoKR.Sprint3.Task2.V1.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #3 | Задание #3.2";

        Console.WriteLine("****************************************************************");
        Console.WriteLine("* Спринт #3                                                    *");
        Console.WriteLine("* Тема: Оператор цикла do-while                                *");
        Console.WriteLine("* Задание #3.2                                                 *");
        Console.WriteLine("* Вариант #1                                                   *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р.                                  *");
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Вычислить сумму ряда:");
        Console.WriteLine("* S = sum(sin(i) * (1/2)^2), i от 1 до 10");
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("* startValue = 1");
        Console.WriteLine("* stopValue = 10");
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* РЕЗУЛЬТАТ:");

        Console.WriteLine("* S = " + ds.GetSumSeries(1, 10));

        Console.WriteLine("****************************************************************");

        Console.ReadKey();
    }
}