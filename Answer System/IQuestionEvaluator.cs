namespace SeanWelton.Games.Quiz
{
    public interface IQuestionEvaluator
    {
        bool CanEvaluate(QuestionSO question, PlayerAnswer answer);
        AnswerResult Evaluate(QuestionSO question, PlayerAnswer answer, GameSessionOptions options);
    }

}