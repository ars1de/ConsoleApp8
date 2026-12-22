using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;


public sealed class Task20_GenericMethods : ITask
{
    
    public string Title => "Обобщения: Swap и Max";
    
    public string Description => "Менять значения местами и находить большее значение для нескольких типов.";
    
    public string[] Requirements => ["Swap<T> не имеет ограничений.", "Max<T> ограничен IComparable<T>.", "Показать int, string и double."];
   
    public void Run()
    {
        int a = 1, b = 9; Swap(ref a, ref b); Console.WriteLine($"int swap: {a}, {b}; max={Max(a, b)}");
        string first = "alpha", second = "omega"; Swap(ref first, ref second); Console.WriteLine($"string swap: {first}, {second}; max={Max(first, second)}");
        double x = 1.5, y = 2.75; Swap(ref x, ref y); Console.WriteLine($"double swap: {x}, {y}; max={Max(x, y)}");
    }
    private static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);
    private static T Max<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;
}
