using System;
using System.Collections.Generic;

namespace Exam_Management_System
{
    internal enum QLevel
    {
        Easy,
        Medium,
        Hard
    }

    internal enum QAnswer
    {
        True,
        False
    }

    internal abstract class Question
    {
        public QLevel QLevel { get; set; }
        public string QHeader { get; set; }
        public string QBody { get; set; }
        public int QMark { get; set; }

        protected Question(QLevel qLevel, string qHeader, string qBody, int qMark)
        {
            QLevel = qLevel;
            QHeader = qHeader;
            QBody = qBody;
            QMark = qMark;
        }
    }

    internal class TrueOrFalseQuestion : Question
    {
        public QAnswer QAnswer { get; set; }

        public TrueOrFalseQuestion(QLevel level, string header, string body, int mark, QAnswer answer)
            : base(level, header, body, mark)
        {
            QAnswer = answer;
        }
    }

    internal class ChooseOneQuestion : Question
    {
        public string[] Options { get; set; }
        public List<int> AnswerIndex { get; set; }

        public ChooseOneQuestion(QLevel level, string header, string body, int mark, string[] options, int correctIndex)
            : base(level, header, body, mark)
        {
            Options = options;
            AnswerIndex = new List<int> { correctIndex };
        }
    }

    internal class ChooseMultipleQuestion : Question
    {
        public string[] Options { get; set; }
        public List<int> AnswerIndex { get; set; }

        public ChooseMultipleQuestion(QLevel level, string header, string body, int mark, string[] options, List<int> correctIndexes)
            : base(level, header, body, mark)
        {
            Options = options;
            AnswerIndex = correctIndexes;
        }
    }
}
