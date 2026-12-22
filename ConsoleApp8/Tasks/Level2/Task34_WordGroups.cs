using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public sealed class Task34_WordGroups : ITask
{
    
    public string Title => "LINQ: группировка слов по первой букве";
   
    public string Description => "Сгруппировать слова по первой букве и упорядочить группы и слова.";
    
    public string[] Requirements => ["Использовать GroupBy.", "Сортировать группы и слова внутри каждой группы."];
  
    public void Run()
    {
        string[] words = ["арбуз", "ананас", "берёза", "банан", "вишня", "вафля", "груша", "гриб", "дом", "дуб", "ель", "ежевика"];
        foreach (var group in words.GroupBy(word => char.ToUpperInvariant(word[0])).OrderBy(group => group.Key))
            Console.WriteLine($"{group.Key}: {string.Join(", ", group.OrderBy(word => word, StringComparer.CurrentCulture))}");
    }
}
