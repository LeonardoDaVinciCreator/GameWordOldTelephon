using System;
using System.Collections.Generic;
using Data;
using Localization;
using Manager;
using NUnit.Framework.Constraints;
using TMPro;
using UI.Base;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI.PanelResult
{
    public class PanelResultController: BasePanelController<PanelResultView>
    {
        private IPanelResultModel _model = new PanelResultModel();

        protected override void Initialize()
        {
            base.Initialize();
            GameManager.Instance.OnGameFinished += ShowResult;

            _view.OnRestartClicked += RestartGame;
            _view.OnMainMenuClicked += GoToMainMenu;
        }

        private void RestartGame()
        {
            _view.Hide();
            GameManager.Instance.RestartGame();
        }

        private void GoToMainMenu()
        {
            _view.Hide();
            SoundManager.Instance.PlayClick();
            SceneManager.LoadScene("MainMenu");
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameManager.Instance.OnGameFinished -= ShowResult;
        }

        protected override void OnLanguageChanged()
        {
            UpdateTexts();
        }

        private void UpdateTexts()
        {
            _view.SetTitle(LocalizationTranslator.GetLocalizedString(_uiKeys.resultTitle, "UI"));
            _view.SetRestartButtonText(LocalizationTranslator.GetLocalizedString(_uiKeys.restartButton, "UI"));
            _view.SetMainMenuButtonText(LocalizationTranslator.GetLocalizedString(_uiKeys.mainMenuButton, "UI"));
        }

        public void ShowResult(int currentScore, int totalScore, float time, bool isWin)
        {
            Debug.Log($"ShowResult вызван! Score: {currentScore}, IsWin: {isWin}");

            _model.CurrentScore = currentScore;
            _model.TotalScore = totalScore;
            _model.Time = time;

            _view.SetScore(currentScore, totalScore);
            _view.SetTime(time);  

            UpdateTexts();       
            _view.Show();   
        }
    }
}