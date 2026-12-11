using System;
using System.Collections.Generic;
using Data;
using TMPro;
using UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PanelResult
{
    public class PanelResultView: BasePanelView
    {
        [SerializeField] private TMP_Text _scoreText; 
        [SerializeField] private TMP_Text _timeText;

        [SerializeField] private TMP_Text _restartButtonText; 
        [SerializeField] private TMP_Text _mainMenuButtonText;

        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _mainMenuButton;

        public event Action OnRestartClicked;
        public event Action OnMainMenuClicked;

        private void Awake()
        {
            if (_restartButton != null)
                _restartButton.onClick.AddListener(() => OnRestartClicked?.Invoke());
            if (_mainMenuButton != null)
                _mainMenuButton.onClick.AddListener(() => OnMainMenuClicked?.Invoke());
        }
        public void SetScore(int currentScore, int totalScore)
        {
            if(_scoreText == null) return;
            _scoreText.text = $"{currentScore}/{totalScore}";
        }

        public void SetTime(float time)
        {
            if(_timeText == null) return;

            int minutes = Mathf.FloorToInt(time / 60f);
            int seconds = Mathf.FloorToInt(time % 60f);

            _timeText.text = $"{minutes:D2}:{seconds:D2}";
        }        

        public void SetRestartButtonText(string text) 
        {
            if (_restartButtonText != null) _restartButtonText.text = text;
        }

        public void SetMainMenuButtonText(string text) 
        {
            if (_mainMenuButtonText != null) _mainMenuButtonText.text = text;
        }
    }
}