using UnityEngine;

namespace Calculator
{
    public static class AngleCalculator
    {
        private const float MARKER_ANGLE = -90f;

        public static float AddDelta(float currentAngle, float delta, float sensitivity = 1f)
            => currentAngle + delta * sensitivity;

        public static int GetSectorIndexAtAngle(float angle, char?[] sectors, float markerAngle = -90f)
        {
            if (sectors == null || sectors.Length == 0) return -1;
            int total = sectors.Length;
            float angleStep = 360f / total;
            
            // Нормализуем угол
            float normalized = angle % 360f;
            if (normalized < 0) normalized += 360f;
            
            // Вычисляем смещение от маркера
            float relative = (normalized - markerAngle) % 360f;
            if (relative < 0) relative += 360f;
            
            // Вычисляем индекс (с учётом направления ПРОТИВ часовой)
            int index = Mathf.RoundToInt(relative / angleStep) % total;
            
            // ИНВЕРТИРУЕМ индекс для движения ПРОТИВ часовой стрелки
            index = (total - index) % total;
            
            return sectors[index].HasValue ? index : -1;
        }

        public static float GetSnapAngleForSector(int sectorIndex, int totalSectors, float markerAngle = -90f)
        {
            float angleStep = 360f / totalSectors;
            // Инвертируем индекс обратно для вычисления угла
            int reversedIndex = (totalSectors - sectorIndex) % totalSectors;
            return markerAngle + reversedIndex * angleStep + angleStep / 2f;
        }

        public static int FindNearestFilledSector(float angle, char?[] sectors, float markerAngle = -90f)
        {
            if (sectors == null || sectors.Length == 0) return -1;
            int total = sectors.Length;
            float angleStep = 360f / total;
            float normalized = angle % 360f;
            if (normalized < 0) normalized += 360f;

            // Сначала проверяем прямой индекс
            int direct = GetSectorIndexAtAngle(angle, sectors, markerAngle);
            if (direct >= 0) return direct;

            // Ищем ближайший заполненный
            int bestIndex = -1;
            float bestDist = float.MaxValue;
            for (int i = 0; i < total; i++)
            {
                if (!sectors[i].HasValue) continue;
                // Инвертируем индекс для вычисления угла
                int reversedIndex = (total - i) % total;
                float sectorAngle = markerAngle + reversedIndex * angleStep + angleStep / 2f;
                float diff = Mathf.DeltaAngle(normalized, sectorAngle);
                float dist = Mathf.Abs(diff);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestIndex = i;
                }
            }
            return bestIndex;
        }
    }
}