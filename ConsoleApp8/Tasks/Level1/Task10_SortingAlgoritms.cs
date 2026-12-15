using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;
using System.Diagnostics;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 10. Сортировка пузырьком и вставками.
/// </summary>
[TaskInfo(
    "Сортировка пузырьком + вставками",
    "Отсортировать массив двумя алгоритмами и сравнить время выполнения.",
    "Реализовать BubbleSort и InsertionSort отдельными методами",
    "Не использовать LINQ и Array.Sort",
    "Создать массив из 10 000 элементов",
    "Измерить время через Stopwatch",
    "Сравнить результаты сортировки")]
public class Task10_SortingAlgorithms : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Сортировка пузырьком + вставками";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Отсортировать массив двумя алгоритмами и сравнить время выполнения.";

    /// <summary>
    /// Требования к выполнению задания.
    /// </summary>
    public string[] Requirements =>
    [
        "Реализовать BubbleSort и InsertionSort отдельными методами",
        "Не использовать LINQ и Array.Sort",
        "Создать массив из 10 000 элементов",
        "Измерить время через Stopwatch",
        "Сравнить результаты сортировки"
    ];

    /// <summary>
    /// Сортирует массив методом пузырька.
    /// </summary>
    private static void BubbleSort(int[] numbers)
    {
        for (int i = 0; i < numbers.Length - 1; i++)
        {
            for (int j = 0; j < numbers.Length - 1 - i; j++)
            {
                if (numbers[j] > numbers[j + 1])
                {
                    int temp = numbers[j];
                    numbers[j] = numbers[j + 1];
                    numbers[j + 1] = temp;
                }
            }
        }
    }

    /// <summary>
    /// Сортирует массив методом вставок.
    /// </summary>
    private static void InsertionSort(int[] numbers)
    {
        for (int i = 1; i < numbers.Length; i++)
        {
            int key = numbers[i];
            int j = i - 1;

            while (j >= 0 && numbers[j] > key)
            {
                numbers[j + 1] = numbers[j];
                j--;
            }

            numbers[j + 1] = key;
        }
    }

    /// <summary>
    /// Проверяет, совпадают ли два массива.
    /// </summary>
    private static bool AreEqual(int[] first, int[] second)
    {
        if (first.Length != second.Length)
            return false;

        for (int i = 0; i < first.Length; i++)
        {
            if (first[i] != second[i])
                return false;
        }

        return true;
    }

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        Random random = new Random();

        int[] originalArray = new int[10_000];

        for (int i = 0; i < originalArray.Length; i++)
        {
            originalArray[i] = random.Next(1, 100_001);
        }

        int[] bubbleArray = (int[])originalArray.Clone();
        int[] insertionArray = (int[])originalArray.Clone();

        Stopwatch stopwatch = new Stopwatch();

        stopwatch.Start();
        BubbleSort(bubbleArray);
        stopwatch.Stop();

        TimeSpan bubbleTime = stopwatch.Elapsed;

        stopwatch.Reset();

        stopwatch.Start();
        InsertionSort(insertionArray);
        stopwatch.Stop();

        TimeSpan insertionTime = stopwatch.Elapsed;

        Console.WriteLine("Сортировка пузырьком:");
        Console.WriteLine($"Время: {bubbleTime.TotalMilliseconds:F2} мс");

        Console.WriteLine();

        Console.WriteLine("Сортировка вставками:");
        Console.WriteLine($"Время: {insertionTime.TotalMilliseconds:F2} мс");

        Console.WriteLine();

        Console.WriteLine(
            $"Результаты сортировки совпадают: {AreEqual(bubbleArray, insertionArray)}");
    }
}


