namespace SeanWelton.Games.Quiz
{
    public class ScoringContext
    {
        public AnswerResult AnswerResult { get; }
        public GameSessionStats Stats { get; }
        public int CorrectStreakAfterAnswer { get; }

        public ScoringContext(AnswerResult answerResult, GameSessionStats stats, int correctStreakAfterAnswer)
        {
            AnswerResult = answerResult;
            Stats = stats;
            CorrectStreakAfterAnswer = correctStreakAfterAnswer;
        }
    }
}