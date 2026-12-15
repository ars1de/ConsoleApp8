using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 3. Калькулятор с обработкой деления на ноль.
/// </summary>
[TaskInfo(
    "Калькулятор с делением на ноль",
    "Создать простой калькулятор с обработкой деления на ноль.",
    "Получить от пользователя два числа",
    "Выполнить сложение, вычитание, умножение и деление",
    "Обработать попытку деления на ноль")]
public class Task03_DivisionCalculator : ITask
{
    public string Title => "Калькулятор с делением на ноль";

    public string Description =>
        "Создать простой калькулятор с обработкой деления на ноль.";

    public string[] Requirements =>
    [
        "Получить от пользователя два числа",
        "Выполнить сложение, вычитание, умножение и деление",
        "Обработать попытку деления на ноль"
    ];

    public void Run()
    {
        Console.Write("Введите первое число: ");

        if (!double.TryParse(Console.ReadLine(), out double firstNumber))
        {
            Console.WriteLine("Ошибка: введено некорректное число.");
            return;
        }

        Console.Write("Введите второе число: ");

        if (!double.TryParse(Console.ReadLine(), out double secondNumber))
        {
            Console.WriteLine("Ошибка: введено некорректное число.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Сложение: {firstNumber + secondNumber}");
        Console.WriteLine($"Вычитание: {firstNumber - secondNumber}");
        Console.WriteLine($"Умножение: {firstNumber * secondNumber}");

        if (secondNumber == 0)
        {
            Console.WriteLine("Деление: ошибка! На ноль делить нельзя.");
        }
        else
        {
            Console.WriteLine($"Деление: {firstNumber / secondNumber}");
        }
    }
}




