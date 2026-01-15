using UnityEngine;

namespace Demo.Core
{
    public enum GameState
    {
        Menu,
        Playing,
        Pause,
        GameOver
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameState State { get; private set; } = GameState.Menu;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetState(GameState state)
        {
            State = state;
            EventBus.RaiseGameStateChanged(state);
            Time.timeScale = State == GameState.Pause ? 0f : 1f;
        }

        public void StartGame()
        {
            SetState(GameState.Playing);
        }

        public void PauseGame()
        {
            if (State == GameState.Playing) SetState(GameState.Pause);
        }

        public void ResumeGame()
        {
            if (State == GameState.Pause) SetState(GameState.Playing);
        }

        public void GameOver()
        {
            SetState(GameState.GameOver);
        }
    }
}

