using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 6. Сумма цифр числа двумя способами.
/// </summary>
[TaskInfo(
    "Сумма цифр числа",
    "Найти сумму цифр введённого числа двумя способами: через строку и арифметически.",
    "Первый способ — преобразовать число в строку и пройти по символам",
    "Второй способ — использовать цикл while и остаток от деления",
    "Для отрицательных чисел использовать модуль")]
public class Task06_SumOfDigits : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Сумма цифр числа";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Найти сумму цифр введённого числа двумя способами.";

    /// <summary>
    /// Требования к заданию.
    /// </summary>
    public string[] Requirements =>
    [
        "Решить задачу через строку",
        "Решить задачу арифметически через while",
        "Оформить оба способа отдельными методами",
        "Для отрицательных чисел использовать модуль"
    ];

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        Console.Write("Введите целое число: ");

        if (!long.TryParse(Console.ReadLine(), out long number))
        {
            Console.WriteLine("Ошибка: введено некорректное число.");
            return;
        }

        long result1 = SumDigitsByString(number);
        long result2 = SumDigitsByArithmetic(number);

        Console.WriteLine();
        Console.WriteLine($"Способ 1 (через строку): {result1}");
        Console.WriteLine($"Способ 2 (арифметический): {result2}");
    }

    /// <summary>
    /// Находит сумму цифр числа через строку.
    /// </summary>
    private static long SumDigitsByString(long number)
    {
        string numberText = Math.Abs(number).ToString();
        long sum = 0;

        for (int i = 0; i < numberText.Length; i++)
        {
            sum += int.Parse(numberText[i].ToString());
        }

        return sum;
    }

    /// <summary>
    /// Находит сумму цифр числа арифметическим способом.
    /// </summary>
    private static long SumDigitsByArithmetic(long number)
    {
        long n = Math.Abs(number);
        long sum = 0;

        while (n > 0)
        {
            sum += n % 10;
            n /= 10;
        }

        return sum;
    }
}



