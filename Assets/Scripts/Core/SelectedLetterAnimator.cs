using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Core
{
    public class SelectedLetterAnimator : MonoBehaviour
    {
        [SerializeField] private float popDuration = 0.4f;
        [SerializeField] private float popScale = 1.3f;
        
        private TMP_Text _textComponent;
        private string _previousText = "";

        private void Awake()
        {
            _textComponent = GetComponentInChildren<TMP_Text>();
        }

        public void OnLetterChanged(string newLetter)
        {
            if (_textComponent == null) return;
            
            DOTween.Kill(transform);
            transform.DOKill();
            
            bool isFirstTime = string.IsNullOrEmpty(_previousText);
            _previousText = newLetter;
            _textComponent.text = newLetter;

            transform.localScale = Vector3.one; 

            Sequence seq = DOTween.Sequence();
            
            if (isFirstTime)
            {
                transform.localScale = Vector3.zero;
                seq.Append(transform.DOScale(popScale, popDuration * 0.6f).SetEase(Ease.OutBack));
            }
            else
            {
                seq.Append(transform.DOScale(0f, 0.15f).SetEase(Ease.InBack));
                seq.Append(transform.DOScale(popScale, popDuration * 0.6f).SetEase(Ease.OutBack));
            }
            
            seq.Append(transform.DOScale(1f, popDuration * 0.4f).SetEase(Ease.OutQuad));
        }
    }
}