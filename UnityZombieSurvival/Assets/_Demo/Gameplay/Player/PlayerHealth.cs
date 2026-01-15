using UnityEngine;
using Demo.Core;

namespace Demo.Gameplay.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        public float MaxHealth = 100f;
        public float CurrentHealth = 100f;
        public bool IsDead => CurrentHealth <= 0f;

        public void ApplyDamage(float amount)
        {
            if (IsDead) return;
            CurrentHealth -= amount;
            if (CurrentHealth <= 0f)
            {
                CurrentHealth = 0f;
                EventBus.RaisePlayerDied(gameObject);
                GameManager.Instance.GameOver();
            }
        }
    }
}

