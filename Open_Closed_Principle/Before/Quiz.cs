//using System;
//using System.Collections.Generic;
//using System.Text;
//using Open_Closed_Principle;

//namespace Open_Closed_Principle.Before
//{
//    internal class Quiz
//    {
//        public List<Question> Questions { get; }
//        public Quiz(List<Question> questions)
//        {
//            Questions = questions;
//        }

//        public void Print()
//        {
//            foreach (var q in Questions)
//            {
//                Console.WriteLine($"{q.Title} [{q.Mark} pts]");

//                switch (q.QuestionType)
//                {
//                    case QuestionType.WH:
//                        Console.WriteLine("  ________________________");
//                        break;

//                    case QuestionType.TRUE_FALSE:
//                        Console.WriteLine("  1. True");
//                        Console.WriteLine("  2. False");
//                        break;

//                    case QuestionType.MULTIPLE_CHOICE:
//                        foreach (var choice in q.Choices)
//                        {
//                            Console.WriteLine($"  - {choice}");
//                        }
//                        break;
//                }
//                Console.WriteLine();
//            }
//        }
//    }
//}


