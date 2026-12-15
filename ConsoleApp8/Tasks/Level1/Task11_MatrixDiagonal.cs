using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;


[TaskInfo(
    "Диагональ матрицы N×N",
    "Найти сумму элементов главной диагонали квадратной матрицы.",
    "Размер матрицы N вводится пользователем (минимум 2)",
    "Заполнить матрицу случайными числами",
    "Посчитать сумму главной диагонали в одном цикле for без LINQ",
    "Вывести матрицу и сумму диагонали")]
public class Task11_MatrixDiagonal : ITask
{
    
    public string Title => "Диагональ матрицы N×N";

  
    public string Description =>
        "Найти сумму элементов главной диагонали квадратной матрицы.";

    public string[] Requirements =>
    [
        "Размер матрицы N вводится пользователем (минимум 2)",
        "Заполнить матрицу случайными числами",
        "Посчитать сумму главной диагонали в одном цикле for без LINQ",
        "Вывести матрицу и сумму диагонали"
    ];

   
    public void Run()
    {
        int n;

        while (true)
        {
            Console.Write("Введите размер матрицы N (минимум 2): ");

            if (int.TryParse(Console.ReadLine(), out n) && n >= 2)
                break;

            Console.WriteLine("Ошибка! Введите целое число не меньше 2.");
        }

        int[,] matrix = new int[n, n];
        Random random = new Random();

        
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = random.Next(1, 10);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Матрица:");

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write($"{matrix[i, j],4}");
            }

            Console.WriteLine();
        }

        int sum = 0;

        
        for (int i = 0; i < n; i++)
        {
            sum += matrix[i, i];
        }

        Console.WriteLine();
        Console.WriteLine($"Сумма главной диагонали: {sum}");
    }
}


