using Core;
using Manager;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ScoreDisplayUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _scoreText;
        
        private ScoreAnimator _animator;

        private void Awake()
        {
            _animator = GetComponent<ScoreAnimator>();
        }

        private void OnEnable()
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            UpdateScore(GameManager.Instance.Score); 
        }

        private void OnDisable()
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
        }

        private void UpdateScore(int score)
        {
            if (_scoreText == null) return;

            _scoreText.text = score.ToString();
            
            _animator?.OnScoreChanged(score);
        }
    }
}