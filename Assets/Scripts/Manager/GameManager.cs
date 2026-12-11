using Manager;
using Data;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Core;

namespace Manager
{
    public class GameManager : ManagerBase<GameManager>
    {
        public event System.Action<int> OnScoreChanged;
        public event System.Action<int> OnMistakesChanged;
        public event System.Action<int, int, float, bool> OnGameFinished;

        [Header("Количество вопросов за раунд")]
        [SerializeField] private int _questionsPerRound = 10;

        private List<LevelDataJson> _currentRoundLevels = new List<LevelDataJson>();
        private int _currentIndex = 0;        
        private bool _isGameActive = false;

        private CategoryType _lastCategory;

        private int _mistakes = 0;
        private int _maxMistakes = 3;

        private ScoreCounter _scoreCounter = new ScoreCounter();
        private GameTimer _timer = new GameTimer();
        public GameTimer Timer => _timer;

        public LevelDataJson CurrentLevel => _currentIndex < _currentRoundLevels.Count ? _currentRoundLevels[_currentIndex] : null;
        public int Score => _scoreCounter.CurrentScore;
        public int TotalQuestions => _currentRoundLevels.Count;
        public int CurrentQuestionNumber => _currentIndex + 1;

        public void StartGame(CategoryType category)
        {
            DataManager.Instance.LoadCategory(category);
            _lastCategory = category;
            var allLevels = DataManager.Instance.GetAllLevels.Levels;
            if (allLevels == null || allLevels.Count == 0)
            {
                Debug.LogError("Нет уровней для игры!");
                return;
            }

            var shuffled = allLevels.OrderBy(x => Random.value).ToList();
            _currentRoundLevels = shuffled.Take(_questionsPerRound).ToList();

            _currentIndex = 0;
            _isGameActive = true;

            _scoreCounter.StartCounter(_questionsPerRound); 

            _mistakes = 0; 

            OnScoreChanged?.Invoke(Score);

            LoadCurrentLevel();

            _timer.Start();
        }

        public void RestartGame()
        {
            StartGame(_lastCategory);
        }

        private void LoadCurrentLevel()
        {
            if (CurrentLevel == null || !_isGameActive)
            {
                FinishGame(false);
                return;
            }

            Events.EventSystem.RaiseLevelSelected(CurrentLevel);
        }

        public void SubmitAnswer(bool isCorrect)
        {
            if (!_isGameActive) return;

            if (isCorrect)
            {               
                _scoreCounter.AddScore(_mistakes, _maxMistakes);
                OnScoreChanged?.Invoke(Score);
                _mistakes = 0;
                _currentIndex++;                
                if (_currentIndex < _currentRoundLevels.Count)
                    LoadCurrentLevel();
                else
                    FinishGame(true);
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
                FinishGame(false);
                return;
            }

            Events.EventSystem.RaiseWordReset();
        }

        private void FinishGame(bool isWin)
        {
            _timer.Stop();
            _scoreCounter.SetTotalScore(_maxMistakes);
            _isGameActive = false;
            OnGameFinished?.Invoke(
                _scoreCounter.CurrentScore,
                _scoreCounter.TotalScore,
                _timer.ElapsedTime,
                isWin
            );       
            
        }

        public void UpdateTimer() => _timer.Update();
    }
}