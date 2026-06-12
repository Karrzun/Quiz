using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public class GameSessionConfig
    {
        public GameModeSO GameMode { get; }
        public IReadOnlyCollection<QuestionDatabaseSO> SelectedDatabases { get; }
        public GameSessionOptions Options { get; }

        public GameSessionConfig(GameModeSO gameMode, IReadOnlyCollection<QuestionDatabaseSO> selectedDatabases, GameSessionOptions options)
        {
            GameMode = gameMode;
            SelectedDatabases = selectedDatabases;
            Options = options;
        }
    }
}