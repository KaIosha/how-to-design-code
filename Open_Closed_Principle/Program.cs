namespace Open_Closed_Principle
{
    internal class Program
    {
        static void Main(string[] args)
        {
          // var quiz = new Quiz(QuestionBank.Generate());
            var quiz = new Quiz(After.QuestionBank.Generate());
            quiz.Print();
        }
    }
}
