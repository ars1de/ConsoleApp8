using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;


[TaskInfo(
    "Чётность числа (два способа)",
    "Определить, является ли введённое число чётным.",
    "Первый способ: использовать оператор % 2 == 0",
    "Второй способ: использовать тернарный оператор ? :",
    "Оформить оба способа отдельными методами")]
public class Task04_EvenNumber : ITask
{
   
    public string Title => "Чётность числа (два способа)";


    public string Description =>
        "Определить, является ли введённое число чётным.";

 
    public string[] Requirements =>
    [
        "Использовать % 2 == 0",
        "Использовать тернарный оператор ? :",
        "Создать два отдельных метода"
    ];


    public void Run()
    {
        Console.Write("Введите целое число: ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Ошибка: введено некорректное число.");
            return;
        }

        bool firstResult = IsEven(number);
        string secondResult = IsEvenTernary(number);

        Console.WriteLine();
        Console.WriteLine("Способ 1 (через % 2):");

        Console.WriteLine(firstResult
            ? "Число чётное."
            : "Число нечётное.");

        Console.WriteLine();
        Console.WriteLine("Способ 2 (через тернарный оператор):");
        Console.WriteLine(secondResult);
    }


    private static bool IsEven(int number)
    {
        return number % 2 == 0;
    }


    private static string IsEvenTernary(int number)
    {
        return number % 2 == 0
            ? "Число чётное."
            : "Число нечётное.";
    }
}



