using System.Collections.Generic;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CreateAssetMenu(fileName = "GameMode", menuName = "Quiz/Game Mode")]
    public class GameModeSO : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string modeId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea] private string description;

        [Header("Question Sources")]
        [SerializeField] private List<QuestionDatabaseSO> availableDatabases = new();

        [Header("Rules")]
        [SerializeField] private QuestionSelectionRuleSO selectionRule;
        [SerializeField] private List<EndConditionSO> endConditions = new();
        [SerializeField] private ScoringRuleSO scoringRule;

        public string ModeId => modeId;
        public string DisplayName => displayName;
        public string Description => description;

        public IReadOnlyList<QuestionDatabaseSO> AvailableDatabases => availableDatabases;

        public QuestionSelectionRuleSO SelectionRule => selectionRule;
        public IReadOnlyList<EndConditionSO> EndConditions => endConditions;
        public ScoringRuleSO ScoringRule => scoringRule;

#if UNITY_EDITOR
        protected void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
                    string newFileName = $"{displayName}";
                    UnityEditor.AssetDatabase.RenameAsset(assetPath, newFileName);
                }
            };
        }
#endif
    }

}