using System.Collections.Generic;
using Data;
using UI.Base;

namespace UI.PanelResult
{
    public class PanelResultModel: IPanelResultModel
    {
        public int CurrentScore { get; set; }
        public int TotalScore { get; set; }
        public float Time  { get; set; }
        public bool IsWin { get; set; }

        public void Reset()
        {
            CurrentScore = 0;
            TotalScore = 0;
            Time = 0;
            IsWin = false;
        }
    }
}