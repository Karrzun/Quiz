using System;

namespace SeanWelton.Games.Quiz
{
    public class DateEstimationEvaluator : IQuestionEvaluator
    {
        private const int ReferenceYear = 2000;
        private const int DaysInReferenceYear = 366;


        public bool CanEvaluate(QuestionSO question, PlayerAnswer answer)
        {
            return question is DateEstimationQuestionSO
                && answer is DateEstimationAnswer;
        }

        public AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options)
        {
            var q = (DateEstimationQuestionSO)question;
            var a = (DateEstimationAnswer)answer;

            if (q.CorrectDate == null || !q.CorrectDate.IsValid())
                return new AnswerResult(false, 0, "This question is not configured correctly.");

            if (a.Value == null || !a.Value.IsValid())
                return new AnswerResult(false, 0 , "Invalid date.");

            int differenceInDays = GetCircularDayDifference(q.CorrectDate, a.Value);

            bool useTolerance = options == null || options.UseEstimationTolerance;

            bool isCorrect = useTolerance
                ? differenceInDays <= q.ToleranceInDays
                : differenceInDays == 0;

            return new AnswerResult(isCorrect, isCorrect ? q.BasePoints : 0, isCorrect ? "Correct!" : q.Explanation);
        }

        private int GetCircularDayDifference(MonthDay correct, MonthDay submitted)
        {
            int correctDayOfYear = correct.ToReferenceDate().DayOfYear;
            int submittedDayOfYear = submitted.ToReferenceDate().DayOfYear;

            int directDifference = Math.Abs(correctDayOfYear - submittedDayOfYear);
            int wrappedDifference = DaysInReferenceYear - directDifference;

            return Math.Min(directDifference, wrappedDifference);
        }
    }
}