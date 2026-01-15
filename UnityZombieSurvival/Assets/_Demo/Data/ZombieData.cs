using UnityEngine;

namespace Demo.Data
{
    [CreateAssetMenu(menuName = "Demo/ZombieData")]
    public class ZombieData : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public float MaxHealth = 100f;
        public float MoveSpeed = 2.5f;
        public float DetectionRange = 15f;
        public float AttackRange = 1.8f;
        public float Damage = 10f;
        public float AttackCooldown = 1.2f;
    }
}

