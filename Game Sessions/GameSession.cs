using System.Collections.Generic;
using System.Linq;


namespace SeanWelton.Games.Quiz
{
    public class GameSession
    {
        public GameModeSO GameMode { get; }
        public IReadOnlyList<QuestionSO> Questions { get; }
        public IReadOnlyList<EndConditionRuntime> EndConditions { get; }
        public GameSessionOptions Options { get; }

        public GameSessionStats Stats { get; }


        private int currentQuestionIndex = -1;
        public int CurrentQuestionIndex => currentQuestionIndex;

        public GameSession(GameModeSO gameMode, IReadOnlyList<QuestionSO> questions, IReadOnlyList<EndConditionRuntime> endConditions, GameSessionOptions options)
        {
            GameMode = gameMode;
            Questions = questions;
            EndConditions = endConditions;
            Options = options;

            Stats = new GameSessionStats();
        }

        public bool IsFinished => EndConditions.Any(condition => condition.IsMet);

        public string EndReason => EndConditions.FirstOrDefault(condition => condition.IsMet)?.EndReason ?? "";

        public QuestionSO CurrentQuestion => currentQuestionIndex >= 0 && currentQuestionIndex < Questions.Count
                ? Questions[currentQuestionIndex]
                : null;

        public bool HasNextQuestion => currentQuestionIndex + 1 < Questions.Count;

        public QuestionSO MoveToNextQuestion()
        {
            if (IsFinished || !HasNextQuestion)
                return null;

            currentQuestionIndex++;

            foreach (EndConditionRuntime condition in EndConditions)
            {
                condition.OnQuestionStarted(Questions[currentQuestionIndex]);
            }

            return Questions[currentQuestionIndex];
        }

        public void SubmitAnswer(AnswerResult result, int finalPoints)
        {
            Stats.RegisterAnswer(result, finalPoints);

            foreach (EndConditionRuntime condition in EndConditions)
            {
                condition.OnQuestionAnswered(result);
            }
        }

        public void Tick(float deltaTime)
        {
            foreach (EndConditionRuntime condition in EndConditions)
            {
                condition.Tick(deltaTime);
            }

            Stats.TickPlayTime(deltaTime);
        }

        public void EndManually()
        {
            foreach (EndConditionRuntime condition in EndConditions)
            {
                condition.EndManually();
            }
        }

        public T GetEndCondition<T>() where T : EndConditionRuntime
        {
            foreach (EndConditionRuntime condition in EndConditions)
            {
                if (condition is T typedCondition)
                    return typedCondition;
            }

            return null;
        }

        public GameSessionResult CreateResult()
        {
            return Stats.CreateResult(GameMode);
        }

    }
}