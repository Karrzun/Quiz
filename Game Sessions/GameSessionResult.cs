namespace SeanWelton.Games.Quiz
{
    public class GameSessionResult
    {
        public string GameModeName { get; }
        public int PlayedQuestions { get; }
        public int CorrectAnswers { get; }
        public int TotalPoints { get; }
        public float PlayTimeSeconds { get; }
        public int BestCorrectStreak { get; }

        public float Accuracy
        {
            get
            {
                if (PlayedQuestions == 0)
                    return 0f;

                return CorrectAnswers / (float)PlayedQuestions;
            }
        }

        public GameSessionResult(string gameModeName, int playedQuestions, int correctAnswers, int totalPoints, float playTimeSeconds, int bestCorrectStreak)
        {
            GameModeName = gameModeName;
            PlayedQuestions = playedQuestions;
            CorrectAnswers = correctAnswers;
            TotalPoints = totalPoints;
            PlayTimeSeconds = playTimeSeconds;
            BestCorrectStreak = bestCorrectStreak;
        }
    }
}