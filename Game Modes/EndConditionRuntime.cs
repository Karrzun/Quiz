namespace SeanWelton.Games.Quiz
{
    public abstract class EndConditionRuntime
    {
        public abstract bool IsMet { get; }
        public abstract string EndReason { get; }

        public virtual void OnQuestionAnswered(AnswerResult result) { }
        public virtual void OnQuestionStarted(QuestionSO question) { }
        public virtual void Tick(float deltaTime) { }
        public virtual void EndManually() { }
    }

}