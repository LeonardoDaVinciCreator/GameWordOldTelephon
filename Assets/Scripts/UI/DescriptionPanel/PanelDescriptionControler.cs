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
    public class PanelDescriptionControler : BasePanelController<PanelDescriptionView>
    {
        private IPanelDescriptionModel _model = new PanelDescriptionModel();

        protected override void OnLanguageChanged()
        {
            RefreshCurrentDisplay();
        }

        protected override void Initialize()
        {
            if (_view != null && _view.CloseButton != null)
                _view.CloseButton.onClick.AddListener(OnClose);
        }

        private void RefreshCurrentDisplay()
        {
            if (_model.CurrentLevel == null) return;

            _model.Word = DataManager.Instance.GetLocalizedWord(_model.CurrentLevel);
            _model.Hints = DataManager.Instance.GetLocalizedHints(_model.CurrentLevel);

            string title = LocalizationTranslator.GetLocalizedString(_uiKeys.hintTitle, "UI");
            _view.SetTitle(title);

            if (_model.Hints.Count > 0 && _model.CurrentHintIndex < _model.Hints.Count)
                _view.SetDescription(_model.Hints[_model.CurrentHintIndex]);
            else
                _view.SetDescription(_model.Word);
        }

        private void OnClose()
        {
            base.OnClose();
        }
    }

}