#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    [CustomEditor(typeof(NumericEstimationQuestionSO))]
    public class NumericEstimationQuestionSOEditor : Editor
    {
        private SerializedProperty numericFormat;

        private SerializedProperty integerCorrectValue;
        private SerializedProperty floatCorrectValue;

        private SerializedProperty absoluteTolerance;
        private SerializedProperty relativeTolerance;

        private void OnEnable()
        {
            numericFormat = serializedObject.FindProperty("numericFormat");

            integerCorrectValue = serializedObject.FindProperty("integerCorrectValue");
            floatCorrectValue = serializedObject.FindProperty("floatCorrectValue");

            absoluteTolerance = serializedObject.FindProperty("absoluteTolerance");
            relativeTolerance = serializedObject.FindProperty("relativeTolerance");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DrawBaseQuestionFields();

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Numeric Estimation", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(numericFormat);

            NumericFormat selectedFormat =
                (NumericFormat)numericFormat.enumValueIndex;

            EditorGUILayout.Space(5);

            switch (selectedFormat)
            {
                case NumericFormat.None:
                    EditorGUILayout.HelpBox(
                        "Select Integer or Float before using this question in a game.",
                        MessageType.Warning
                    );
                    break;

                case NumericFormat.Integer:
                    DrawIntegerFields();
                    DrawToleranceFields();
                    break;

                case NumericFormat.Float:
                    DrawFloatFields();
                    DrawToleranceFields();
                    break;
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawIntegerFields()
        {
            EditorGUILayout.LabelField("Integer Value", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(
                integerCorrectValue,
                new GUIContent("Correct Value")
            );
        }

        private void DrawFloatFields()
        {
            EditorGUILayout.LabelField("Float Value", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(
                floatCorrectValue,
                new GUIContent("Correct Value")
            );
        }

        private void DrawToleranceFields()
        {
            EditorGUILayout.Space(5);
            EditorGUILayout.LabelField("Tolerance", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(
                absoluteTolerance,
                new GUIContent("Absolute Tolerance")
            );

            EditorGUILayout.PropertyField(
                relativeTolerance,
                new GUIContent("Relative Tolerance")
            );

            EditorGUILayout.HelpBox(
                "Relative tolerance uses decimal notation: 0.1 = 10%, 0.05 = 5%, 0.01 = 1%.",
                MessageType.Info
            );
        }

        private void DrawBaseQuestionFields()
        {
            SerializedProperty property = serializedObject.GetIterator();

            bool enterChildren = true;

            while (property.NextVisible(enterChildren))
            {
                enterChildren = false;

                if (property.name == "m_Script")
                {
                    using (new EditorGUI.DisabledScope(true))
                    {
                        EditorGUILayout.PropertyField(property, true);
                    }

                    continue;
                }

                if (property.name == "numericFormat" ||
                    property.name == "integerCorrectValue" ||
                    property.name == "floatCorrectValue" ||
                    property.name == "absoluteTolerance" ||
                    property.name == "relativeTolerance")
                {
                    continue;
                }

                EditorGUILayout.PropertyField(property, true);
            }
        }
    }
#endif
}