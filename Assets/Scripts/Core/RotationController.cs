using UnityEngine;
using DG.Tweening;
using System;
using Calculator;

namespace Core
{
    public class RotationController : MonoBehaviour
    {
        [Header("Настройки")]
        [SerializeField] private float snapDuration = 0.4f;
        [SerializeField] private int totalSectors = 12;
        [SerializeField] private float markerAngle = -90f; // угол маркера (подбирается под визуал)
        [SerializeField] private bool reverseOrder = false; // инвертировать порядок секторов (если буквы против часовой)

        private RectTransform rectTransform;
        private float currentAngle = 0f;
        private char?[] currentSectors;
        private bool isAnimating = false;
        private Tweener currentTweener;

        public event Action<char> OnLetterSelected;
        public event Action OnLettersChanged;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        public void SetLetters(char[] letters)
        {
            if (rectTransform == null) return;
            currentSectors = new char?[totalSectors];
            int count = Mathf.Min(letters.Length, totalSectors);
            for (int i = 0; i < count; i++)
                currentSectors[i] = letters[i];
            
            // ВЫВОД ВСЕХ БУКВ С ИНДЕКСАМИ
            string log = "Текущие сектора:\n";
            for (int i = 0; i < currentSectors.Length; i++)
            {
                log += $"Индекс {i}: {(currentSectors[i].HasValue ? currentSectors[i].Value.ToString() : "ПУСТО")}\n";
            }
            Debug.Log(log);
            
            ResetDrum();
            OnLettersChanged?.Invoke();
        }

        public void Rotate(float delta, float sensitivity = 0.5f)
        {
            if (currentSectors == null || isAnimating) return;
            currentAngle += delta * sensitivity;
            currentAngle %= 360f;
            rectTransform.rotation = Quaternion.Euler(0, 0, currentAngle);
        }

        public void SnapToNearestLetter()
        {
            if (currentSectors == null || isAnimating) return;
            int index = AngleCalculator.FindNearestFilledSector(currentAngle, currentSectors, markerAngle);
            if (index < 0) return;

            float targetAngle = AngleCalculator.GetSnapAngleForSector(index, currentSectors.Length, markerAngle);
            currentAngle = targetAngle;
            isAnimating = true;

            if (currentTweener != null && currentTweener.IsActive())
                currentTweener.Kill();

            // Доворот до буквы
            currentTweener = rectTransform.DORotate(new Vector3(0, 0, targetAngle), snapDuration)
                .SetEase(Ease.OutBack)
                .OnComplete(() =>
                {
                    char? letter = currentSectors[index];
                    if (letter.HasValue)
                    {
                        Debug.Log($"Выбрана буква: {letter.Value}, индекс: {index}");
                        OnLetterSelected?.Invoke(letter.Value);

                        // ПЛАВНЫЙ ВОЗВРАТ В 0°
                        currentTweener = rectTransform.DORotate(Vector3.zero, 0.3f)
                            .SetEase(Ease.InBack)
                            .OnComplete(() =>
                            {
                                isAnimating = false;
                                currentAngle = 0f;
                            });
                    }
                    else
                    {
                        isAnimating = false;
                    }
                });
        }

        public void BeginDrag()
        {
            if (currentTweener != null && currentTweener.IsActive())
                currentTweener.Kill();
            isAnimating = false;
        }

        public void ResetDrum()
        {
            if (rectTransform == null) return;
            currentAngle = 0f;
            rectTransform.rotation = Quaternion.identity;
            if (currentTweener != null && currentTweener.IsActive())
                currentTweener.Kill();
            isAnimating = false;
        }

        public char?[] GetCurrentSectors() => currentSectors;
    }
}