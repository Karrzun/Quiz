namespace SeanWelton.Games.Quiz
{
    public class NumericEstimationAnswer : PlayerAnswer
    {
        public float Value { get; }

        public NumericEstimationAnswer(string questionId, float value) : base(questionId)
        {
            Value = value;
        }
    }
}