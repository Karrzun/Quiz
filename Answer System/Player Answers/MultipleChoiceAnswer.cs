using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public class MultipleChoiceAnswer : PlayerAnswer
    {
        public IReadOnlyCollection<string> SelectedAnswerIds { get; }

        public MultipleChoiceAnswer(string questionId, IReadOnlyCollection<string> selectedAnswerIds) : base(questionId)
        {
            SelectedAnswerIds = selectedAnswerIds;
        }
    }
}