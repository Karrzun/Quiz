using UnityEngine;


namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "QuestionTypeDisplayDataSO", menuName = "Quiz/Question Type Display Data")]
    public class QuestionTypeDisplayDataSO : ScriptableObject
    {
        [SerializeField] private QuestionType questionType;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;

        public QuestionType QuestionType => questionType;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
    }
}