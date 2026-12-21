using UnityEngine;
using UnityEngine.Events;

namespace NeonFrontier.Gameplay
{
    public class ScoreManager : MonoBehaviour
    {
        public static int CurrentScore { get; private set; }
        public UnityEvent<int> onScoreChanged;

        private static ScoreManager instance;

        private void Awake()
        {
            instance = this;
            CurrentScore = 0;
            onScoreChanged ??= new UnityEvent<int>();
            onScoreChanged.Invoke(CurrentScore);
        }

        public static void Add(int amount)
        {
            if (amount <= 0) return;
            CurrentScore += amount;
            if (instance != null) instance.onScoreChanged.Invoke(CurrentScore);
        }
    }
}
