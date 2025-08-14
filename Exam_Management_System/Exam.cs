using System;
using System.Linq;

namespace Exam_Management_System
{
    internal abstract class Exam
    {
        public DateTime DateTimeExam { get; set; }
        public int NumberOfQuestions { get; set; }
        public int Grade { get; set; }

        protected Exam(DateTime dateTimeExam, int numberOfQuestions)
        {
            DateTimeExam = dateTimeExam;
            NumberOfQuestions = numberOfQuestions;
            Grade = 0;
        }

        public abstract void ShowExam(QuestionList questions);
    }

    internal class PracticeExam : Exam
    {
        public PracticeExam(DateTime dateTimeExam, int numberOfQuestions)
            : base(dateTimeExam, numberOfQuestions) { }

        public override void ShowExam(QuestionList questions)
        {
            Console.WriteLine("True/False Questions:");
            foreach (var q in questions.TrueOrFalseQuestions)
            {
                Console.WriteLine($"{q.QHeader} - {q.QBody} (Mark: {q.QMark})");
                Console.Write("Answer (True/False): ");
                var ans = Console.ReadLine();
                if (ans.Equals(q.QAnswer.ToString(), StringComparison.OrdinalIgnoreCase))
                    Grade += q.QMark;
            }

            Console.WriteLine("Choose One Questions:");
            foreach (var q in questions.ChooseOneQuestions)
            {
                Console.WriteLine($"{q.QHeader} - {q.QBody} (Mark: {q.QMark})");
                for (int i = 0; i < q.Options.Length; i++)
                    Console.WriteLine($"{i + 1}. {q.Options[i]}");
                Console.Write("Answer (option number): ");
                int ans = int.Parse(Console.ReadLine()) - 1;
                if (q.AnswerIndex.Contains(ans))
                    Grade += q.QMark;
            }

            Console.WriteLine("Choose Multiple Questions:");
            foreach (var q in questions.ChooseMultipleQuestions)
            {
                Console.WriteLine($"{q.QHeader} - {q.QBody} (Mark: {q.QMark})");
                for (int i = 0; i < q.Options.Length; i++)
                    Console.WriteLine($"{i + 1}. {q.Options[i]}");
                Console.Write("Answer (comma separated option numbers): ");
                var ansIndexes = new System.Collections.Generic.List<int>();
                foreach (var idx in Console.ReadLine().Split(','))
                    ansIndexes.Add(int.Parse(idx) - 1);

                if (ansIndexes.Count == q.AnswerIndex.Count && !ansIndexes.Except(q.AnswerIndex).Any())
                    Grade += q.QMark;
            }

            Console.WriteLine($"Total Grade: {Grade}");
        }
    }
}
