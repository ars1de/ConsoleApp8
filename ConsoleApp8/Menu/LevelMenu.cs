using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;
using CSharpPracticum.Tasks.Level2;
using CSharpPracticum.Tasks.Level3;

namespace CSharpPracticum.Menu;

public static class LevelMenu
{
    public static void Run(int level)
    {
        ITask[] tasks;
        int[] taskNumbers;
        string levelTitle;

        if (level == 1)
        {
            levelTitle = "Уровень 1: Базовый";

            tasks = new ITask[]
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
                new Task14_AgeCalculator()
            };

            taskNumbers = Enumerable.Range(1, tasks.Length).ToArray();
        }
        else if (level == 2)
        {
            levelTitle = "Уровень 2: Средний";

            tasks = new ITask[]
            {
                new Task16_StringExtensions(),
                new Task17_StringBuilderBenchmark(),
                new Task18_ParseComparison(),
                new Task19_CustomCollections(),
                new Task20_GenericMethods(),
                new Task21_Weekdays(),
                new Task23_Nullable(),
                new Task24_Animals(),
                new Task25_Shapes(),
                new Task26_DiscountStrategy(),
                new Task27_Students(),
                new Task28_Points(),
                new Task29_Notifications(),
                new Task30_BankAccount(),
                new Task31_DisposableFileWriter(),
                new Task32_Temperature(),
                new Task33_EmployeesLinq(),
                new Task34_WordGroups(),
                new Task35_GitWorkflow()
            };

            taskNumbers = new int[]
            {
                16, 17, 18, 19, 20, 21,
                23, 24, 25, 26, 27, 28, 29, 30,
                31, 32, 33, 34, 35
            };
        }
        else if (level == 3)
        {
            levelTitle = "Уровень 3: Продвинутый";

            tasks = new ITask[]
            {
                new Task36_Duplicates(),
                new Task37_FibonacciMemo(),
                new Task38_ListLinkedList(),
                new Task39_EvenGenerator(),
                new Task40_AsyncDownload(),
                new Task41_WhenAll(),
                new Task42_Cancellation(),
                new Task43_ExceptionOrder(),
                new Task44_TodoJson(),
                new Task45_LibraryDemo(),
                new Task46_GitStash(),
                new Task47_GitSquash(),
                new Task48_GitTag(),
                new Task49_GitReflog(),
                new Task50_GitBisect()
            };

            taskNumbers = Enumerable.Range(36, tasks.Length).ToArray();
        }
        else
        {
            Console.WriteLine("Такого уровня нет.");
            ConsoleHelper.Pause();
            return;
        }

        while (true)
        {
            ConsoleHelper.Clear();

            Console.WriteLine($"=== {levelTitle} ===");
            Console.WriteLine();

            for (int i = 0; i < tasks.Length; i++)
            {
                Console.WriteLine($"{taskNumbers[i]}. {tasks[i].Title}");
            }

            Console.WriteLine("0. Назад");
            Console.WriteLine();
            Console.Write("Выберите задание: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice?.ToLower() == "q")
                return;

            int index = Array.IndexOf(
                taskNumbers,
                int.TryParse(choice, out int number) ? number : -1
            );

            if (index != -1)
            {
                ITask task = tasks[index];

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





