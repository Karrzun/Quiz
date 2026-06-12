namespace SeanWelton.Games.Quiz
{
    public class TimedEndConditionRuntime : EndConditionRuntime
    {
        private readonly float bonusTimePerCorrectAnswer;
        private float remainingTime;

        public float RemainingTime => remainingTime;

        public override bool IsMet => remainingTime <= 0f;
        public override string EndReason => "Time is up.";

        public TimedEndConditionRuntime(
            float initialTimeLimit,
            float bonusTimePerCorrectAnswer
        )
        {
            remainingTime = initialTimeLimit;
            this.bonusTimePerCorrectAnswer = bonusTimePerCorrectAnswer;
        }

        public override void Tick(float deltaTime)
        {
            remainingTime -= deltaTime;

            if (remainingTime < 0f)
                remainingTime = 0f;
        }

        public override void OnQuestionAnswered(AnswerResult result)
        {
            if (result.IsCorrect)
            {
                remainingTime += bonusTimePerCorrectAnswer;
            }
        }
    }

}