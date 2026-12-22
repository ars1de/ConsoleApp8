using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;


public sealed class Task21_Weekdays : ITask
{
    
    public enum DayOfWeek { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }
    
    public string Title => "enum: дни недели";
   
    public string Description => "Для каждого дня вывести русское название и признак выходного.";
    
    public string[] Requirements => ["Описать семь дней через enum.", "Реализовать IsWeekend и GetRussianName."];
    
    public void Run()
    {
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>()) Console.WriteLine($"{GetRussianName(day)} — выходной: {IsWeekend(day)}");
    }
    private static bool IsWeekend(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;
    private static string GetRussianName(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => "Понедельник", DayOfWeek.Tuesday => "Вторник", DayOfWeek.Wednesday => "Среда",
        DayOfWeek.Thursday => "Четверг", DayOfWeek.Friday => "Пятница", DayOfWeek.Saturday => "Суббота", DayOfWeek.Sunday => "Воскресенье",
        _ => throw new ArgumentOutOfRangeException(nameof(day))
    };
}
