namespace SeanWelton.Games.Quiz
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    [CreateAssetMenu(fileName = "StreakMultiplierScoringRule", menuName = "Quiz/Scoring/Streak Multiplier")]
    public class StreakMultiplierScoringRuleSO : ScoringRuleSO
    {
        [SerializeField] private List<StreakMultiplierTier> tiers = new();

        public override int CalculatePoints(ScoringContext context)
        {
            if (context == null || context.AnswerResult == null)
                return 0;

            if (!context.AnswerResult.IsCorrect)
                return 0;

            float multiplier = GetMultiplier(context.CorrectStreakAfterAnswer);

            return Mathf.RoundToInt(context.AnswerResult.BasePoints * multiplier);
        }

        private float GetMultiplier(int correctStreak)
        {
            float multiplier = 1f;

            foreach (StreakMultiplierTier tier in tiers)
            {
                if (correctStreak >= tier.RequiredCorrectStreak)
                {
                    multiplier = Mathf.Max(multiplier, tier.Multiplier);
                }
            }

            return multiplier;
        }
    }

    [Serializable]
    public class StreakMultiplierTier
    {
        [SerializeField, Min(1)] private int requiredCorrectStreak = 5;
        [SerializeField, Min(1f)] private float multiplier = 2f;

        public int RequiredCorrectStreak => requiredCorrectStreak;
        public float Multiplier => multiplier;
    }
}