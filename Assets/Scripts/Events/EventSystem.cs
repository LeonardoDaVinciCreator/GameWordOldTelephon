using System;
using Data;

namespace Events
{
    public enum PanelType 
    { 
        Hint, 
        Result 
    }

    public static class EventSystem
    {
        public static event Action OnLanguageChanged;
        public static void RaiseLanguageChanged() => OnLanguageChanged?.Invoke();

        public static event Action<LevelDataJson> OnLevelSelected;
        public static void RaiseLevelSelected(LevelDataJson level) => OnLevelSelected?.Invoke(level);

        public static event Action<PanelType> OnPanelClosed;
        public static void RaisePanelClosed(PanelType panel) => OnPanelClosed?.Invoke(panel);

        public static event Action<int> OnHintIndexChanged;
        public static void RaiseHintIndexChanged(int index) => OnHintIndexChanged?.Invoke(index);

        public static event Action OnWordReset;
        public static void RaiseWordReset() => OnWordReset?.Invoke();
    }
}