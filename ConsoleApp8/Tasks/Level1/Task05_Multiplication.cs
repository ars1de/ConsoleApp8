using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 5. Таблица умножения 10 на 10.
/// </summary>
[TaskInfo(
    "Таблица умножения 10×10",
    "Вывести таблицу умножения от 1 до 10.",
    "Использовать вложенные циклы for",
    "Выровнять столбцы таблицы")]
public class Task05_MultiplicationTable : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Таблица умножения 10×10";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Вывести таблицу умножения от 1 до 10.";

    /// <summary>
    /// Требования к заданию.
    /// </summary>
    public string[] Requirements =>
    [
        "Использовать вложенные циклы for",
        "Выровнять столбцы таблицы"
    ];

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        Console.WriteLine("ТАБЛИЦА УМНОЖЕНИЯ 10×10");
        Console.WriteLine();

        Console.Write("    ");

        for (int column = 1; column <= 10; column++)
        {
            Console.Write($"{column,4}");
        }

        Console.WriteLine();
        Console.WriteLine(new string('-', 44));

        for (int row = 1; row <= 10; row++)
        {
            Console.Write($"{row,3} |");

            for (int column = 1; column <= 10; column++)
            {
                Console.Write($"{row * column,4}");
            }

            Console.WriteLine();
        }
    }
}


