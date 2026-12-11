using Tyuiu.GorbatenkoKR.Sprint3.Task5.V30.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3                                                               *");
        Console.WriteLine("* Тема: Вложенные циклы                                                   *");
        Console.WriteLine("* Задание #3.5                                                            *");
        Console.WriteLine("* Вариант #30                                                             *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Написать программу, которая вычисляет значение функции:                 *");
        Console.WriteLine("* y = сумма(i=1..3) сумма(k=1..11) (x^3 - k) + x при X=2                   *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");

        int x = 2;
        int startValue1 = 1;
        int stopValue1 = 3;
        int startValue2 = 1;
        int stopValue2 = 11;

        Console.WriteLine($"* X = {x}                                                                   *");
        Console.WriteLine($"* Начало внешнего цикла i = {startValue1}                                         *");
        Console.WriteLine($"* Конец внешнего цикла i = {stopValue1}                                          *");
        Console.WriteLine($"* Начало внутреннего цикла k = {startValue2}                                      *");
        Console.WriteLine($"* Конец внутреннего цикла k = {stopValue2}                                       *");

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        Console.WriteLine(ds.GetSumSumSeries(x, startValue1, startValue2, stopValue1, stopValue2));

        Console.ReadLine();
    }
}