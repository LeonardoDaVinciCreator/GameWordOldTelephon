
namespace Core
{
    public class ScoreCounter
    {
        private const int MultiplierScore = 100;

        private int _currentScore;
        private int _totalScore;
        private int _countWords;

        public int CurrentScore => _currentScore;
        public int TotalScore => _totalScore;
        public int TotalWords => _countWords;

        public void StartCounter(int countWords)
        {
            _currentScore = 0;
            _countWords = countWords;
        }

        public void SetTotalScore(int maxCountMistakes)
        {
            _totalScore = _countWords*maxCountMistakes*MultiplierScore;
        }

        public void AddScore(int countMistakes, int maxCountMistakes)
        {
            _currentScore += (maxCountMistakes - countMistakes)*MultiplierScore;
        }      

        public void Reset()
        {
            _currentScore = 0;
            _countWords = 0;
        }  
    }
}