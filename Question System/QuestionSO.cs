using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    public abstract class QuestionSO : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string id;

        [Header("Content (Required)")]
        [SerializeField, TextArea] protected string prompt;

        [Header("Category")]
        [SerializeField] private QuestionCategorySO category;

        [Header("Optional Media")]
        [SerializeField] private QuestionMedia media;

        [Header("Meta")]
        [SerializeField] private string explanation;

        [Header("Gameplay")]
        [SerializeField] private bool shuffleOptions = false;
        [SerializeField] private int basePoints = 1;
        [SerializeField] private float timeLimit = 30f;

        public string Id => id;
        public virtual string Prompt => prompt;
        public QuestionCategorySO Category => category;

        public bool HasMedia => media != null && media.Type != QuestionMediaType.None;
        public QuestionMedia Media => media;

        public string Explanation => explanation;

        public bool ShuffleOptions => shuffleOptions;
        public int BasePoints => basePoints;
        public float TimeLimit => timeLimit;

        public abstract QuestionType Type { get; }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                Debug.LogWarning($"Question '{name}' has no prompt text.", this);
            }

            if (category == null)
            {
                Debug.LogWarning($"Question '{name}' has no category assigned.", this);
            }

            if (media != null && !media.IsValid())
            {
                Debug.LogWarning($"Question '{name}' has invalid media configuration.", this);
            }
        }
#endif
    }
}