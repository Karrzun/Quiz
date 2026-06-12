namespace SeanWelton.Games.Quiz
{
    public class DateEstimationAnswer : PlayerAnswer
    {
        public MonthDay Value { get; }

        public DateEstimationAnswer(string questionId, MonthDay value) : base(questionId)
        {
            Value = value;
        }
    }
}