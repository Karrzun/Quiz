namespace SeanWelton.Games.Quiz
{
    public class QuestionCountEndConditionRuntime : EndConditionRuntime
    {
        private readonly int questionCount;
        private int answeredQuestions;

        public override bool IsMet => answeredQuestions >= questionCount;
        public override string EndReason => "Question limit reached.";

        public QuestionCountEndConditionRuntime(int questionCount)
        {
            this.questionCount = questionCount;
        }

        public override void OnQuestionAnswered(AnswerResult result)
        {
            answeredQuestions++;
        }
    }
}