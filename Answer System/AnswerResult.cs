using System;
using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public class AnswerResult
    {
        public bool IsCorrect { get; }
        public int BasePoints { get; }
        public string Feedback { get; }

        public IReadOnlyCollection<string> CorrectAnswerIds { get; }
        public IReadOnlyCollection<string> SelectedAnswerIds { get; }

        public string CorrectAnswerText { get; }


        public AnswerResult(bool isCorrect, int pointsAwarded, string feedback, IReadOnlyCollection<string> correctIds = null, IReadOnlyCollection<string> selectedIds = null, string correctText = "")
        {
            IsCorrect = isCorrect;
            BasePoints = pointsAwarded;
            Feedback = feedback;
            CorrectAnswerIds = correctIds ?? Array.Empty<string>();
            SelectedAnswerIds = selectedIds ?? Array.Empty<string>();
            CorrectAnswerText = correctText;
        }
    }

}