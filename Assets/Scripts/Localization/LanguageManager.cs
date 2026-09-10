using Data;
using Manager;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Localization
{
    public class LanguageManager : ManagerBase<LanguageManager>
    {
        [SerializeField] private LangData _langData;
        [SerializeField] private string _defaultLanguage = "en";

        [SerializeField] private string _currentLanguage;
        public string CurrentLanguage => _currentLanguage;

        protected override void Awake()
        {
            base.Awake();

            _langData.Initialize();

            LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;

            LoadLanguage();
        }

        private void OnDestroy()
        {
            LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
        }

        private void OnSelectedLocaleChanged(Locale newLocale)
        {
            string langCode = newLocale.Identifier.Code;
            _currentLanguage = langCode;
            PlayerPrefs.SetString("Language", _currentLanguage);
            PlayerPrefs.Save();
            Events.EventSystem.RaiseLanguageChanged();
        }

        private void LoadLanguage()
        {
            if (PlayerPrefs.HasKey("Language"))
            {
                _currentLanguage = PlayerPrefs.GetString("Language");
                
                if (!_langData.IsLanguageSupported(_currentLanguage))
                {
                    Debug.LogWarning($"Language '{_currentLanguage}' not supported, using default.");
                    _currentLanguage = _defaultLanguage;
                }
            }
            else
            {
                _currentLanguage = GetSystemLanguage();
            }
            
            SetLanguageByCode(_currentLanguage);
        }

        private string GetSystemLanguage()
        {
            string langCode = _langData.GetLanguageCodeBySystemLanguage(Application.systemLanguage);
                        
            if (_langData.IsLanguageSupported(langCode))
                return langCode;            
            
            Debug.Log($"LanguageManager: Язык не поддерживается, дефолтный язык");
            return _defaultLanguage;
        }

        public void SetLanguageByCode(string langCode)
        {
            if (string.IsNullOrEmpty(langCode) || !_langData.IsLanguageSupported(langCode))
            {
                Debug.LogWarning("LanguageManager: пустая строка или язык не поддерживается, используется дефолтный язык");
                langCode = _defaultLanguage;
            }

            _currentLanguage = langCode;
            
            var locale = LocalizationSettings.AvailableLocales.GetLocale(langCode);
            if (locale != null)
            {
                LocalizationSettings.SelectedLocale = locale;
                Debug.LogWarning($"LanguageManager: выставлен {langCode}");
            }
            
            PlayerPrefs.SetString("Language", _currentLanguage);
            PlayerPrefs.Save();

            Events.EventSystem.RaiseLanguageChanged();
        }
        
        public void SetLanguageByIndex(int index)
        {
            if (index >= 0 && index < LocalizationSettings.AvailableLocales.Locales.Count)
            {
                var locale = LocalizationSettings.AvailableLocales.Locales[index];
                SetLanguageByCode(locale.Identifier.Code);
            }
            else
            {
                Debug.Log("LanguageManager: Неверный индекс");
            }
        }

        public string GetLanguageDisplayName(string langCode)
        {
            return _langData != null 
                ? _langData.GetLanguageDisplayName(langCode) 
                : langCode;
        }

        public string GetCurrentAlphabet()
        {
            return _langData.GetAlphabet(_currentLanguage);
        }
    }
}