using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "FullyRandomSelectionRule", menuName = "Quiz/Selection/Fully Random")]
    public class FullyRandomSelectionRuleSO : QuestionSelectionRuleSO
    {
        [SerializeField, Min(1)] private int questionCount = 50;

        public override List<QuestionSO> SelectQuestions(IReadOnlyCollection<QuestionDatabaseSO> databases, GameSessionOptions options)
        {
            List<QuestionSO> selectedQuestions = databases
                .Where(database => database != null)
                .SelectMany(database => database.Questions)
                .Where(question => IsAllowedByOptions(question, options))
                .OrderBy(_ => Random.value)
                .Take(questionCount)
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
                    string newFileName = $"sel_random_{questionCount}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }
}