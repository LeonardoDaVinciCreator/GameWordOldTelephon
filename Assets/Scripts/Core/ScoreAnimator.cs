using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Core
{
    public class ScoreAnimator : MonoBehaviour
    {
        [SerializeField] private float popDuration = 0.3f;
        [SerializeField] private float popScale = 1.2f;
        
        private TMP_Text _textComponent;
        private int _previousScore = -1;

        private void Awake() => _textComponent = GetComponent<TMP_Text>();

        public void OnScoreChanged(int newScore)
        {
            if (_textComponent == null || newScore == _previousScore) return;
            
            _previousScore = newScore;
            _textComponent.text = newScore.ToString();
            
            DOTween.Kill(_textComponent.transform);
            _textComponent.transform.DOScale(popScale, popDuration * 0.5f)
                .SetEase(Ease.OutBack)
                .OnComplete(() => 
                    _textComponent.transform.DOScale(1f, popDuration * 0.5f).SetEase(Ease.OutQuad));
        }
    }
}