using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public class MatchingAnswer : PlayerAnswer
    {
        public IReadOnlyList<SubmittedMatchingPair> SubmittedPairs { get; }

        public MatchingAnswer(string questionId, IReadOnlyList<SubmittedMatchingPair> submittedPairs) : base(questionId)
        {
            SubmittedPairs = submittedPairs;
        }
    }

    public class SubmittedMatchingPair
    {
        public string LeftId { get; }
        public string RightId { get; }

        public SubmittedMatchingPair(string leftId, string rightId)
        {
            LeftId = leftId;
            RightId = rightId;
        }
    }

}