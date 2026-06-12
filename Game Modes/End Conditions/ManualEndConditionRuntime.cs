namespace SeanWelton.Games.Quiz
{
    public class ManualEndConditionRuntime : EndConditionRuntime
    {
        private bool endedManually;

        public override bool IsMet => endedManually;
        public override string EndReason => "Ended manually.";

        public override void EndManually()
        {
            endedManually = true;
        }
    }

}