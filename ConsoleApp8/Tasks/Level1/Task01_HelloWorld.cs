using CSharpPracticum.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace CSharpPracticum.Tasks.Level1;


[TaskInfo(
    "Hello, World + текущая дата",
    "Вывести приветствие и текущую дату.",
    "Использовать Console.WriteLine",
    "Получить дату через DateTime.Now",
    "Отформатировать дату как dd.MM.yyyy",
    "Вывести две строки")]
public class Task01_HelloWorld : ITask
{
  
    public string Title => "Hello, World + текущая дата";

   
    public string Description =>
        "Вывести приветствие Hello, World! и текущую дату.";

   
    public string[] Requirements =>
    [
        "Использовать Console.WriteLine",
        "Получить дату через DateTime.Now",
        "Отформатировать дату как dd.MM.yyyy",
        "Вывести две строки"
    ];

    public void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine($"Текущая дата: {DateTime.Now:dd.MM.yyyy}");
    }
}




