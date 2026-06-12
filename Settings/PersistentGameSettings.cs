using System;
using System.Collections.Generic;
using System.Linq;

namespace SeanWelton.Games.Quiz
{
    [Serializable]
    public class PersistentGameSettings
    {
        public bool useEstimationTolerance = true;
        public bool allowMediaQuestions = true;

        public List<QuestionType> enabledQuestionTypes = new()
    {
        QuestionType.SingleChoice,
        QuestionType.MultipleChoice,
        QuestionType.NumericEstimation,
        QuestionType.DateEstimation,
        QuestionType.Ordering,
        QuestionType.Matching
    };

        public bool IsQuestionTypeEnabled(QuestionType questionType)
        {
            return enabledQuestionTypes != null && enabledQuestionTypes.Contains(questionType);
        }

        public void SetQuestionTypeEnabled(QuestionType questionType, bool enabled)
        {
            enabledQuestionTypes ??= new List<QuestionType>();

            if (enabled)
            {
                if (!enabledQuestionTypes.Contains(questionType))
                    enabledQuestionTypes.Add(questionType);
            }
            else
            {
                enabledQuestionTypes.Remove(questionType);
            }
        }

        public void EnsureValid()
        {
            enabledQuestionTypes ??= new List<QuestionType>();

            enabledQuestionTypes = enabledQuestionTypes
                .Distinct()
                .ToList();

            if (enabledQuestionTypes.Count == 0)
            {
                enabledQuestionTypes.Add(QuestionType.SingleChoice);
            }
        }
    }
}