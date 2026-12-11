using System.Collections.Generic;
using Data;
using UI.Base;

namespace UI.PanelResult
{
    public interface IPanelResultModel: IPanelModel
    {
        public int CurrentScore { get; set; }
        public int TotalScore { get; set; }
        public float Time  { get; set; }
        public bool IsWin { get; set; }
    }
}