namespace Open_Closed_Principle;

class MatchingQuestion : Question
{
    public Dictionary<string, string> Rows { get; set; } = new Dictionary<string, string>();
    public override void Print()
    {
        Console.WriteLine($"Matching Question: {Title}  Mark: {Mark}");

        foreach (var option in Rows)
        {
            Console.WriteLine($"Option: {option.Key}  Answer: {option.Value}");
        }
    }
}