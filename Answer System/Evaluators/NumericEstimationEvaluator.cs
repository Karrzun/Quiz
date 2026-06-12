using UnityEngine;


namespace SeanWelton.Games.Quiz
{
    public class NumericEstimationEvaluator : IQuestionEvaluator
    {
        public bool CanEvaluate(QuestionSO question, PlayerAnswer answer)
        {
            return question is NumericEstimationQuestionSO && answer is NumericEstimationAnswer;
        }

        public AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options)
        {
            var q = (NumericEstimationQuestionSO)question;
            var a = (NumericEstimationAnswer)answer;

            if (q.Format == NumericFormat.None)
            {
                Debug.LogError($"Cannot evaluate numeric estimation question '{q.name}' because NumericFormat is None.");
                return new AnswerResult(false, 0, "This question is not configured correctly.");
            }

            float submittedValue = a.Value;

            if (q.Format == NumericFormat.Integer)
            {
                submittedValue = Mathf.Round(submittedValue);
            }

            float correctValue = q.CorrectValue;
            float difference = Mathf.Abs(correctValue - submittedValue);

            bool useTolerance = options == null || options.UseEstimationTolerance;
            bool isCorrect;

            if (useTolerance)
            {
                bool absoluteMatch = difference <= q.AbsoluteTolerance;
                bool relativeMatch = q.RelativeTolerance > 0f && difference <= Mathf.Abs(correctValue * q.RelativeTolerance);
                isCorrect = absoluteMatch || relativeMatch;
            }
            else
            {
                isCorrect = Mathf.Approximately(difference, 0f);
            }

            return new AnswerResult(isCorrect, isCorrect ? q.BasePoints : 0, q.Explanation);
        }
    }
}