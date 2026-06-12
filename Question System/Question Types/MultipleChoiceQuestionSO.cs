using System.Collections.Generic;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "MultipleChoiceQuestion", menuName = "Quiz/Questions/Multiple Choice")]
    public class MultipleChoiceQuestionSO : QuestionSO
    {
        [SerializeField] private List<AnswerOption> options;
        [SerializeField] private List<string> correctAnswerIds;

        public IReadOnlyList<AnswerOption> Options => options;
        public IReadOnlyList<string> CorrectAnswerIds => correctAnswerIds;

        public override QuestionType Type => QuestionType.MultipleChoice;

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
                    string newFileName = $"que_{Category.ShortCode.ToLower()}_mul_{Options.Count}_{Id}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }
}