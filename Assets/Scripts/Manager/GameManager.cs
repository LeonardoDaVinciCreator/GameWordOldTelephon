using Manager;
using Data;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Manager
{
    public class GameManager : ManagerBase<GameManager>
    {
        public event System.Action<int> OnScoreChanged;
        public event System.Action<int> OnMistakesChanged;
        public event System.Action OnGameFinished;

        [Header("Количество вопросов за раунд")]
        [SerializeField] private int _questionsPerRound = 10;

        private List<LevelDataJson> _currentRoundLevels = new List<LevelDataJson>();
        private int _currentIndex = 0;
        private int _score = 0;
        private bool _isGameActive = false;

        private int _mistakes = 0;
        private int _maxMistakes = 3;

        public LevelDataJson CurrentLevel => _currentIndex < _currentRoundLevels.Count ? _currentRoundLevels[_currentIndex] : null;
        public int Score => _score;
        public int TotalQuestions => _currentRoundLevels.Count;
        public int CurrentQuestionNumber => _currentIndex + 1;

        public void StartGame(CategoryType category)
        {
            DataManager.Instance.LoadCategory(category);
            var allLevels = DataManager.Instance.GetAllLevels.Levels;
            if (allLevels == null || allLevels.Count == 0)
            {
                Debug.LogError("Нет уровней для игры!");
                return;
            }

            var shuffled = allLevels.OrderBy(x => Random.value).ToList();
            _currentRoundLevels = shuffled.Take(_questionsPerRound).ToList();

            _currentIndex = 0;
            _score = 0;
            _isGameActive = true;

            _mistakes = 0; 

            OnScoreChanged?.Invoke(_score);

            LoadCurrentLevel();
        }

        private void LoadCurrentLevel()
        {
            if (CurrentLevel == null || !_isGameActive)
            {
                FinishGame();
                return;
            }

            Events.EventSystem.RaiseLevelSelected(CurrentLevel);
        }

        public void SubmitAnswer(bool isCorrect)
        {
            if (!_isGameActive) return;

            if (isCorrect)
            {
                _score++;
                OnScoreChanged?.Invoke(_score);
                _currentIndex++;
                if (_currentIndex < _currentRoundLevels.Count)
                    LoadCurrentLevel();
                else
                    FinishGame();
            }
            else
            {
                _mistakes++;
                OnMistakesChanged?.Invoke(_mistakes);
                Debug.Log($"Неправильно. Ошибок: {_mistakes}/{_maxMistakes}");
            }

            if (_mistakes >= _maxMistakes)
            {
                Debug.Log("Игра завершена");
                FinishGame();
                return;
            }

            Events.EventSystem.RaiseWordReset();
        }

        private void FinishGame()
        {
            _isGameActive = false;
            OnGameFinished?.Invoke();
            
            UnityEngine.SceneManagement.SceneManager.LoadScene("Result");
        }
    }
}