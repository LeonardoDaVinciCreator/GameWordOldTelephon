using System.Collections.Generic;
using Data;
using Events;
using Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Manager;

namespace UI.PanelDescription
{
    public class PanelDescriptionControler : MonoBehaviour
    {
        [SerializeField] private PanelDescriptionView _view;
        [SerializeField] private UILocalizationKeys _uiKeys;

        private PanelDescriptionModel _model = new PanelDescriptionModel();

         private void Awake()
        {
            // Подписка на кнопки
            if (_view.CloseButton != null)
                _view.CloseButton.onClick.AddListener(OnClose);

            // Подписка на смену языка
            EventSystem.OnLanguageChanged += RefreshCurrentDisplay;
        }

        private void RefreshCurrentDisplay()
        {
            if (_model.CurrentLevel == null) return;

            // Перезапрашиваем переводы
            _model.Word = DataManager.Instance.GetLocalizedWord(_model.CurrentLevel);
            _model.Hints = DataManager.Instance.GetLocalizedHints(_model.CurrentLevel);

            // Обновляем заголовок (перевод по ключу из _uiKeys)
            string title = LocalizationTranslator.GetLocalizedString(_uiKeys.hintTitle, "UI");
            _view.SetTitle(title);

            // Показываем текущую подсказку или слово
            if (_model.Hints.Count > 0 && _model.CurrentHintIndex < _model.Hints.Count)
                _view.SetDescription(_model.Hints[_model.CurrentHintIndex]);
            else
                _view.SetDescription(_model.Word);
        }


        private void OnDestroy()
        {
            EventSystem.OnLanguageChanged -= RefreshCurrentDisplay;
        }

        private void OnClose()
        {
            _view.Hide();
        }
    }

}