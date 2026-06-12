namespace SeanWelton.Games.Quiz
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "SimpleScoringRule", menuName = "Quiz/Scoring/Simple")]
    public class SimpleScoringRuleSO : ScoringRuleSO
    {
        public override int CalculatePoints(ScoringContext context)
        {
            if (context == null || context.AnswerResult == null)
                return 0;

            return context.AnswerResult.IsCorrect ? context.AnswerResult.BasePoints : 0;
        }
    }
}