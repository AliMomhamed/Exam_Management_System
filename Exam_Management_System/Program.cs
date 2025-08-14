using System;

namespace Exam_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            QuestionList questionList = new QuestionList();
            PracticeExam exam = new PracticeExam(DateTime.Now, 0);

            while (true)
            {
                Console.WriteLine("\nSelect Mode:");
                Console.WriteLine("1. Doctor Mode");
                Console.WriteLine("2. Student Mode");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    while (true)
                    {
                        Console.WriteLine("\nSelect Question Type:");
                        Console.WriteLine("1. True/False");
                        Console.WriteLine("2. Choose One");
                        Console.WriteLine("3. Choose Multiple");
                        Console.WriteLine("4. Back to Main Menu");
                        Console.Write("Enter choice: ");
                        string qType = Console.ReadLine();

                        if (qType == "4")
                            break;

                        Console.Write("Enter Question Level (Easy/Medium/Hard): ");
                        string levelInput = Console.ReadLine();
                        QLevel level;
                        if (levelInput.Equals("Easy", StringComparison.OrdinalIgnoreCase))
                            level = QLevel.Easy;
                        else if (levelInput.Equals("Medium", StringComparison.OrdinalIgnoreCase))
                            level = QLevel.Medium;
                        else
                            level = QLevel.Hard;
                        Console.Write("Enter Question Header: ");
                        string header = Console.ReadLine();

                        Console.Write("Enter Question Body: ");
                        string body = Console.ReadLine();

                        Console.Write("Enter Question Mark: ");
                        int mark = int.Parse(Console.ReadLine());

                        if (qType == "1")
                        {
                            Console.Write("Enter Correct Answer (True/False): ");
                            QAnswer ans = (QAnswer)Enum.Parse(typeof(QAnswer), Console.ReadLine(), true);
                            questionList.TrueOrFalseQuestions.Add(new TrueOrFalseQuestion(level, header, body, mark, ans));
                        }
                        else if (qType == "2")
                        {
                            Console.Write("Enter number of options: ");
                            int optCount = int.Parse(Console.ReadLine());
                            string[] options = new string[optCount];
                            for (int i = 0; i < optCount; i++)
                            {
                                Console.Write($"Option {i + 1}: ");
                                options[i] = Console.ReadLine();
                            }
                            Console.Write("Enter correct option number: ");
                            int correctIndex = int.Parse(Console.ReadLine()) - 1;
                            questionList.ChooseOneQuestions.Add(new ChooseOneQuestion(level, header, body, mark, options, correctIndex));
                        }
                        else if (qType == "3")
                        {
                            Console.Write("Enter number of options: ");
                            int optCount = int.Parse(Console.ReadLine());
                            string[] options = new string[optCount];
                            for (int i = 0; i < optCount; i++)
                            {
                                Console.Write($"Option {i + 1}: ");
                                options[i] = Console.ReadLine();
                            }
                            Console.Write("Enter correct options numbers (comma separated): ");
                            var correctIndexes = new System.Collections.Generic.List<int>();
                            foreach (var idx in Console.ReadLine().Split(','))
                            {
                                correctIndexes.Add(int.Parse(idx) - 1);
                            }
                            questionList.ChooseMultipleQuestions.Add(new ChooseMultipleQuestion(level, header, body, mark, options, correctIndexes));
                        }

                        Console.WriteLine("Question added successfully.");
                    }
                }
                else if (choice == "2")
                {
                    exam.ShowExam(questionList);
                }
                else if (choice == "3")
                {
                    break;
                }
            }
        }
    }
}
