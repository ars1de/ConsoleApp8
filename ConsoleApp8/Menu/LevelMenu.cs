using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;
using System.ComponentModel;

namespace CSharpPracticum.Menu;


public static class LevelMenu
{

    public static void Run(int level)
    {
        if (level != 1)
        {
            Console.WriteLine("Этот уровень пока находится в разработке.");
            ConsoleHelper.Pause();
            return;
        }

        ITask[] tasks =
        {
            new Task01_HelloWorld(),
            new Task02_PrimitiveTypes(),
            new Task03_DivisionCalculator(),
            new Task04_EvenNumber(),
            new Task05_MultiplicationTable(),
            new Task06_SumOfDigits(),
            new Task07_ReverseString(),
            new Task08_FizzBuzz(),
            new Task09_ArrayStatistics(),
            new Task10_SortingAlgorithms(),
            new Task11_MatrixDiagonal(),
            new Task12_Palindrome(),
            new Task13_WordCounter(),
            new Task14_AgeCalculator(),


        };

        while (true)
        {
            ConsoleHelper.Clear();

            Console.WriteLine("=== Уровень 1: Базовый ===");
            Console.WriteLine();

            for (int i = 0; i < tasks.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i].Title}");
            }

            Console.WriteLine("0. Назад");
            Console.WriteLine();
            Console.Write("Выберите задание: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice?.ToLower() == "q")
                return;

            if (int.TryParse(choice, out int number) &&
                number >= 1 && number <= tasks.Length)
            {
                ITask task = tasks[number - 1];

                ConsoleHelper.Clear();

                Console.WriteLine(task.Title);
                ConsoleHelper.PrintSeparator();

                Console.WriteLine("Описание:");
                Console.WriteLine(task.Description);
                Console.WriteLine();

                Console.WriteLine("Требования:");

                foreach (string requirement in task.Requirements)
                {
                    Console.WriteLine($"- {requirement}");
                }

                ConsoleHelper.PrintSeparator();
                Console.WriteLine();

                task.Run();

                ConsoleHelper.Pause();
            }
            else
            {
                Console.WriteLine("Неверный выбор.");
                ConsoleHelper.Pause();
            }
        }
    }
}




