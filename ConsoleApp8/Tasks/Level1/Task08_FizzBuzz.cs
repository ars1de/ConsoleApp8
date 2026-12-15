using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 8. FizzBuzz от 1 до 100.
/// </summary>
[TaskInfo(
    "FizzBuzz 1–100",
    "Вывести числа от 1 до 100 с заменами Fizz, Buzz и FizzBuzz.",
    "Кратно 3 — Fizz",
    "Кратно 5 — Buzz",
    "Кратно 15 — FizzBuzz",
    "Сначала проверять кратность 15, затем 3 и 5")]
public class Task08_FizzBuzz : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "FizzBuzz 1–100";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Вывести числа от 1 до 100 с заменами Fizz, Buzz и FizzBuzz.";

    /// <summary>
    /// Требования к выполнению задания.
    /// </summary>
    public string[] Requirements =>
    [
        "Кратно 3 — Fizz",
        "Кратно 5 — Buzz",
        "Кратно 15 — FizzBuzz",
        "Сначала проверять кратность 15"
    ];

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        for (int i = 1; i <= 100; i++)
        {
            if (i % 15 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (i % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine(i);
            }
        }
    }
}



