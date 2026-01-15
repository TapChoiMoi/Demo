using System;
using UnityEngine;

namespace Demo.Core
{
    public static class EventBus
    {
        public static event Action<GameState> OnGameStateChanged;
        public static event Action<GameObject> OnPlayerDied;
        public static event Action<GameObject> OnZombieDied;

        public static void RaiseGameStateChanged(GameState state)
        {
            OnGameStateChanged?.Invoke(state);
        }

        public static void RaisePlayerDied(GameObject player)
        {
            OnPlayerDied?.Invoke(player);
        }

        public static void RaiseZombieDied(GameObject zombie)
        {
            OnZombieDied?.Invoke(zombie);
        }
    }
}

