using System;
using System.Linq;


namespace SeanWelton.Games.Quiz
{
    public static class GameSessionBuilder
    {
        public static GameSession Build(GameSessionConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            if (config.GameMode == null)
                throw new InvalidOperationException("No game mode selected.");

            if (config.GameMode.SelectionRule == null)
                throw new InvalidOperationException($"GameMode '{config.GameMode.name}' has no selection rule.");

            if (config.SelectedDatabases == null || config.SelectedDatabases.Count == 0)
                throw new InvalidOperationException("No question databases selected.");

            var questions = config.GameMode.SelectionRule.SelectQuestions(config.SelectedDatabases, config.Options);

            var endConditions = config.GameMode.EndConditions
                .Where(condition => condition != null)
                .Select(condition => condition.CreateRuntime())
                .ToList();

            endConditions.Add(new ManualEndConditionRuntime());

            return new GameSession(config.GameMode, questions, endConditions, config.Options);
        }
    }
}