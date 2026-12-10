namespace Open_Closed_Principle.After;

internal static class QuestionBank
{
    public static List<Question> Generate()
    {
        return new List<Question>
        {
            new WHQuestion
            {
                Title = "What is the Open/Closed Principle?",
                Mark = 5
            },
           
            new TrueFalseQuestion
            {
                Title = "The Open/Closed Principle means classes should be open for extension and closed for modification.",
                Mark = 4,
            },
            new MultipleChoiceQuestion
            {
                Title = "Which of the following is NOT a SOLID principle?",
                Mark = 6,
                Choices = new List<string>
                {
                    "A. Single Responsibility",
                    "B. Open/Closed",
                    "C. Don't Repeat Yourself",
                    "D. Dependency Inversion"
                }
            },
            new MatchingQuestion
            {
                Title = "Match the following SOLID principles with their descriptions.",
                Mark = 8,
                Rows = new Dictionary<string, string>
                {
                    { "Single Responsibility", "A class should have only one reason to change." },
                    { "Open/Closed", "Software entities should be open for extension but closed for modification." },
                    { "Liskov Substitution", "Derived classes must be substitutable for their base classes." },
                    { "Interface Segregation", "Clients should not be forced to depend on interfaces they do not use." },
                    { "Dependency Inversion", "High-level modules should not depend on low-level modules; both should depend on abstractions." }
                }
            }
        };
    }
}