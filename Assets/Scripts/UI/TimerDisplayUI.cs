using Core;
using Manager;
using TMPro;
using UnityEngine;

namespace UI
{
    public class TimerDisplayUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _timerText;
        
        private ScoreAnimator _animator; 
        
        private float _lastDisplayedTime = -1f;

        private void Awake()
        {
            _animator = GetComponent<ScoreAnimator>();
        }

        private void Update()
        {
            if (_timerText == null) return;

            float currentTime = GameManager.Instance.Timer.ElapsedTime;
            
            if (Mathf.FloorToInt(currentTime) != Mathf.FloorToInt(_lastDisplayedTime))
            {
                _lastDisplayedTime = currentTime;
                int minutes = Mathf.FloorToInt(currentTime / 60f);
                int seconds = Mathf.FloorToInt(currentTime % 60f);
                _timerText.text = $"{minutes:D2}:{seconds:D2}";
            }
        }
    }
}