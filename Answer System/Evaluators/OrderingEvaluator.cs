namespace SeanWelton.Games.Quiz
{
    public class OrderingEvaluator : IQuestionEvaluator
    {
        public bool CanEvaluate(QuestionSO question, PlayerAnswer answer)
        {
            return question is OrderingQuestionSO && answer is OrderingAnswer;
        }

        public AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options)
        {
            var orderingQuestion = (OrderingQuestionSO)question;
            var orderingAnswer = (OrderingAnswer)answer;

            if (orderingQuestion.CorrectOrder.Count != orderingAnswer.OrderedItemIds.Count)
            {
                return new AnswerResult(false, 0, orderingQuestion.Explanation);
            }

            for (int i = 0; i < orderingQuestion.CorrectOrder.Count; i++)
            {
                if (orderingQuestion.CorrectOrder[i].Id != orderingAnswer.OrderedItemIds[i])
                {
                    return new AnswerResult(false, 0, orderingQuestion.Explanation);
                }
            }

            return new AnswerResult(true, orderingQuestion.BasePoints, "Correct!");
        }
    }
}