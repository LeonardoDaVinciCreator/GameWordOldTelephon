using Core;
using UnityEngine;

public class AlphabetManager : MonoBehaviour
{
    [SerializeField] private RotationController drumController;
    [SerializeField] private string fullAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    [SerializeField] private int pageSize = 10; // сколько букв показывать

    private int currentPage = 0;
    private int maxPages;

    private void Start()
    {
        maxPages = Mathf.CeilToInt((float)fullAlphabet.Length / pageSize);
        ShowPage(0);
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
}