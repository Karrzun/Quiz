using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public class MatchingEvaluator : IQuestionEvaluator
    {
        public bool CanEvaluate(QuestionSO question, PlayerAnswer answer)
        {
            return question is MatchingQuestionSO && answer is MatchingAnswer;
        }

        public AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options)
        {
            var matchingQuestion = (MatchingQuestionSO)question;
            var matchingAnswer = (MatchingAnswer)answer;

            var correctPairs = new HashSet<string>();

            foreach (var pair in matchingQuestion.CorrectPairs)
            {
                correctPairs.Add(CreatePairKey(pair.LeftId, pair.RightId));
            }

            var submittedPairs = new HashSet<string>();

            foreach (var pair in matchingAnswer.SubmittedPairs)
            {
                submittedPairs.Add(CreatePairKey(pair.LeftId, pair.RightId));
            }

            bool isCorrect = correctPairs.SetEquals(submittedPairs);

            return new AnswerResult(isCorrect, isCorrect ? matchingQuestion.BasePoints : 0, isCorrect ? "Correct!" : matchingQuestion.Explanation);
        }

        private string CreatePairKey(string leftId, string rightId)
        {
            return $"{leftId}|{rightId}";
        }
    }
}