using System.Collections.Generic;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "OrderingQuestion", menuName = "Quiz/Questions/Ordering")]
    public class OrderingQuestionSO : QuestionSO
    {
        [SerializeField] private List<OrderingItem> correctOrder;

        public IReadOnlyList<OrderingItem> CorrectOrder => correctOrder;

        public override QuestionType Type => QuestionType.Ordering;

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
                    string newFileName = $"que_{Category.ShortCode.ToLower()}_ord_{correctOrder.Count}_{Id}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }

    [System.Serializable]
    public class OrderingItem
    {
        [SerializeField] private string id;
        [SerializeField] private string text;

        public string Id => id;
        public string Text => text;
    }
}