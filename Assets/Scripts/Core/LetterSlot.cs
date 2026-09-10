using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class LetterSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI letterText;

    private RectTransform rectTransform;
    private char currentLetter = '\0';
    private Tweener pulseTweener;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (letterText == null)
            letterText = GetComponentInChildren<TextMeshProUGUI>();
    }

    public void SetLetter(char letter, float duration, float popScale)
    {
        currentLetter = letter;
        letterText.text = letter.ToString();
        letterText.gameObject.SetActive(true);

        rectTransform.localScale = Vector3.zero;
        rectTransform.DOScale(popScale, duration * 0.5f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                rectTransform.DOScale(1f, duration * 0.3f)
                    .SetEase(Ease.OutQuad);
            });
    }

    public void ClearLetter(float duration)
    {
        rectTransform.DOScale(0f, duration)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                letterText.text = "";
                currentLetter = '\0';
                rectTransform.localScale = Vector3.one;
            });
    }

    public char GetLetter()
    {
        return currentLetter;
    }

    public bool HasLetter()
    {
        return currentLetter != '\0';
    }

    // Анимация "пульса" для выделения
    public void Pulse(float scale)
    {
        if (pulseTweener != null && pulseTweener.IsActive())
            pulseTweener.Kill();

        pulseTweener = rectTransform.DOScale(scale, 0.2f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                rectTransform.DOScale(1f, 0.15f).SetEase(Ease.OutQuad);
            });
    }

    public void ResetScale()
    {
        if (pulseTweener != null && pulseTweener.IsActive())
            pulseTweener.Kill();
        rectTransform.localScale = Vector3.one;
    }
}