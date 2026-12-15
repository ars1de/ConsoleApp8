using System;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 2. Переменные примитивных типов.
/// </summary>
[TaskInfo(
    "Переменные примитивных типов",
    "Объявить переменные примитивных типов и вывести их значения и типы.",
    "Объявить переменные разных типов",
    "Для каждой переменной вывести значение и GetType().Name",
    "Для decimal использовать суффикс m, для float — f")]
public class Task02_PrimitiveTypes : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Переменные примитивных типов";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Объявить переменные примитивных типов и вывести их значения и типы.";

    /// <summary>
    /// Требования к заданию.
    /// </summary>
    public string[] Requirements =>
    [
        "Объявить int, long, double, float, decimal, bool, char и string",
        "Для каждой переменной вывести значение и GetType().Name",
        "Для decimal использовать суффикс m, для float — f"
    ];

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        int age = 20;
        long population = 8000000000L;
        double height = 177.5;
        float weight = 87.5f;
        decimal price = 199.99m;
        bool isStudent = true;
        char grade = 'A';
        string name = "Arseniy";

        Console.WriteLine("Переменные и их типы:");
        Console.WriteLine();

        Console.WriteLine($"age = {age} ({age.GetType().Name})");
        Console.WriteLine($"population = {population} ({population.GetType().Name})");
        Console.WriteLine($"height = {height} ({height.GetType().Name})");
        Console.WriteLine($"weight = {weight} ({weight.GetType().Name})");
        Console.WriteLine($"price = {price} ({price.GetType().Name})");
        Console.WriteLine($"isStudent = {isStudent} ({isStudent.GetType().Name})");
        Console.WriteLine($"grade = {grade} ({grade.GetType().Name})");
        Console.WriteLine($"name = {name} ({name.GetType().Name})");
    }
}



