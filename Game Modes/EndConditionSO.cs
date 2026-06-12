using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    public abstract class EndConditionSO : ScriptableObject
    {
        public abstract EndConditionRuntime CreateRuntime();
    }
}