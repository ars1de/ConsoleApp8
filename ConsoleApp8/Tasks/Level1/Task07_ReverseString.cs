using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 7. Реверс строки без LINQ.
/// </summary>
[TaskInfo(
    "Реверс строки без LINQ",
    "Перевернуть введённую пользователем строку.",
    "Не использовать Array.Reverse и LINQ",
    "Использовать цикл for от конца к началу",
    "Корректно обработать пустую строку")]
public class Task07_ReverseString : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Реверс строки без LINQ";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Перевернуть введённую пользователем строку.";

    /// <summary>
    /// Требования к заданию.
    /// </summary>
    public string[] Requirements =>
    [
        "Не использовать Array.Reverse и LINQ",
        "Использовать цикл for от конца к началу",
        "Корректно обработать пустую строку"
    ];

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine() ?? string.Empty;

        string reversed = "";

        for (int i = input.Length - 1; i >= 0; i--)
        {
            reversed += input[i];
        }

        Console.WriteLine($"Перевёрнутая строка: {reversed}");
    }
}

