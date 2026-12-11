using System.Collections.Generic;
using Data;
using UI.Base;

namespace UI.PanelDescription
{
    public interface IPanelDescriptionModel: IPanelModel
    {
        public LevelDataJson CurrentLevel { get; set; }
        public List<string> Hints { get; set; }
        public int CurrentHintIndex { get; set; }
        public string Word { get; set; }   
    }

}