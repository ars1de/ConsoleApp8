using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpPracticum.Common;


public static class ConsoleHelper
{
 
    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }

    public static void Clear()
    {
        Console.Clear();
    }

  
    public static void PrintSeparator()
    {
        Console.WriteLine(new string('-', 50));
    }
}











