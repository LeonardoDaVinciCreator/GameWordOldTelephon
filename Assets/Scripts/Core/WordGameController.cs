using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Core;
using System.Collections.Generic;
using Manager;
using Data;
using Localization;
using System;
using System.Text;

public class WordGameController : MonoBehaviour
{
    [Header("Ссылки на UI")]
    [SerializeField] private RotationController rotationController;
    [SerializeField] private TextMeshProUGUI selectedLetterDisplay;
    [SerializeField] private Transform wordSlotsContainer;
    [SerializeField] private GameObject slotPrefab;

    [Header("Кнопка отмены буквы")]
    [SerializeField] private Button _cancelButtonLetter;

    [Header("Панель подсказок")]
    [SerializeField] private GameObject _hintPanel;
    [SerializeField] private TMP_Text _hitTitleText;
    [SerializeField] private TMP_Text _hintText;
    [SerializeField] private Button _hintButton;
    [SerializeField] private Button _closeHintButton; // кнопка закрытия
    [SerializeField] private float _hintTypeSpeed = 0.05f;

    [Header("Настройки")]
    [SerializeField] private int _maxWordLength = 5;
    [SerializeField] private string _targetWord;

    [Header("Анимации")]
    [SerializeField] private float letterPopDuration = 0.4f;
    [SerializeField] private float letterPopScale = 1.3f;
    [SerializeField] private float slotPopDuration = 0.3f;
    [SerializeField] private float slotPopScale = 1.2f;
    [SerializeField] private float hintAnimDuration = 0.3f;

    private List<LetterSlot> slots = new List<LetterSlot>();
    private int currentSlotIndex = 0;
    private bool isProcessing = false;

    private List<string> _hints = new List<string>();
    private int _hintIndex = 0;
    private bool _isHintPanelOpen = false;

    private readonly StringBuilder _sb = new StringBuilder(64);

    private LevelDataJson _currentLevel;
    private Coroutine _typeCoroutine;
    private Tweener _hintPanelTweener;

    private void Awake()
    {
        if (rotationController != null)
            rotationController.OnLetterSelected += OnLetterSelected;

        CreateSlots(_targetWord.Length);
        AnimateCurrentSlot();

        Events.EventSystem.OnLevelSelected += LoadLevel;
        Events.EventSystem.OnLanguageChanged += OnLanguageChanged;
        Events.EventSystem.OnWordReset += ResetSlots;

        if(_cancelButtonLetter != null)
            _cancelButtonLetter.onClick.AddListener(RemoveLastLetter);

        if (_hintButton != null)
            _hintButton.onClick.AddListener(ToggleHintPanel);

        if (_closeHintButton != null)
            _closeHintButton.onClick.AddListener(HideHintPanel);

        if (_hintPanel != null)
            _hintPanel.SetActive(false);

        LoadLevel(GameManager.Instance.CurrentLevel);

        OnLanguageChanged();
    }

    private void OnDestroy()
    {
        if (rotationController != null)
            rotationController.OnLetterSelected -= OnLetterSelected;

        Events.EventSystem.OnLanguageChanged -= OnLanguageChanged;
        Events.EventSystem.OnLevelSelected -= LoadLevel;
        Events.EventSystem.OnWordReset -= ResetSlots;

        
        if(_cancelButtonLetter != null)
            _cancelButtonLetter.onClick.RemoveAllListeners();

        if (_hintButton != null)
            _hintButton.onClick.RemoveAllListeners();

        if (_closeHintButton != null)
            _closeHintButton.onClick.RemoveAllListeners();
    }

    private void UpdateHintTitle()
    {
        if (_hitTitleText == null) return;
        string title = LocalizationTranslator.GetLocalizedString("ui_hint", "UI");
        _hitTitleText.text = title;
    }

    public void LoadLevel(LevelDataJson level)
    {
        _currentLevel = level;
        _targetWord = DataManager.Instance.GetLocalizedWord(level);
        _hints = DataManager.Instance.GetLocalizedHints(level);

        Debug.Log($"Загружено подсказок: {_hints.Count}");
        foreach (var h in _hints) Debug.Log($"Подсказка: {h}");

        _hintIndex = 0;

        isProcessing = false;
        currentSlotIndex = 0;

        CreateSlots(_targetWord.Length);
        //HideHintPanel(false);
    }

    private void OnLanguageChanged()
    {
        if (_currentLevel != null)
            LoadLevel(_currentLevel);
        if (_isHintPanelOpen)
        {
            UpdateHintTitle();
            ShowNextHint();            
        }
    }

    private void Update()
    {
        GameManager.Instance.UpdateTimer();
    }

    private void CreateSlots(int wordLength)
    {
        foreach (var slot in slots)
            Destroy(slot.gameObject);
        slots.Clear();

        for (int i = 0; i < wordLength; i++)
        {
            GameObject slotGO = Instantiate(slotPrefab, wordSlotsContainer);
            LetterSlot slot = slotGO.GetComponent<LetterSlot>();
            if (slot == null)
                slot = slotGO.AddComponent<LetterSlot>();
            slots.Add(slot);
        }

        currentSlotIndex = 0;
        LayoutRebuilder.ForceRebuildLayoutImmediate(wordSlotsContainer as RectTransform);
        AnimateCurrentSlot();
    }

    private void ToggleHintPanel()
    {
        if (_isHintPanelOpen)
        ShowNextHint();
        else
            ShowHintPanel();
    }

    private void ShowHintPanel()
    {
        DOTween.Kill(_hintPanel.transform);
        if (_hintPanel == null) return;
        _isHintPanelOpen = true;

        UpdateHintTitle();

        _hintPanel.SetActive(true);
        _hintPanel.transform.localScale = Vector3.zero;
        _hintPanelTweener = _hintPanel.transform.DOScale(1f, hintAnimDuration)
            .SetEase(Ease.OutBack);

        ShowNextHint();
    }

    private void HideHintPanel()
    {
        HideHintPanel(true);
    }

    private void HideHintPanel(bool animated = true)
    {
        if (_hintPanel == null) return;
        _isHintPanelOpen = false;

        if (_typeCoroutine != null) StopCoroutine(_typeCoroutine);

        if (animated)
        {
            _hintPanelTweener = _hintPanel.transform.DOScale(0f, hintAnimDuration)
                .SetEase(Ease.InBack)
                .OnComplete(() => _hintPanel.SetActive(false));
        }
        else
        {
            _hintPanel.SetActive(false);
        }
    }

    private void ShowNextHint()
    {
        if (_hints == null || _hints.Count == 0) return;

        string hint = _hints[_hintIndex % _hints.Count];
        _hintIndex++;

        Debug.Log($"Показываем подсказку {_hintIndex}: {hint}");

        if (_typeCoroutine != null) StopCoroutine(_typeCoroutine);
        _typeCoroutine = StartCoroutine(TypeText(hint));
    }

    private System.Collections.IEnumerator TypeText(string fullText)
    {
        _sb.Clear();
        _hintText.text = "";
        foreach (char c in fullText)
        {
            _sb.Append(c);
            _hintText.text = _sb.ToString();
            yield return new WaitForSeconds(_hintTypeSpeed);
        }
    }

    public void MoveToNextSlot()
    {
        if (isProcessing || currentSlotIndex >= slots.Count - 1) return;
        currentSlotIndex++;
        AnimateCurrentSlot();
    }

    public void MoveToPreviousSlot()
    {
        if (isProcessing || currentSlotIndex <= 0) return;
        currentSlotIndex--;
        AnimateCurrentSlot();
    }

    public void GoToMainMenu()
    {
        SoundManager.Instance.PlayClick();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    private void AnimateCurrentSlot()
    {
        foreach (var slot in slots)
            slot.ResetScale();

        if (currentSlotIndex < slots.Count)
            slots[currentSlotIndex].Pulse(slotPopScale);
    }

    private void OnLetterSelected(char letter)
    {
        if (isProcessing || currentSlotIndex >= slots.Count) return;

        if (slots[currentSlotIndex].HasLetter())
        {
            slots[currentSlotIndex].ClearLetter(slotPopDuration * 0.5f);
            DOVirtual.DelayedCall(slotPopDuration * 0.5f, () =>
            {
                slots[currentSlotIndex].SetLetter(letter, slotPopDuration, slotPopScale);
                var animator = selectedLetterDisplay.transform.parent.GetComponent<SelectedLetterAnimator>();
                if (animator != null)
                    animator.OnLetterChanged(letter.ToString());
                else
                    selectedLetterDisplay.text = letter.ToString();
                MoveToNextSlot();
            });
        }
        else
        {
            slots[currentSlotIndex].SetLetter(letter, slotPopDuration, slotPopScale);
            var animator = selectedLetterDisplay.transform.parent.GetComponent<SelectedLetterAnimator>();
            if (animator != null)
                    animator.OnLetterChanged(letter.ToString());
            else
                selectedLetterDisplay.text = letter.ToString();
            MoveToNextSlot();
        }

        if (IsWordComplete())
        {
            CheckWord();
        }
    }

    private bool IsWordComplete()
    {
        foreach (var slot in slots)
            if (!slot.HasLetter()) return false;
        return true;
    }
    
    private void CheckWord()
    {
        isProcessing = true;
        string assembledWord = "";
        foreach (var slot in slots)
            assembledWord += slot.GetLetter();

        bool isCorrect = assembledWord.Equals(_targetWord, StringComparison.OrdinalIgnoreCase);
        Debug.Log($"Собрано слово: '{assembledWord}', ожидалось: '{_targetWord}'");
        if(isCorrect) Debug.Log("Молодец");
        
        if (isCorrect)
            SoundManager.Instance.PlayCorrect();
        else
            SoundManager.Instance.PlayWrong();

        GameManager.Instance.SubmitAnswer(isCorrect);
    }

    private void ResetSlots()
    {
        isProcessing = true;
        Sequence seq = DOTween.Sequence();
        for (int i = slots.Count - 1; i >= 0; i--)
        {
            int index = i;
            seq.AppendCallback(() =>
            {
                slots[index].ClearLetter(slotPopDuration * 0.5f);
            });
            seq.AppendInterval(0.05f);
        }
        seq.OnComplete(() =>
        {
            currentSlotIndex = 0;
            selectedLetterDisplay.text = "";
            selectedLetterDisplay.transform.localScale = Vector3.one;
            AnimateCurrentSlot();
            isProcessing = false;
        });
    }

    private void RemoveLastLetter()
    {
        Debug.Log("WordGameController: RemoveLastLetter");
        //брать текущую букву и если пустой то очищать предыдущую букву
        //запуск анимации очищения
        if (isProcessing) return;
        int targetIndex;
        
        if (!slots[currentSlotIndex].HasLetter() && currentSlotIndex > 0)
        {
            targetIndex = currentSlotIndex - 1;
        }
        else if (slots[currentSlotIndex].HasLetter())
        {
            targetIndex = currentSlotIndex;
        }
        else
        {
            return;
        }
        slots[targetIndex].ClearLetter(slotPopDuration * 0.5f);
        currentSlotIndex = targetIndex;
        AnimateCurrentSlot();
        
    }

    public void ResetGame()
    {
        ResetSlots();
    }
}