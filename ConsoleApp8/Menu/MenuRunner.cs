using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;


public static class MenuRunner
{
 
    public static void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            ConsoleHelper.Clear();

            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("4. Выход");
            Console.WriteLine();
            Console.Write("Выберите уровень: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LevelMenu.Run(1);
                    break;

                case "2":
                    LevelMenu.Run(2);
                    break;

                case "3":
                    LevelMenu.Run(3);
                    break;

                case "4":
                case "0":
                case "q":
                case "Q":
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Неверный выбор.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }
}






