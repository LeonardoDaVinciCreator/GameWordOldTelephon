using Manager;
using UnityEngine;
using Events;

namespace UI.MainMenu
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private MainMenuView _view;
        [SerializeField] private UILocalizationKeys _uiKeys;

        private IMainMenuModel _model;

        private void Awake()
        {
            _model = new MainMenuModel();
        }

        private void Start()
        {
            InitializeView();
            SubscribeToEvents();
            RefreshAllUI();
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
            EventSystem.OnLanguageChanged -= OnLanguageChanged;
        }

        private void InitializeView()
        {
            _view.SetTitle(_model.GetLocalizedUIString(_uiKeys.mainTitle));
            _view.SetSoundToggleState(_model.IsSoundOn);
            _view.SetMusicToggleState(_model.IsMusicOn);
            _view.SetLanguageButtonText(_model.CurrentLanguageDisplay);
            _view.CreateThemeButtons(_model.Categories, _model.GetLocalizedCategoryName);
            _view.SubscribeToToggles(OnSoundToggled, OnMusicToggled);
        }

        private void SubscribeToEvents()
        {
            if (_view != null)
            {
                _view.OnThemeSelected += OnThemeSelected;
                _view.OnLanguageButtonClicked += OnLanguageButtonClicked;
            }
            EventSystem.OnLanguageChanged += OnLanguageChanged;
        }

        private void UnsubscribeFromEvents()
        {
            if (_view != null)
            {
                _view.OnThemeSelected -= OnThemeSelected;
                _view.UnsubscribeFromToggles(OnSoundToggled, OnMusicToggled);
                _view.OnLanguageButtonClicked -= OnLanguageButtonClicked;
            }
            EventSystem.OnLanguageChanged -= OnLanguageChanged;
        }

        private void RefreshAllUI()
        {
            _view.SetTitle(_model.GetLocalizedUIString(_uiKeys.mainTitle));
            _view.SetSoundText(_model.GetLocalizedUIString(_uiKeys.soundToggle));
            _view.SetMusicText(_model.GetLocalizedUIString(_uiKeys.musicToggle));
            _view.SetLanguageButtonText(_model.CurrentLanguageDisplay);

            for (int i = 0; i < _model.Categories.Count; i++)
            {
                _view.UpdateThemeButtonText(i, _model.GetLocalizedCategoryName(_model.Categories[i]));
            }
        }

        private void OnThemeSelected(CategoryType category) => _model.StartGame(category);
        private void OnSoundToggled(bool isOn) => _model.SetSoundEnabled(isOn);
        private void OnMusicToggled(bool isOn) => _model.SetMusicEnabled(isOn);

        private void OnLanguageButtonClicked()
        {
            SoundManager.Instance.PlayClick();
            _model.SwitchToNextLanguage();
        }

        private void OnLanguageChanged()
        {
            RefreshAllUI();
        }
    }
}