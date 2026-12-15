using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;


[TaskInfo(
    "Палиндром",
    "Проверить, является ли введённая строка палиндромом.",
    "Игнорировать регистр букв",
    "Игнорировать пробелы и знаки пунктуации",
    "Не использовать LINQ Reverse",
    "Пустая строка и строка из одного символа считаются палиндромами")]
public class Task12_Palindrome : ITask
{
   
    public string Title => "Палиндром";

    
    public string Description =>
        "Проверить, является ли введённая строка палиндромом.";

  
    public string[] Requirements =>
    [
        "Игнорировать регистр букв",
        "Игнорировать пробелы и знаки пунктуации",
        "Не использовать LINQ Reverse",
        "Пустая строка и строка из одного символа считаются палиндромами"
    ];

    
    private static bool IsPalindrome(string input)
    {
        string cleaned = "";

        foreach (char symbol in input.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(symbol))
            {
                cleaned += symbol;
            }
        }

        int left = 0;
        int right = cleaned.Length - 1;

        while (left < right)
        {
            if (cleaned[left] != cleaned[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

   
    public void Run()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine() ?? string.Empty;

        bool result = IsPalindrome(input);

        if (result)
        {
            Console.WriteLine("Это палиндром.");
        }
        else
        {
            Console.WriteLine("Это не палиндром.");
        }
    }
}


