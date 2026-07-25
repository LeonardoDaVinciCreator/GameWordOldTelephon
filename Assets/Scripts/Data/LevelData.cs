
using System;
using System.Collections.Generic;

namespace Data
{
    [Serializable]
    public class LevelData
    {
        public string Word;
        public string Description;
    }

    [Serializable]
    public class LevelDataJson
    {
        public string Id;
        public string WordKey;
        public List<string> HintKeys;
        public int Difficulty;
        public int Points;
    }

    [Serializable]
    public class LevelsData
    {
        public List<LevelDataJson> Levels;
    }
}