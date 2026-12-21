using System;
using System.Collections.Generic;
using System.Linq;
using Localization;
using Manager;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace UI.MainMenu
{
    public class MainMenuModel : IMainMenuModel
    {
        private const string TableName = "UI";
        private const string CategoryKeyPrefix = "category_";

        public event Action OnLanguageChanged;

        public IReadOnlyList<CategoryType> Categories { get; }
        public bool IsSoundOn => SoundManager.Instance.IsSoundOn;
        public bool IsMusicOn => SoundManager.Instance.IsMusicOn;
        public string CurrentLanguageCode => LanguageManager.Instance.CurrentLanguage;

        public MainMenuModel()
        {
            Categories = Enum.GetValues(typeof(CategoryType))
                .Cast<CategoryType>()
                .Where(c => c != CategoryType.All)
                .ToList()
                .AsReadOnly();
        }

        public string CurrentLanguageDisplay
        {
            get
            {
                string code = CurrentLanguageCode;
                return code == "ru" ? "Русский" : code == "en" ? "English" : code;
            }
        }

        public string GetLocalizedCategoryName(CategoryType category)
        {
            string key = CategoryKeyPrefix + category.ToString().ToLower();
            string localized = LocalizationTranslator.GetLocalizedString(key, TableName);
            return string.IsNullOrEmpty(localized) ? category.ToString() : localized;
        }

        public string GetLocalizedUIString(string key)
        {
            return LocalizationTranslator.GetLocalizedString(key, TableName);
        }

        public void SetSoundEnabled(bool enabled) => SoundManager.Instance.SetSoundEnabled(enabled);
        public void SetMusicEnabled(bool enabled) => SoundManager.Instance.SetMusicEnabled(enabled);

        public void SwitchToNextLanguage()
        {
            var locales = LocalizationSettings.AvailableLocales.Locales;
            string currentCode = CurrentLanguageCode;
            int index = locales.FindIndex(l => l.Identifier.Code == currentCode);
            int nextIndex = (index + 1) % locales.Count;
            string nextCode = locales[nextIndex].Identifier.Code;
            LanguageManager.Instance.SetLanguageByCode(nextCode);
        }

        public void StartGame(CategoryType category)
        {
            SoundManager.Instance.PlayClick();
            GameManager.Instance.StartGame(category);
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
    }
}