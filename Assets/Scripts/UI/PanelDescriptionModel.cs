using System.Collections.Generic;
using Data;
using Events;
using Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Manager;
using UI.Base;

namespace UI.PanelDescription
{
    public class PanelDescriptionModel: IPanelDescriptionModel
    {
        public LevelDataJson CurrentLevel { get; set; }
        public List<string> Hints { get; set; } = new List<string>();
        public int CurrentHintIndex { get; set; }
        public string Word { get; set; }

        public void Reset()
        {
            CurrentLevel = null;
            Hints.Clear();
            CurrentHintIndex = 0;
            Word = string.Empty;
        }
    }

}