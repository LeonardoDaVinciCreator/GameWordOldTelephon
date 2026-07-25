
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Localization
{
    public static class LocalizationTranslator
    {
        public static string GetLocalizedString(string key, string tableName = "Levels")
        {
            var localizedString = LocalizationSettings.StringDatabase.GetLocalizedString(tableName, key);

            if (string.IsNullOrEmpty(localizedString))
            {
                Debug.LogWarning($"DataManager: Не найден перевод для ключа '{key}' в таблице '{tableName}'");

                return $"[{key}]";
            }

            return localizedString;
        }
    }
}