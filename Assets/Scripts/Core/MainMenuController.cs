using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Manager;
using Localization;
using UnityEngine.Localization.Settings;
using System.Collections.Generic;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] protected UILocalizationKeys _uiKeys;

    [Header("Таблица")]
    [SerializeField] private string _nameTable = "UI";
    [Header("Список тем")]
    [SerializeField] private Transform _themeListParent;
    [SerializeField] private GameObject _themeButtonPrefab;
    [Header("Название игровой сцены")]
    [SerializeField] private string _nameGameScene = "GameScene";

    [Header("Title")]
    [SerializeField] private TMP_Text _titleText;

    [Header("Настройки")]
    [SerializeField] private Toggle _soundToggle;
    [SerializeField] private TMP_Text _soundToggleText;
    [SerializeField] private Toggle _musicToggle;
    [SerializeField] private TMP_Text _musicToggleText;
    [SerializeField] private Button _languageButton;
    [SerializeField] private TMP_Text _languageButtonText;

    private List<GameObject> _themeButtons = new List<GameObject>();

    private void Start()
    {
        if (_themeListParent == null) Debug.LogError("_themeListParent не назначен!");
        if (_themeButtonPrefab == null) Debug.LogError("_themeButtonPrefab не назначен!");
        
        UpdateTitle();

        CreateThemeButtons();

        _soundToggle.isOn = SoundManager.Instance.IsSoundOn;
        _musicToggle.isOn = SoundManager.Instance.IsMusicOn;
        UpdateLanguageButton();

        _soundToggle.onValueChanged.AddListener(OnSoundToggle);
        _musicToggle.onValueChanged.AddListener(OnMusicToggle);
        _languageButton.onClick.AddListener(OnLanguageButton);

        UpdateSoundText();
        UpdateMusicText();

        Events.EventSystem.OnLanguageChanged += OnLanguageChanged;
    }

    private void OnDestroy()
    {
        Events.EventSystem.OnLanguageChanged -= OnLanguageChanged;
    }

    private void CreateThemeButtons()
    {
        foreach (Transform child in _themeListParent)
            Destroy(child.gameObject);
        _themeButtons.Clear();

        var categories = System.Enum.GetValues(typeof(CategoryType));
        foreach (CategoryType cat in categories)
        {
            if (cat == CategoryType.All) continue;

            GameObject btn = Instantiate(_themeButtonPrefab, _themeListParent);
            _themeButtons.Add(btn);

            UpdateThemeButtonText(btn, cat);

            CategoryType captured = cat;
            btn.GetComponent<Button>().onClick.AddListener(() => OnThemeSelected(captured));
        }
    }

    private void UpdateThemeButtonText(GameObject btn, CategoryType cat)
    {
        string key = "category_" + cat.ToString().ToLower();
        string localized = LocalizationTranslator.GetLocalizedString(key, _nameTable);
        string displayText = string.IsNullOrEmpty(localized) ? cat.ToString() : localized;

        TMP_Text tmpText = btn.GetComponentInChildren<TMP_Text>();
        if (tmpText != null)
            tmpText.text = displayText;
        else
        {
            Text text = btn.GetComponentInChildren<Text>();
            if (text != null)
                text.text = displayText;
            else
                Debug.LogError("В префабе кнопки нет TMP_Text или Text!");
        }
    }

    private void RefreshThemeButtons()
    {
        var categories = System.Enum.GetValues(typeof(CategoryType));
        int index = 0;
        foreach (CategoryType cat in categories)
        {
            if (cat == CategoryType.All) continue; // пока пропускаем
            if (index < _themeButtons.Count)
            {
                UpdateThemeButtonText(_themeButtons[index], cat);
                index++;
            }
        }
    }

    private void OnLanguageChanged()
    {
        UpdateTitle();
        RefreshThemeButtons();
        UpdateLanguageButton();
        UpdateSoundText();
        UpdateMusicText();
    }

    private void UpdateTitle()
    {
        _titleText.text = GetLocalized(_uiKeys.mainTitle, "UI");
    }

    private void OnThemeSelected(CategoryType category)
    {
        SoundManager.Instance.PlayClick();
        GameManager.Instance.StartGame(category);
        UnityEngine.SceneManagement.SceneManager.LoadScene(_nameGameScene);
    }

    private void OnSoundToggle(bool isOn) => SoundManager.Instance.SetSoundEnabled(isOn);
    private void OnMusicToggle(bool isOn) => SoundManager.Instance.SetMusicEnabled(isOn);

    private void UpdateSoundText()
    {
        _soundToggleText.text = GetLocalized(_uiKeys.musicToggle, "UI");
    }
    
    private void UpdateMusicText()
    {
        _musicToggleText.text = GetLocalized(_uiKeys.musicToggle, "UI");
    }

    private void OnLanguageButton()
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;
        string currentCode = LanguageManager.Instance.CurrentLanguage;
        int index = locales.FindIndex(l => l.Identifier.Code == currentCode);
        int nextIndex = (index + 1) % locales.Count;
        string nextCode = locales[nextIndex].Identifier.Code;
        LanguageManager.Instance.SetLanguageByCode(nextCode);
    }

    private void UpdateLanguageButton()
    {
        string code = LanguageManager.Instance.CurrentLanguage;
        string display = code == "ru" ? "Русский" : (code == "en" ? "English" : code);
        _languageButtonText.text = display;
    }

    private string GetLocalized(string key, string table)
    {
        return LocalizationTranslator.GetLocalizedString(key, table);
    }
}