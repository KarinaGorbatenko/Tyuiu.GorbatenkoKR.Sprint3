using Tyuiu.GorbatenkoKR.Sprint3.Task7.V10.Lib;
// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3                                                               *");
        Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
        Console.WriteLine("* Задание #3.7                                                            *");
        Console.WriteLine("* Вариант #10                                                             *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПб-26-1                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Написать программу, которая выводит таблицу значений функции:           *");
        Console.WriteLine("* F(x) = (5x + 2.5)/(sin(x) + 3) + 2x + cos(x)                            *");
        Console.WriteLine("* на заданном диапазоне [-5; 5] с шагом 1.                                *");
        Console.WriteLine("* При делении на ноль вернуть значение 0.                                 *");
        Console.WriteLine("* Значения округлить до двух знаков после запятой.                        *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("* Диапазон: [-5; 5]                                                       *");
        Console.WriteLine("* Шаг: 1                                                                  *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        int startValue = -5;
        int stopValue = 5;
        double[] result = ds.GetMassFunction(startValue, stopValue);

        Console.WriteLine("+----------+------------------+");
        Console.WriteLine("|    X     |      F(x)        |");
        Console.WriteLine("+----------+------------------+");

        for (int i = 0; i < result.Length; i++)
        {
            int x = startValue + i;
            Console.WriteLine($"| {x,8} | {result[i],16} |");
        }

        Console.WriteLine("+----------+------------------+");

        Console.ReadLine();
    }
}
