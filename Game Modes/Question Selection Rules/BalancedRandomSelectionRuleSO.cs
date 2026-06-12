using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "BalancedRandomSelectionRule", menuName = "Quiz/Selection/Balanced Random")]
    public class BalancedRandomSelectionRuleSO : QuestionSelectionRuleSO
    {
        [SerializeField, Min(1)] private int totalQuestionCount = 50;

        public override List<QuestionSO> SelectQuestions(IReadOnlyCollection<QuestionDatabaseSO> databases, GameSessionOptions options)
        {
            var categoryQuestionPools = databases
                        .Where(database => database != null)
                        .Select(database => new
                        {
                            Database = database,
                            Questions = database.Questions
                                .Where(question => IsAllowedByOptions(question, options))
                                .OrderBy(_ => Random.value)
                                .ToList()
                        })
                        .Where(pool => pool.Questions.Count > 0)
                        .ToList();

            if (categoryQuestionPools.Count == 0)
            {
                Debug.LogWarning("No valid questions available after filtering by question type.", this);
                return new List<QuestionSO>();
            }

            int categoryCount = categoryQuestionPools.Count;
            int baseQuestionsPerCategory = totalQuestionCount / categoryCount;
            int remainingQuestions = totalQuestionCount % categoryCount;

            List<QuestionSO> selectedQuestions = new List<QuestionSO>();

            var shuffledPools = categoryQuestionPools
                .OrderBy(_ => Random.value)
                .ToList();

            foreach (var pool in shuffledPools)
            {
                int questionsToTake = baseQuestionsPerCategory;

                if (remainingQuestions > 0)
                {
                    questionsToTake++;
                    remainingQuestions--;
                }

                selectedQuestions.AddRange(pool.Questions.Take(questionsToTake));
            }

            selectedQuestions = selectedQuestions
                .OrderBy(_ => Random.value)
                .ToList();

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
                    string newFileName = $"sel_balanced_{totalQuestionCount}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }
}