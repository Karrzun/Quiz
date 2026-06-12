using System.Collections.Generic;
using System.Linq;

namespace SeanWelton.Games.Quiz
{
    public class MultipleChoiceEvaluator : IQuestionEvaluator
    {
        public bool CanEvaluate(QuestionSO question, PlayerAnswer answer)
        {
            return question is MultipleChoiceQuestionSO && answer is MultipleChoiceAnswer;
        }

        public AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options)
        {
            var q = (MultipleChoiceQuestionSO)question;
            var a = (MultipleChoiceAnswer)answer;

            var correctIds = new HashSet<string>(q.CorrectAnswerIds);
            var selectedIds = new HashSet<string>(a.SelectedAnswerIds);

            bool isCorrect = correctIds.SetEquals(selectedIds);

            return new AnswerResult(isCorrect, isCorrect ? q.BasePoints : 0, isCorrect ? "Correct!" : q.Explanation, q.CorrectAnswerIds.ToList(), a.SelectedAnswerIds.ToList());
        }
    }
}