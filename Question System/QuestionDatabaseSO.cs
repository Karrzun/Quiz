using System.Collections.Generic;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "QuestionDatabase", menuName = "Quiz/Question Database")]
    public class QuestionDatabaseSO : ScriptableObject
    {
        [Header("Category")]
        [SerializeField] private QuestionCategorySO category;

        [Header("Questions")]
        [SerializeField] private List<QuestionSO> questions = new();

        public QuestionCategorySO Category => category;
        public IReadOnlyList<QuestionSO> Questions => questions;


        public void SetQuestionList(List<QuestionSO> questions)
        {
            this.questions.Clear();
            this.questions.AddRange(questions);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (category == null)
            {
                Debug.LogWarning($"Question database '{name}' has no category assigned.", this);
                return;
            }

            foreach (QuestionSO question in questions)
            {
                if (question == null)
                    continue;

                if (question.Category != category)
                {
                    Debug.LogError(
                        $"Question '{question.name}' has category " +
                        $"'{question.Category?.DisplayName ?? "None"}', " +
                        $"but is placed in database '{name}' for category '{category.DisplayName}'.",
                        this
                    );
                }
            }
        }
#endif
    }
}