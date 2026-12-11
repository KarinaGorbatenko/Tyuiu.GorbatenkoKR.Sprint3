using Tyuiu.GorbatenkoKR.Sprint3.Task3.V4.Lib;
// See https://aka.ms/new-console-template for more information


class Program
{
    static void Main(string[] args)
    {
        DataService ds = new DataService();

        Console.Title = "Спринт #3 | Выполнила: Горбатенко К. Р. | ИСПБ-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3                                                               *");
        Console.WriteLine("* Тема: Оператор цикла foreach                                            *");
        Console.WriteLine("* Задание #3.3                                                            *");
        Console.WriteLine("* Вариант #4                                                              *");
        Console.WriteLine("* Выполнила: Горбатенко К. Р. | ИСПБ-26-1                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* УСЛОВИЕ:                                                                *");
        Console.WriteLine("* Используя цикл foreach удалить из строки все буквы j                    *");
        Console.WriteLine("* в строке: plkjjdw cvjkl                                                 *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
        Console.WriteLine("***************************************************************************");

        string str = "plkjjdw cvjkl";
        char item = 'j';
        Console.WriteLine($"* Исходная строка: {str}                                                  *");
        Console.WriteLine($"* Символ для удаления: {item}                                             *");

        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
        Console.WriteLine("***************************************************************************");

        
        Console.WriteLine(ds.DeleteCharInString(str, item));

        Console.ReadLine();
    }
}