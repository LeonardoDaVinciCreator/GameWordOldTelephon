using Core;
using Localization;
using UnityEngine;

public class AlphabetManager : MonoBehaviour
{
    [SerializeField] private RotationController drumController;
    [SerializeField] private string fullAlphabet = "";
    [SerializeField] private int pageSize = 10; // сколько букв показывать

    private int currentPage = 0;
    private int maxPages;

    private void Start()
    {
        Events.EventSystem.OnLanguageChanged += OnLanguageChanged;
        OnLanguageChanged();
    }
    private void OnDestroy()
    {
        Events.EventSystem.OnLanguageChanged -= OnLanguageChanged;
    }

    public void NextPage()
    {
        currentPage = (currentPage + 1) % maxPages;
        ShowPage(currentPage);
    }

    public void PrevPage()
    {
        currentPage = (currentPage - 1 + maxPages) % maxPages;
        ShowPage(currentPage);
    }

    private void ShowPage(int page)
    {
        int start = page * pageSize;
        int length = Mathf.Min(pageSize, fullAlphabet.Length - start);
        char[] letters = fullAlphabet.Substring(start, length).ToCharArray();
        drumController.SetLetters(letters);
    }

    private void OnLanguageChanged()
    {
        fullAlphabet = LanguageManager.Instance.GetCurrentAlphabet();
        maxPages = Mathf.CeilToInt((float)fullAlphabet.Length / pageSize);
        currentPage = Mathf.Clamp(currentPage, 0, maxPages - 1);
        ShowPage(currentPage);
    }
}