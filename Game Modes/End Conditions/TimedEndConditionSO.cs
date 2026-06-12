using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "TimedEndCondition", menuName = "Quiz/End Conditions/Timed")]
    public class TimedEndConditionSO : EndConditionSO
    {
        [SerializeField, Min(1f)] private float initialTimeLimit = 60f;
        [SerializeField, Min(0f)] private float bonusTimePerCorrectAnswer = 5f;

        public float InitialTimeLimit => initialTimeLimit;
        public float BonusTimePerCorrectAnswer => bonusTimePerCorrectAnswer;

        public override EndConditionRuntime CreateRuntime()
        {
            return new TimedEndConditionRuntime(
                initialTimeLimit,
                bonusTimePerCorrectAnswer
            );
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this == null)
                    return;

                string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);

                if (string.IsNullOrWhiteSpace(assetPath))
                    return;

                string newFileName = $"end_time_{initialTimeLimit.ToString("0")}+{BonusTimePerCorrectAnswer.ToString("0.#")}";
                UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
            };
        }
#endif
    }
}