using UnityEngine;

namespace Core
{
    public class GameTimer
    {
        private float _elapsedTime;
        private bool _isRunning;

        public float ElapsedTime => _elapsedTime;

        public void Start()
        {
            _elapsedTime = 0;
            _isRunning = true;
        }

        public void Stop()
        {
            _isRunning = false;
        }

        public void Update()
        {
            if (_isRunning)
                _elapsedTime += Time.deltaTime;
        }

        public void Reset()
        {
            _elapsedTime = 0;
        }
    }
}