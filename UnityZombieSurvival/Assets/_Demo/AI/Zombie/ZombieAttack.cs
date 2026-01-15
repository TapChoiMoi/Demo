using UnityEngine;
using Demo.Gameplay.Player;

namespace Demo.AI.Zombie
{
    public class ZombieAttack : MonoBehaviour
    {
        public float Damage = 10f;
        public float Cooldown = 1.2f;
        float t;

        void Update()
        {
            t += Time.deltaTime;
        }

        public void TryAttack(Transform target)
        {
            if (target == null) return;
            if (t < Cooldown) return;
            t = 0f;
            var h = target.GetComponent<PlayerHealth>();
            if (h != null) h.ApplyDamage(Damage);
        }
    }
}

