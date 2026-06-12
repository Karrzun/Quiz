namespace SeanWelton.Games.Quiz
{
    public class SingleChoiceAnswer : PlayerAnswer
    {
        public string SelectedAnswerId { get; }

        public SingleChoiceAnswer(string questionId, string selectedAnswerId) : base(questionId)
        {
            SelectedAnswerId = selectedAnswerId;
        }
    }

}