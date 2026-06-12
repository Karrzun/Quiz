using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [System.Serializable]
    public class AnswerOption
    {
        [SerializeField] private string id;
        [SerializeField] private string text;

        public string Id => id;
        public string Text => text;
    }
}