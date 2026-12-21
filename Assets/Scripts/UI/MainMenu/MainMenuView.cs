using System;
using System.Collections.Generic;
using UnityEngine.Events;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.MainMenu
{
    public class MainMenuView : MonoBehaviour
    {
        [Header("Title")]
        [SerializeField] private TMP_Text _titleText;

        [Header("Theme Buttons")]
        [SerializeField] private Transform _themeListParent;
        [SerializeField] private GameObject _themeButtonPrefab;

        [Header("Sound Settings")]
        [SerializeField] private Toggle _soundToggle;
        [SerializeField] private TMP_Text _soundToggleText;
        [SerializeField] private Toggle _musicToggle;
        [SerializeField] private TMP_Text _musicToggleText;

        [Header("Language")]
        [SerializeField] private Button _languageButton;
        [SerializeField] private TMP_Text _languageButtonText;

        public event Action<CategoryType> OnThemeSelected;        
        public event Action OnLanguageButtonClicked;

        private void Start()
        {
            _languageButton.onClick.AddListener(() => OnLanguageButtonClicked?.Invoke());
        }

        public void SetTitle(string title)
        {
            if (_titleText != null) _titleText.text = title;
        }

        public void SetSoundToggleState(bool isOn)
        {
            if (_soundToggle != null) _soundToggle.isOn = isOn;
        }

        public void SetMusicToggleState(bool isOn)
        {
            if (_musicToggle != null) _musicToggle.isOn = isOn;
        }

        public void SetSoundText(string text)
        {
            if (_soundToggleText != null) _soundToggleText.text = text;
        }

        public void SetMusicText(string text)
        {
            if (_musicToggleText != null) _musicToggleText.text = text;
        }

        public void SetLanguageButtonText(string text)
        {
            if (_languageButtonText != null) _languageButtonText.text = text;
        }

        public void CreateThemeButtons(IReadOnlyList<CategoryType> categories, Func<CategoryType, string> getName)
        {
            foreach (Transform child in _themeListParent)
                Destroy(child.gameObject);

            foreach (var category in categories)
            {
                GameObject btn = Instantiate(_themeButtonPrefab, _themeListParent);
                string displayName = getName(category);
                SetThemeButtonText(btn, displayName);

                CategoryType captured = category;
                btn.GetComponent<Button>().onClick.AddListener(() => OnThemeSelected?.Invoke(captured));
            }
        }

        public void UpdateThemeButtonText(int index, string newText)
        {
            if (index < 0 || index >= _themeListParent.childCount) return;
            Transform child = _themeListParent.GetChild(index);
            SetThemeButtonText(child.gameObject, newText);
        }

        public void SubscribeToToggles(UnityAction<bool> onSound, UnityAction<bool> onMusic)
        {
            if (_soundToggle != null) _soundToggle.onValueChanged.AddListener(onSound);
            if (_musicToggle != null) _musicToggle.onValueChanged.AddListener(onMusic);
        }

        public void UnsubscribeFromToggles(UnityAction<bool> onSound, UnityAction<bool> onMusic)
        {
            if (_soundToggle != null) _soundToggle.onValueChanged.RemoveListener(onSound);
            if (_musicToggle != null) _musicToggle.onValueChanged.RemoveListener(onMusic);
        }

        private void SetThemeButtonText(GameObject btn, string text)
        {
            TMP_Text tmpText = btn.GetComponentInChildren<TMP_Text>();
            if (tmpText != null)
            {
                tmpText.text = text;
                return;
            }

            Text legacyText = btn.GetComponentInChildren<Text>();
            if (legacyText != null)
                legacyText.text = text;
            else
                Debug.LogError("В префабе кнопки нет TMP_Text или Text!");
        }


    }
}