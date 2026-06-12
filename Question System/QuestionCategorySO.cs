using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "Question Category", menuName = "Quiz/Question Category")]
    public class QuestionCategorySO : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField]
        [Tooltip("Stable unique ID (should never change after creation)")]
        private string categoryId = "history";

        [SerializeField]
        [Tooltip("Display name shown in UI")]
        private string displayName = "History";

        [SerializeField]
        [Tooltip("3-letter unique abbreviation (e.g. HIS, SCI)")]
        private string shortCode = "HIS";

        [Header("Visuals")]
        [SerializeField]
        private Color categoryColor = Color.white;

        [SerializeField]
        private Sprite icon;

        public string CategoryId => categoryId;
        public string DisplayName => displayName;
        public string ShortCode => shortCode;

        public Color CategoryColor => categoryColor;
        public Sprite Icon => icon;

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(categoryId))
            {
                Debug.LogWarning($"Category '{name}' has an empty ID.", this);
            }

            if (string.IsNullOrWhiteSpace(displayName))
            {
                Debug.LogWarning($"Category '{name}' has no display name.", this);
            }

            if (string.IsNullOrWhiteSpace(shortCode) || shortCode.Length != 3)
            {
                Debug.LogWarning($"Category '{name}' should have a 3-letter shortcode.", this);
            }

            shortCode = shortCode.ToUpperInvariant();

            // --- Duplicate check (project-wide) ---
            string[] guids = AssetDatabase.FindAssets("t:QuestionCategorySO");

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var other = AssetDatabase.LoadAssetAtPath<QuestionCategorySO>(path);

                if (other == null || other == this)
                    continue;

                if (other.categoryId == this.categoryId)
                {
                    Debug.LogError(
                        $"Duplicate categoryId '{categoryId}' found in '{name}' and '{other.name}'",
                        this
                    );
                }

                if (other.shortCode == this.shortCode)
                {
                    Debug.LogError(
                        $"Duplicate shortCode '{shortCode}' found in '{name}' and '{other.name}'",
                        this
                    );
                }
            }
        }
#endif
    }

}