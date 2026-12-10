namespace Open_Closed_Principle;

class Quiz
{
    public List<Question> Questions { get; }
    public Quiz(List<Question> questions)
    {
        Questions = questions;
    }

    public void Print()
    {
        foreach (var q in Questions)
        {
            Console.WriteLine($"{{{q.Title}}} [{q.Mark} pts]");
            q.Print();
        }
        Console.WriteLine();
    }
}

