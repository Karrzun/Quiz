using UnityEngine;


namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "LivesEndCondition", menuName = "Quiz/End Conditions/Lives")]
    public class LivesEndConditionSO : EndConditionSO
    {
        [SerializeField, Min(1)] private int lives = 1;

        public int Lives => lives;

        public override EndConditionRuntime CreateRuntime()
        {
            return new LivesEndConditionRuntime(lives);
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

                string newFileName = $"end_lives_{lives}";
                UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
            };
        }
#endif
    }
}