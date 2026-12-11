using DG.Tweening;
using UnityEngine;

public class ArrangeLetters : MonoBehaviour
{
    [Header("10 объектов с буквами (порядок важен!)")]
    [SerializeField] private GameObject[] letterObjects; // 10 штук (буквы)

    [Header("Настройки")]
    [SerializeField] private Transform centerPoint;    // центр вращения
    [SerializeField] private float radius = 133.7f;      // радиус
    [SerializeField] private int totalSlots = 12;      // всего секторов (12)
    [SerializeField] private int[] emptySlots = { 10, 11 }; // индексы пустых секторов (10 и 11)
    [SerializeField] private bool arrangeOnStart = true;

    private void Start()
    {
        if (arrangeOnStart) Arrange();
    }

    [ContextMenu("Arrange")]
    public void Arrange()
    {
        foreach (var obj in letterObjects)
        {
            if (obj != null)
                DOTween.Kill(obj.transform);
        }

        if (letterObjects == null || letterObjects.Length == 0)
        {
            Debug.LogError("Нет объектов для расстановки!");
            return;
        }

        if (centerPoint == null) centerPoint = transform;

        int count = totalSlots; // 12
        float angleStep = 360f / count;
        float startAngle = -90f + angleStep;

        int letterIndex = 0; // текущий индекс в массиве letterObjects

        for (int i = 0; i < count; i++)
        {
            // Проверяем, является ли этот слот пустым
            bool isEmpty = false;
            foreach (int empty in emptySlots)
            {
                if (i == empty) { isEmpty = true; break; }
            }

            if (isEmpty)
            {
                // Пропускаем этот слот (ничего не ставим)
                continue;
            }

            if (letterIndex >= letterObjects.Length)
            {
                Debug.LogWarning($"Закончились объекты! Слот {i} остался пустым.");
                break;
            }

            GameObject obj = letterObjects[letterIndex];
            if (obj == null) { letterIndex++; continue; }

            // ПРОТИВ часовой стрелки
            float angle = startAngle - i * angleStep;
            float rad = angle * Mathf.Deg2Rad;

            Vector2 localOffset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * radius;

            RectTransform rect = obj.GetComponent<RectTransform>();

            if (rect != null)
            {
                Vector3 worldPos = centerPoint.TransformPoint(localOffset);
                rect.localPosition = rect.parent.InverseTransformPoint(worldPos);
            }

            letterIndex++;
        }

        Debug.Log($"Расставлено {letterIndex} объектов (слоты {string.Join(", ", emptySlots)} пустые)");
    }
}