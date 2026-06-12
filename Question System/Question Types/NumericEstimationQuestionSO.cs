using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "NumericEstimationQuestion", menuName = "Quiz/Questions/Numeric Estimation")]
    public class NumericEstimationQuestionSO : QuestionSO
    {
        private const string yearExplanation = "(Positive numbers represent A.D., and negative numbers represent B.C.)";


        [Header("Numeric Format")]
        [SerializeField] private NumericFormat numericFormat = NumericFormat.None;

        [Header("Integer Estimation")]
        [SerializeField] private int integerCorrectValue;

        [Header("Float Estimation")]
        [SerializeField] private float floatCorrectValue;

        [Header("Tolerance")]
        [SerializeField, Min(0f)] private float absoluteTolerance;
        [SerializeField, Min(0f)] private float relativeTolerance;

        [Header("QoL Info")]
        [SerializeField] private bool addYearExplanation = false;

        public override string Prompt => prompt + (addYearExplanation ? $"\n{yearExplanation}" : "");

        public string TolerancePrompt
        {
            get
            {
                return (relativeTolerance > 0)
                    ? $"\n[Tolerance: ±{(relativeTolerance * 100).ToString("0.#")}%]"
                    : $"\n[Tolerance: ±{absoluteTolerance.ToString("0.####")}]";
            }
        }

        public NumericFormat Format => numericFormat;

        public int IntegerCorrectValue => integerCorrectValue;
        public float FloatCorrectValue => floatCorrectValue;

        public float AbsoluteTolerance => absoluteTolerance;
        public float RelativeTolerance => relativeTolerance;

        public float CorrectValue
        {
            get
            {
                return numericFormat switch
                {
                    NumericFormat.Integer => integerCorrectValue,
                    NumericFormat.Float => floatCorrectValue,
                    _ => 0f
                };
            }
        }

        public override QuestionType Type => QuestionType.NumericEstimation;

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();

            if (numericFormat == NumericFormat.None)
            {
                Debug.LogWarning(
                    $"Numeric estimation question '{name}' has no numeric format selected.",
                    this
                );
            }

            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this == null)
                    return;

                if (Category == null)
                    return;

                if (string.IsNullOrWhiteSpace(Id))
                    return;

                string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);

                if (string.IsNullOrWhiteSpace(assetPath))
                    return;

                string newFileName = $"que_{Category.ShortCode.ToLower()}_num_{Id}";
                UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
            };
        }
#endif
    }

    public enum NumericFormat
    {
        None,
        Integer,
        Float
    }
}