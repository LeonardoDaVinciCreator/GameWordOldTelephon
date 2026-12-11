using DG.Tweening;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ScorePopAnimator : MonoBehaviour
    {
        [SerializeField] private float popDuration = 0.3f;
        [SerializeField] private float popScale = 1.2f;
        
        private TMP_Text _text;
        private int _lastScore = -1;

        private void Awake() => _text = GetComponent<TMP_Text>();

        public void OnScoreChanged(int newScore)
        {
            if (_text == null || newScore == _lastScore) return;
            
            _lastScore = newScore;
            _text.text = newScore.ToString();
            
            DOTween.Kill(transform);
            transform.DOScale(popScale, popDuration * 0.5f)
                .SetEase(Ease.OutBack)
                .OnComplete(() => 
                    transform.DOScale(1f, popDuration * 0.5f).SetEase(Ease.OutQuad));
        }
    }
}