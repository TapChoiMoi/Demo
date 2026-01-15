using UnityEngine;
using UnityEngine.UI;

namespace Demo.UI.HUD
{
    public class HUDController : MonoBehaviour
    {
        public Demo.Gameplay.Player.PlayerHealth PlayerHealth;
        public Text HealthText;

        void Update()
        {
            if (PlayerHealth != null && HealthText != null)
            {
                HealthText.text = $"HP: {Mathf.CeilToInt(PlayerHealth.CurrentHealth)}";
            }
        }
    }
}
