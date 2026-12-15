using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 9. Статистика массива.
/// </summary>
[TaskInfo(
    "Массивы: min/max/sum/avg",
    "Найти минимум, максимум, сумму и среднее значение массива.",
    "Создать массив из 20 случайных чисел от 1 до 100",
    "Не использовать LINQ и готовые методы Min, Max, Sum, Average",
    "Реализовать четыре отдельных метода",
    "Обработать пустой массив")]
public class Task09_ArrayStatistics : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Массивы: min/max/sum/avg";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Найти минимум, максимум, сумму и среднее значение массива.";

    /// <summary>
    /// Требования к выполнению задания.
    /// </summary>
    public string[] Requirements =>
    [
        "Создать массив из 20 случайных чисел от 1 до 100",
        "Не использовать LINQ",
        "Реализовать четыре отдельных метода",
        "Обработать пустой массив"
    ];

    /// <summary>
    /// Находит минимальный элемент массива.
    /// </summary>
    private static int FindMin(int[] numbers)
    {
        if (numbers.Length == 0)
            return 0;

        int min = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] < min)
                min = numbers[i];
        }

        return min;
    }

    /// <summary>
    /// Находит максимальный элемент массива.
    /// </summary>
    private static int FindMax(int[] numbers)
    {
        if (numbers.Length == 0)
            return 0;

        int max = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];
        }

        return max;
    }

    /// <summary>
    /// Находит сумму элементов массива.
    /// </summary>
    private static int FindSum(int[] numbers)
    {
        int sum = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
        }

        return sum;
    }

    /// <summary>
    /// Находит среднее значение элементов массива.
    /// </summary>
    private static double FindAverage(int[] numbers)
    {
        if (numbers.Length == 0)
            return 0;

        return (double)FindSum(numbers) / numbers.Length;
    }

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        Random random = new Random();
        int[] numbers = new int[20];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 101);
        }

        Console.WriteLine("Элементы массива:");

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i] + " ");
        }

        Console.WriteLine();
        Console.WriteLine();

        Console.WriteLine($"Минимум: {FindMin(numbers)}");
        Console.WriteLine($"Максимум: {FindMax(numbers)}");
        Console.WriteLine($"Сумма: {FindSum(numbers)}");
        Console.WriteLine($"Среднее: {FindAverage(numbers):F2}");

        int[] emptyArray = [];

        Console.WriteLine();
        Console.WriteLine("Проверка пустого массива:");
        Console.WriteLine($"Минимум: {FindMin(emptyArray)}");
        Console.WriteLine($"Максимум: {FindMax(emptyArray)}");
        Console.WriteLine($"Сумма: {FindSum(emptyArray)}");
        Console.WriteLine($"Среднее: {FindAverage(emptyArray):F2}");
    }
}


