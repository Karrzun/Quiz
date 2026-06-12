using System.Collections.Generic;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "SingleChoiceQuestion", menuName = "Quiz/Questions/Single Choice")]
    public class SingleChoiceQuestionSO : QuestionSO
    {
        [SerializeField] private List<AnswerOption> options;
        [SerializeField] private string correctAnswerId;

        public IReadOnlyList<AnswerOption> Options => options;
        public string CorrectAnswerId => correctAnswerId;

        public override QuestionType Type => QuestionType.SingleChoice;

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
                    string newFileName = $"que_{Category.ShortCode.ToLower()}_sin_{Options.Count}_{Id}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }
}