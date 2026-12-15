using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 13. Подсчёт повторений слов в тексте.
/// </summary>
[TaskInfo(
    "Счётчик вхождений слов в тексте",
    "Посчитать, сколько раз каждое слово встречается в тексте.",
    "Использовать Dictionary<string, int>",
    "Разбивать текст по пробелам и знакам пунктуации",
    "Приводить слова к нижнему регистру",
    "Сортировать результат по убыванию количества")]
public class Task13_WordCounter : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Счётчик вхождений слов в тексте";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Посчитать, сколько раз каждое слово встречается в тексте.";

    /// <summary>
    /// Требования к выполнению задания.
    /// </summary>
    public string[] Requirements =>
    [
        "Использовать Dictionary<string, int>",
        "Разбивать текст по пробелам и знакам пунктуации",
        "Приводить слова к нижнему регистру",
        "Сортировать результат по убыванию количества"
    ];

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        Console.WriteLine("Введите текст:");
        string text = Console.ReadLine() ?? string.Empty;

        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        char[] separators =
        [
            ' ', '\t', '\n', '\r',
            '.', ',', '!', '?', ';', ':',
            '-', '(', ')', '[', ']', '"', '\''
        ];

        string[] words = text.ToLowerInvariant().Split(
            separators,
            StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (wordCounts.ContainsKey(word))
            {
                wordCounts[word]++;
            }
            else
            {
                wordCounts[word] = 1;
            }
        }

        Console.WriteLine();
        Console.WriteLine("Количество повторений слов:");

        foreach (var item in wordCounts.OrderByDescending(x => x.Value))
        {
            Console.WriteLine($"{item.Key} → {item.Value}");
        }

        if (wordCounts.Count == 0)
        {
            Console.WriteLine("В тексте нет слов.");
        }
    }
}



