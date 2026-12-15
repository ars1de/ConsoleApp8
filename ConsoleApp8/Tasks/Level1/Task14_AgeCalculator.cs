using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CSharpPracticum.Common;
using System.Globalization;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Задание 14. Вычисление возраста по дате рождения.
/// </summary>
[TaskInfo(
    "Возраст по дате рождения",
    "Вычислить точный возраст человека в годах, месяцах и днях.",
    "Использовать DateTime.TryParse",
    "Учесть, наступил ли день рождения в текущем году",
    "Вывести возраст в годах, месяцах и днях",
    "Некорректную дату обработать без падения программы")]
public class Task14_AgeCalculator : ITask
{
    /// <summary>
    /// Название задания.
    /// </summary>
    public string Title => "Возраст по дате рождения";

    /// <summary>
    /// Описание задания.
    /// </summary>
    public string Description =>
        "Вычислить точный возраст человека в годах, месяцах и днях.";

    /// <summary>
    /// Требования к выполнению задания.
    /// </summary>
    public string[] Requirements =>
    [
        "Использовать DateTime.TryParse",
        "Учесть, наступил ли день рождения в текущем году",
        "Вывести возраст в годах, месяцах и днях",
        "Некорректную дату обработать без падения программы"
    ];

    /// <summary>
    /// Запускает выполнение задания.
    /// </summary>
    public void Run()
    {
        Console.Write("Введите дату рождения (дд.MM.гггг): ");
        string input = Console.ReadLine() ?? string.Empty;

        bool isValid = DateTime.TryParseExact(
            input,
            "dd.MM.yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime birthDate);

        if (!isValid)
        {
            Console.WriteLine("Ошибка: некорректная дата.");
            return;
        }

        DateTime today = DateTime.Today;

        if (birthDate.Date > today)
        {
            Console.WriteLine("Ошибка: дата рождения не может быть в будущем.");
            return;
        }

        int years = today.Year - birthDate.Year;
        DateTime anniversary = birthDate.AddYears(years);

        if (anniversary > today)
        {
            years--;
        }

        DateTime lastBirthday = birthDate.AddYears(years);

        int months = 0;

        while (lastBirthday.AddMonths(months + 1) <= today)
        {
            months++;
        }

        DateTime lastMonth = lastBirthday.AddMonths(months);
        int days = (today - lastMonth).Days;

        Console.WriteLine();
        Console.WriteLine(
            $"Ваш возраст: {years} лет, {months} месяцев, {days} дней.");
    }
}



