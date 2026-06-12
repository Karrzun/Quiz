using UnityEngine;


namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "QuestionCountEndCondition", menuName = "Quiz/End Conditions/Question Count")]
    public class QuestionCountEndConditionSO : EndConditionSO
    {
        [SerializeField, Min(1)] private int questionCount = 20;

        public int QuestionCount => questionCount;

        public override EndConditionRuntime CreateRuntime()
        {
            return new QuestionCountEndConditionRuntime(questionCount);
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

                string newFileName = $"end_count_{questionCount}";
                UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
            };
        }
#endif
    }

}