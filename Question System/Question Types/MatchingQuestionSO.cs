using System.Collections.Generic;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "MatchingQuestion", menuName = "Quiz/Questions/Matching")]
    public class MatchingQuestionSO : QuestionSO
    {
        [SerializeField] private List<MatchingPair> correctPairs;

        public IReadOnlyList<MatchingPair> CorrectPairs => correctPairs;

        public override QuestionType Type => QuestionType.Matching;

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
                    string newFileName = $"que_{Category.ShortCode.ToLower()}_mat_{correctPairs.Count}_{Id}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }


    [System.Serializable]
    public class MatchingPair
    {
        [SerializeField] private string leftId;
        [SerializeField] private string leftText;

        [SerializeField] private string rightId;
        [SerializeField] private string rightText;

        public string LeftId => leftId;
        public string LeftText => leftText;

        public string RightId => rightId;
        public string RightText => rightText;
    }
}