using System.Collections.Generic;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    public class QuestionEvaluatorRegistry
    {
        private readonly List<IQuestionEvaluator> evaluators = new();

        public QuestionEvaluatorRegistry()
        {
            // TODO reflection for automatic complete list
            evaluators.Add(new SingleChoiceEvaluator());
            evaluators.Add(new MultipleChoiceEvaluator());
            evaluators.Add(new NumericEstimationEvaluator());
            evaluators.Add(new DateEstimationEvaluator());
            evaluators.Add(new OrderingEvaluator());
            evaluators.Add(new MatchingEvaluator());
        }

        public AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options)
        {
            foreach (var evaluator in evaluators)
            {
                if (evaluator.CanEvaluate(question, answer))
                {
                    return evaluator.Evaluate(question, answer, options);
                }
            }

            Debug.LogError($"No evaluator found for question type '{question.Type}' and answer type '{answer.GetType().Name}'.");

            return new AnswerResult(false, 0, "This answer could not be evaluated.");
        }
    }
}