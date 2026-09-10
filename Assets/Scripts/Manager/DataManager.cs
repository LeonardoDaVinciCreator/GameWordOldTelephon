using System;
using System.Collections.Generic;
using Data;
using Localization;
using UnityEditor.Build.Pipeline;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Manager
{    

    public enum CategoryType
    {
        Food,
        Animals,
        Transport,
        All
    }
    
    /// <summary>
    /// класс с хранением места хранения данных
    /// 
    /// Category - также должна называться папка с json
    /// </summary>
    [Serializable]
    public class LevelCategory
    {
        public CategoryType Category;
        public string NameTableWord;
        public string NameTableDescription;
    }    
    public class DataManager: ManagerBase<DataManager>
    {
        [Header("Пути к папкам данных в Resources")]
        [Tooltip("Начальная папка уровней")]
        [SerializeField] private string _levelsFolder = "Levels";
        [SerializeField] private string _nameJson = "levels_data";
        [SerializeField] private List<LevelCategory> _categories = new ();

        //Текущий список уровней
        private List<LevelDataJson> _levels = new ();
        public IReadOnlyList<LevelDataJson> Levels => _levels; 

        private Dictionary<CategoryType, LevelCategory> _categoryDict = new(); 

         private CategoryType _currentCategory; 

        protected override void Awake()
        {
            base.Awake();

            foreach (var cat in _categories)
                _categoryDict[cat.Category] = cat;            
        }

        public void LoadCategory(CategoryType category)
        {
            if(!_categoryDict.TryGetValue(category, out var config))
            {
                Debug.LogError($"DataManager: категория {category} не найдена в _categories");
                _levels.Clear();
                return;
            }

            string folderPath = $"{_levelsFolder}/{config.Category.ToString()}";
            string filePath = folderPath + "/" + _nameJson;

            TextAsset jsonFile = Resources.Load<TextAsset>(filePath);

            if(jsonFile == null)
            {
                Debug.LogError("ManagerData: Нет данных!!!");
                _levels.Clear();
                return;
            }

            try
            {
                _levels = JsonUtility.FromJson<LevelsData>(jsonFile.text).Levels;
                if(_levels != null)
                {
                    _currentCategory = category;
                    Debug.Log($"ManagerData: Загружено {_levels.Count}");
                }
                else
                {
                    _levels.Clear();
                    Debug.LogError("DataManager: JSON не содержит поля Levels");
                }
            }
            catch
            {
                _levels.Clear();
                Debug.LogError("ManagerData: Формат json неверный!!!");
            }
        }
        
        public LevelsData GetAllLevels => new LevelsData {Levels = _levels};

        public LevelDataJson GetLevelByIndex(int index)
        {
            if(index < 0 || index >= _levels.Count)
            {
                Debug.Log($"ManagerData: Индекс {index} меньше или превышает требумое значение: {_levels.Count}");
                return null;
            }

            return _levels[index];
        }        
    
        public string GetLocalizedWord(LevelDataJson level)
        {
            if (level == null || string.IsNullOrEmpty(level.WordKey))
                return string.Empty;

            string tableName = GetTableNameForCurrentCategory(isWord: true);
            return LocalizationTranslator.GetLocalizedString(level.WordKey, tableName);
        }

        public List<string> GetLocalizedHints(LevelDataJson level)
        {
            var result = new List<string>();
            if (level == null || level.HintKeys == null)
                return result;

            string tableName = GetTableNameForCurrentCategory(isWord: false);
            foreach (var key in level.HintKeys)
            {
                result.Add(LocalizationTranslator.GetLocalizedString(key, tableName));
            }
            return result;
        }

        private string GetTableNameForCurrentCategory(bool isWord)
        {
            if (_categoryDict.TryGetValue(_currentCategory, out var config))
            {
                return isWord ? config.NameTableWord : config.NameTableDescription;
            }

            Debug.LogWarning($"DataManager: текущая категория не загружена, используется таблица по умолчанию");
            return isWord ? "Words" : "Hints";
        }
    }
}