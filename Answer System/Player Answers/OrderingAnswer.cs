using System.Collections.Generic;

namespace SeanWelton.Games.Quiz
{
    public class OrderingAnswer : PlayerAnswer
    {
        public IReadOnlyList<string> OrderedItemIds { get; }

        public OrderingAnswer(string questionId, IReadOnlyList<string> orderedItemIds) : base(questionId)
        {
            OrderedItemIds = orderedItemIds;
        }
    }
}