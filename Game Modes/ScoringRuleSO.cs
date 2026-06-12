namespace SeanWelton.Games.Quiz
{
    using UnityEngine;

    public abstract class ScoringRuleSO : ScriptableObject
    {
        public abstract int CalculatePoints(ScoringContext context);
    }
}