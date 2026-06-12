using UnityEngine;


namespace SeanWelton.Games.Quiz
{
    public class GameSessionStats
    {
        public int PlayedQuestions { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int TotalPoints { get; private set; }

        public int CurrentCorrectStreak { get; private set; }
        public int BestCorrectStreak { get; private set; }

        public float PlayTimeSeconds { get; private set; }

        public float Accuracy
        {
            get
            {
                if (PlayedQuestions == 0)
                    return 0f;

                return CorrectAnswers / (float)PlayedQuestions;
            }
        }

        public void TickPlayTime(float deltaTime)
        {
            PlayTimeSeconds += Mathf.Max(0f, deltaTime);
        }

        public int GetCorrectStreakAfterAnswer(AnswerResult result)
        {
            if (result == null || !result.IsCorrect)
                return 0;

            return CurrentCorrectStreak + 1;
        }

        public void RegisterAnswer(AnswerResult result, int finalPoints)
        {
            PlayedQuestions++;

            if (result.IsCorrect)
            {
                CorrectAnswers++;
                CurrentCorrectStreak++;
                BestCorrectStreak = Mathf.Max(BestCorrectStreak, CurrentCorrectStreak);
            }
            else
            {
                CurrentCorrectStreak = 0;
            }

            TotalPoints += Mathf.Max(0, finalPoints);
        }

        public GameSessionResult CreateResult(GameModeSO gameMode)
        {
            return new GameSessionResult(
                gameMode.DisplayName,
                PlayedQuestions,
                CorrectAnswers,
                TotalPoints,
                PlayTimeSeconds,
                BestCorrectStreak
            );
        }
    }
}