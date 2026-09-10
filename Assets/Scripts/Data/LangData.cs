
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "Languages", menuName = "Localization/Languages")]
    public class LangData: ScriptableObject
    {
        [SerializeField] private List<LanguageEntry> _languages = new List<LanguageEntry>();

        private Dictionary<string, LanguageEntry> _languageDict;

        public List<LanguageEntry> Languages => _languages;

        public void Initialize()
        {
            _languageDict = new Dictionary<string, LanguageEntry>();
            foreach (var entry in _languages)
            {
                if (!_languageDict.ContainsKey(entry.LanguageCode))
                    _languageDict.Add(entry.LanguageCode, entry);
            }
        }

        public string GetLanguageCodeBySystemLanguage(SystemLanguage systemLanguage)
        {
            foreach (var entry in _languages)
            {
                if (entry.SystemLanguage == systemLanguage)
                    return entry.LanguageCode;
            }
            
            // Если не найден - возвращаем дефолтный
            return _languages.Count > 0 ? _languages[0].LanguageCode : "en";
        }

        public bool IsLanguageSupported(string langCode)
        {
            if (_languageDict == null) Initialize();
            return _languageDict != null && _languageDict.ContainsKey(langCode);
        }

        public string GetLanguageDisplayName(string langCode)
        {
            if (_languageDict == null) Initialize();
            
            if (_languageDict != null && _languageDict.TryGetValue(langCode, out var entry))
                return entry.DisplayName;
            
            return langCode;
        }

        public string GetAlphabet(string langCode)
        {
            if (_languageDict == null) Initialize();
            if (_languageDict != null && _languageDict.TryGetValue(langCode, out var entry))
                return entry.Alphabet;
            return "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        }
    }

    [Serializable]
    public class LanguageEntry
    {
        [Tooltip("Код языка (ru, en, tr и т.д.)")]
        public string LanguageCode;
        
        [Tooltip("Системный язык Unity")]
        public SystemLanguage SystemLanguage;
        
        [Tooltip("Отображаемое название на языке")]
        public string DisplayName;

        public string Alphabet;
    }
}