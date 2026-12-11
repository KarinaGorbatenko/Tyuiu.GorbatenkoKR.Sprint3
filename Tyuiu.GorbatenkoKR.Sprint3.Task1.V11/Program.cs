using Tyuiu.GorbatenkoKR.Sprint3.Task1.V11.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #3 | Задание #3.1";

        Console.WriteLine("****************************************************************");
        Console.WriteLine("* Спринт #3                                                    *");
        Console.WriteLine("* Тема: Оператор цикла while                                   *");
        Console.WriteLine("* Задание #3.1                                                 *");
        Console.WriteLine("* Вариант #11                                                  *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р.                                  *");
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* УСЛОВИЕ:");
        Console.WriteLine("* Вычислить произведение ряда при a = 0.75");
        Console.WriteLine("* P = произведение (a^k + 1/2), k от 1 до 14");
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:");
        Console.WriteLine("* a = 0.75");
        Console.WriteLine("* Начальное значение = 1");
        Console.WriteLine("* Конечное значение = 14");
        Console.WriteLine("****************************************************************");

        Console.WriteLine("* РЕЗУЛЬТАТ:");

        double result = ds.GetMultiplySeries(0.75, 1, 14);

        Console.WriteLine("* P = " + result);

        Console.WriteLine("****************************************************************");

        Console.ReadKey();
    }
}