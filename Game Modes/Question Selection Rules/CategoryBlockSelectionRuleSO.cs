using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "CategoryBlockSelection", menuName = "Quiz/Selection/Category Block")]
    public class CategoryBlockSelectionRuleSO : QuestionSelectionRuleSO
    {
        [Header("Category Selection")]
        [SerializeField, Min(1)] private int numberOfCategories = 5;

        [Header("Questions Per Category")]
        [SerializeField, Min(1)] private int questionsPerCategory = 5;

        public override List<QuestionSO> SelectQuestions(IReadOnlyCollection<QuestionDatabaseSO> databases, GameSessionOptions options)
        {
            // 1. Shuffle databases
            var shuffledDatabases = databases
                .Where(db => db != null)
                .OrderBy(_ => Random.value)
                .ToList();

            // 2. Select databases
            var selectedDatabases = shuffledDatabases.Take(numberOfCategories);
            List<QuestionSO> selectedQuestions = new();

            // 3. Select questions per database
            foreach (var db in selectedDatabases)
            {
                var questions = db.Questions
                    .Where(q => q != null)
                    .OrderBy(_ => Random.value)
                    .Take(questionsPerCategory);

                selectedQuestions.AddRange(questions);
            }

#if UNITY_EDITOR
            LogSelectedCategories(selectedQuestions);
#endif

            return selectedQuestions;
        }

#if UNITY_EDITOR
        protected void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
                    string newFileName = $"sel_blocks_{numberOfCategories}_{questionsPerCategory}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }
}