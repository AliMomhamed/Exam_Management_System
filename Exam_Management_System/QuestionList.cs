using System.Collections.Generic;

namespace Exam_Management_System
{
    internal class QuestionList
    {
        public List<TrueOrFalseQuestion> TrueOrFalseQuestions { get; set; }
        public List<ChooseOneQuestion> ChooseOneQuestions { get; set; }
        public List<ChooseMultipleQuestion> ChooseMultipleQuestions { get; set; }

        public QuestionList()
        {
            TrueOrFalseQuestions = new List<TrueOrFalseQuestion>();
            ChooseOneQuestions = new List<ChooseOneQuestion>();
            ChooseMultipleQuestions = new List<ChooseMultipleQuestion>();
        }
    }
}
