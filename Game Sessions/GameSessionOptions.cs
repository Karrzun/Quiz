using System.Collections.Generic;
using System.Linq;

namespace SeanWelton.Games.Quiz
{
    public class GameSessionOptions
    {
        public bool UseEstimationTolerance { get; }
        public bool AllowMediaQuestions { get; }

        public IReadOnlyCollection<QuestionType> EnabledQuestionTypes { get; }

        public GameSessionOptions(bool useEstimationTolerance, bool allowMediaQuestions, IReadOnlyCollection<QuestionType> enabledQuestionTypes)
        {
            UseEstimationTolerance = useEstimationTolerance;
            AllowMediaQuestions = allowMediaQuestions;
            EnabledQuestionTypes = enabledQuestionTypes;
        }

        public bool IsQuestionTypeEnabled(QuestionType questionType)
        {
            return EnabledQuestionTypes == null ||
                   EnabledQuestionTypes.Count == 0 ||
                   EnabledQuestionTypes.Contains(questionType);
        }

        public bool IsQuestionAllowed(QuestionSO question)
        {
            if (question == null)
                return false;

            if (!IsQuestionTypeEnabled(question.Type))
                return false;

            if (!AllowMediaQuestions && question.HasMedia)
                return false;

            return true;
        }
    }
}