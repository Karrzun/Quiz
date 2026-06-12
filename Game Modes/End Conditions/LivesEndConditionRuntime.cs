namespace SeanWelton.Games.Quiz
{
    public class LivesEndConditionRuntime : EndConditionRuntime
    {
        private readonly int initialLives;
        private int remainingLives;

        public int RemainingLives => remainingLives;

        public override bool IsMet => remainingLives <= 0;
        public override string EndReason => "No lives remaining.";

        public LivesEndConditionRuntime(int lives)
        {
            initialLives = lives;
            remainingLives = lives;
        }

        public override void OnQuestionAnswered(AnswerResult result)
        {
            if (!result.IsCorrect)
            {
                remainingLives--;
            }
        }
    }

}