namespace SeanWelton.Games.Quiz
{
    public abstract class PlayerAnswer
    {
        public string QuestionId { get; }

        protected PlayerAnswer(string questionId)
        {
            QuestionId = questionId;
        }
    }

}