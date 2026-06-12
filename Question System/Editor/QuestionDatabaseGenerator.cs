using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;


namespace SeanWelton.Games.Quiz
{
    public static class QuestionDatabaseGenerator
    {
        private const string DatabaseFolderPath = "Assets/Quiz/Question Databases";
        private const string QuestionFolderPath = "Assets/Quiz/Questions";

        [MenuItem("Quiz/Generate Category Question Databases")]
        public static void GenerateDatabases()
        {
            EnsureFolderExists(DatabaseFolderPath);

            string[] categoryGuids = AssetDatabase.FindAssets("t:QuestionCategorySO");

            foreach (string guid in categoryGuids)
            {
                string categoryPath = AssetDatabase.GUIDToAssetPath(guid);
                QuestionCategorySO category = AssetDatabase.LoadAssetAtPath<QuestionCategorySO>(categoryPath);

                if (category == null)
                    continue;

                CreateDatabaseForCategory(category);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Category question databases generated.");
        }

        private static void CreateDatabaseForCategory(QuestionCategorySO category)
        {
            string assetName = $"qdb_{category.name}.asset";
            string assetPath = Path.Combine(DatabaseFolderPath, assetName).Replace("\\", "/");

            if (File.Exists(assetPath))
            {
                Debug.LogWarning($"Database already exists: {assetPath}");
                return;
            }

            QuestionDatabaseSO database = ScriptableObject.CreateInstance<QuestionDatabaseSO>();
            SerializedObject serializedDatabase = new SerializedObject(database);
            serializedDatabase.FindProperty("category").objectReferenceValue = category;
            serializedDatabase.ApplyModifiedProperties();

            AssetDatabase.CreateAsset(database, assetPath);
        }

        [MenuItem("Quiz/Update Question Databases")]
        public static void UpdateDatabases()
        {
            Debug.Log("Updating category question databases. This might take some time. Please do not close the application.");
            int succesful = 0;

            EnsureFolderExists(QuestionFolderPath);

            string[] databaseGuids = AssetDatabase.FindAssets("t:QuestionDatabaseSO");
            List<QuestionSO> questionList = GenerateQuestionAssetList();
            int totalQuestionCount = 0;

            foreach (string guid in databaseGuids)
            {
                string databasePath = AssetDatabase.GUIDToAssetPath(guid);
                QuestionDatabaseSO database = AssetDatabase.LoadAssetAtPath<QuestionDatabaseSO>(databasePath);

                if (database == null)
                {
                    Debug.LogWarning(database.Category.DisplayName + " database not found.");
                    continue;
                }

                List<QuestionSO> categoryQuestions = questionList.Where(q => q.Category == database.Category).ToList();
                database.SetQuestionList(categoryQuestions);
                EditorUtility.SetDirty(database);
                succesful++;
                totalQuestionCount += database.Questions.Count;
                Debug.Log($"{database.Category.DisplayName} database updated => {database.Questions.Count} questions.");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Process finished. {succesful}/{databaseGuids.Length} databases updated => {totalQuestionCount} questions.");
        }

        private static List<QuestionSO> GenerateQuestionAssetList()
        {
            List<QuestionSO> list = new List<QuestionSO>();

            foreach (string guid in AssetDatabase.FindAssets("t:QuestionSO"))
            {
                string questionPath = AssetDatabase.GUIDToAssetPath(guid);
                QuestionSO question = AssetDatabase.LoadAssetAtPath<QuestionSO>(questionPath);

                if (question == null) continue;

                list.Add(question);
            }

            return list;
        }

        private static void EnsureFolderExists(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
                return;

            string[] parts = path.Split('/');
            string current = parts[0];

            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";

                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}