using System;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "DateEstimationQuestion", menuName = "Quiz/Questions/Date Estimation")]
    public class DateEstimationQuestionSO : QuestionSO
    {
        [Header("Correct Date")]
        [SerializeField] private MonthDay correctDate = new MonthDay(1, 1);

        [Header("Tolerance")]
        [SerializeField, Min(0)] private int toleranceInDays = 5;

        public MonthDay CorrectDate => correctDate;
        public int ToleranceInDays => toleranceInDays;
        public override QuestionType Type => QuestionType.DateEstimation;

        public string TolerancePrompt
        {
            get
            {
                return toleranceInDays == 1
                    ? $"\n[Tolerance: ±1 day]"
                    : $"\n[Tolerance: ±{toleranceInDays} days]";
            }
        }


#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (correctDate == null)
            {
                Debug.LogWarning($"Date estimation question '{name}' has no correct date.", this);
                return;
            }

            if (!correctDate.IsValid())
            {
                Debug.LogWarning(
                    $"Date estimation question '{name}' has an invalid month/day combination.",
                    this
                );
            }

            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
                    string newFileName = $"que_{Category.ShortCode.ToLower()}_dat_{Id}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }
}