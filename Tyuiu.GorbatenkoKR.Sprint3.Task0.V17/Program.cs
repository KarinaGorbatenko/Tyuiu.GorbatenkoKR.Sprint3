using Tyuiu.GorbatenkoKR.Sprint3.Task0.V17.Lib;
// See https://aka.ms/new-console-template for more information
namespace Tyuiu.GorbatenkoKR.Sprint3.Task0.V17;
internal class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #3 | Задание #3.0";

        Console.WriteLine("******************************************************************");
        Console.WriteLine("* Спринт #3");
        Console.WriteLine("* Тема: Оператор цикла for");
        Console.WriteLine("* Задание #3.0");
        Console.WriteLine("* Вариант 17");
        Console.WriteLine("* Выполнила: ГОРБАТЕНКО К. Р.");
        Console.WriteLine("******************************************************************");
        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Написать программу, которая вычисляет сумму ряда");
        Console.WriteLine("* S = Sum(cos(i) * 1/2), где i от 1 до 10");
        Console.WriteLine("******************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("* Начальное значение: 1");
        Console.WriteLine("* Конечное значение: 10");
        Console.WriteLine("******************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:");
        Console.WriteLine("******************************************************************");

        Console.WriteLine(ds.GetSumSeries(1, 10));

        Console.WriteLine("******************************************************************");

        Console.ReadKey();
    }
}
