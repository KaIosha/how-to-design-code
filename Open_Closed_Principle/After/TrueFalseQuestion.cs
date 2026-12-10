namespace Open_Closed_Principle;

class TrueFalseQuestion : Question
{
    public override void Print()
    {
        Console.WriteLine($"True/False Question: {Title} ({Mark} marks)");
        Console.WriteLine($"1: True");
        Console.WriteLine($"2: False");
    }
}