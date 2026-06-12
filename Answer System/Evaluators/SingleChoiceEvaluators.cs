using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public class SingleChoiceEvaluator : IQuestionEvaluator
    {
        public bool CanEvaluate(QuestionSO question, PlayerAnswer answer)
        {
            return question is SingleChoiceQuestionSO && answer is SingleChoiceAnswer;
        }

        public AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options)
        {
            var q = (SingleChoiceQuestionSO)question;
            var a = (SingleChoiceAnswer)answer;
            bool isCorrect = q.CorrectAnswerId == a.SelectedAnswerId;

            return new AnswerResult(isCorrect, isCorrect ? q.BasePoints : 0, isCorrect ? "Correct!" : q.Explanation, new List<string> { q.CorrectAnswerId }, new List<string> { a.SelectedAnswerId });
        }
    }

}