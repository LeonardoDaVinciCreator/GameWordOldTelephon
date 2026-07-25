using UnityEngine;
using TMPro;
using Core;

public class DrumLetterUpdater : MonoBehaviour
{
    [SerializeField] private RotationController rotationController;
    [SerializeField] private TextMeshProUGUI[] letterTexts; // 12 элементов (порядок против часовой)

    private void Start()
    {
        if (rotationController != null)
        {
            // Подписываемся на событие смены букв
            rotationController.OnLettersChanged += UpdateLetters;
            // Первое обновление
            UpdateLetters();
        }
    }

    private void UpdateLetters()
    {
        if (rotationController == null || letterTexts == null) return;
        char?[] sectors = rotationController.GetCurrentSectors();
        if (sectors == null) return;

        for (int i = 0; i < letterTexts.Length && i < sectors.Length; i++)
        {
            if (sectors[i].HasValue)
                letterTexts[i].text = sectors[i].Value.ToString();
            else
                letterTexts[i].text = ""; // пустой сектор
        }
    }
}