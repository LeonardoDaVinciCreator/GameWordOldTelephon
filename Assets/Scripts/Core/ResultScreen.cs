using UnityEngine;
using TMPro;
using Manager;

public class ResultScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private float _autoReturnDelay = 10f;

    private float _timer;

    private void Start()
    {
        int score = GameManager.Instance.Score;
        int total = GameManager.Instance.TotalQuestions;
        _scoreText.text = $"Правильных ответов: {score} из {total}";

        _timer = _autoReturnDelay;
        UpdateTimerDisplay();

        SoundManager.Instance.PlayLevelComplete();
    }

    private void Update()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            return;
        }
        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        _timerText.text = $"Возврат через {Mathf.CeilToInt(_timer)} сек.";
    }
    
    public void GoToMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}