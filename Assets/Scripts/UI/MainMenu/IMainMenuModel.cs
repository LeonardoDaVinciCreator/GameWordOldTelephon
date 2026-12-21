using System;
using System.Collections.Generic;
using Manager;

namespace UI.MainMenu
{
    public interface IMainMenuModel
    {
        IReadOnlyList<CategoryType> Categories { get; }
        bool IsSoundOn { get; }
        bool IsMusicOn { get; }
        string CurrentLanguageCode { get; }
        string CurrentLanguageDisplay { get; }
        
        string GetLocalizedCategoryName(CategoryType category);
        string GetLocalizedUIString(string key);
        
        void SetSoundEnabled(bool enabled);
        void SetMusicEnabled(bool enabled);
        void SwitchToNextLanguage();
        void StartGame(CategoryType category);
        
        event Action OnLanguageChanged;
    }
}