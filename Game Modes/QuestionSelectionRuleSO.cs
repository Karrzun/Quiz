using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    public abstract class QuestionSelectionRuleSO : ScriptableObject
    {
        public abstract List<QuestionSO> SelectQuestions(IReadOnlyCollection<QuestionDatabaseSO> databases, GameSessionOptions options);

        protected bool IsAllowedByOptions(QuestionSO question, GameSessionOptions options)
        {
            if (question == null)
                return false;

            if (options == null)
                return true;

            return options.IsQuestionAllowed(question);
        }

        protected void LogSelectedCategories(IReadOnlyList<QuestionSO> selectedQuestions)
        {
            if (selectedQuestions == null || selectedQuestions.Count == 0)
            {
                Debug.Log($"[{name}] No questions selected.", this);
                return;
            }

            var categoryGroups = selectedQuestions
                .Where(question => question != null && question.Category != null)
                .GroupBy(question => question.Category)
                .Select(group => new
                {
                    Category = group.Key,
                    Count = group.Count()
                })
                .OrderBy(group => group.Category.DisplayName)
                .ToList();

            string categorySummary = string.Join(
                ", ",
                categoryGroups.Select(group => $"{group.Count} {group.Category.DisplayName}")
            );

            Debug.Log($"[{name}] Selected {selectedQuestions.Count} questions from {categoryGroups.Count} categories: {categorySummary}", this);
        }
    }
}