using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;


[TaskInfo(
    "Реверс строки без LINQ",
    "Перевернуть введённую пользователем строку.",
    "Не использовать Array.Reverse и LINQ",
    "Использовать цикл for от конца к началу",
    "Корректно обработать пустую строку")]
public class Task07_ReverseString : ITask
{
    public string Title => "Реверс строки без LINQ";

  
    public string Description =>
        "Перевернуть введённую пользователем строку.";

   
    public string[] Requirements =>
    [
        "Не использовать Array.Reverse и LINQ",
        "Использовать цикл for от конца к началу",
        "Корректно обработать пустую строку"
    ];

    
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

