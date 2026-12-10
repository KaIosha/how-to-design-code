namespace Open_Closed_Principle;

class MultipleChoiceQuestion : Question
{
    public List<string> Choices { get; set; } = new List<string>();
    public override void Print()
    {
        Console.WriteLine($"Multiple Choice Question: {Title} ({Mark} marks)");

        foreach (var choice in Choices)
        {
            Console.WriteLine($"- {choice}");
        }
    }
}
