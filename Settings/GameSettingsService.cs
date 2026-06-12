using UnityEngine;

namespace SeanWelton.Games.Quiz
{
    public class GameSettingsService
    {
        private const string SettingsKey = "quiz_game_settings_v1";

        public PersistentGameSettings CurrentSettings { get; private set; }

        public GameSettingsService()
        {
            Load();
        }

        public void Load()
        {
            if (!PlayerPrefs.HasKey(SettingsKey))
            {
                CurrentSettings = CreateDefaultSettings();
                Save();
                return;
            }

            string json = PlayerPrefs.GetString(SettingsKey);

            try
            {
                CurrentSettings = JsonUtility.FromJson<PersistentGameSettings>(json);
            }
            catch
            {
                Debug.LogWarning("Failed to load game settings. Default settings will be used.");
                CurrentSettings = CreateDefaultSettings();
            }

            if (CurrentSettings == null)
            {
                CurrentSettings = CreateDefaultSettings();
            }

            CurrentSettings.EnsureValid();
        }

        public void Save()
        {
            CurrentSettings.EnsureValid();

            string json = JsonUtility.ToJson(CurrentSettings, true);

            PlayerPrefs.SetString(SettingsKey, json);
            PlayerPrefs.Save();
        }

        public void ResetToDefaults()
        {
            CurrentSettings = CreateDefaultSettings();
            Save();
        }

        public void SetEstimationToleranceEnabled(bool enabled)
        {
            CurrentSettings.useEstimationTolerance = enabled;
            Save();
        }

        public void SetMediaQuestionsAllowed(bool allowed)
        {
            CurrentSettings.allowMediaQuestions = allowed;
            Save();
        }

        public void SetQuestionTypeEnabled(QuestionType questionType, bool enabled)
        {
            CurrentSettings.SetQuestionTypeEnabled(questionType, enabled);
            Save();
        }

        public GameSessionOptions CreateSessionOptions()
        {
            CurrentSettings.EnsureValid();

            return new GameSessionOptions(
                CurrentSettings.useEstimationTolerance,
                CurrentSettings.allowMediaQuestions,
                CurrentSettings.enabledQuestionTypes
            );
        }

        private PersistentGameSettings CreateDefaultSettings()
        {
            return new PersistentGameSettings();
        }
    }
}