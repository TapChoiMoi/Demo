using UnityEngine;

namespace Demo.Gameplay.Combat
{
    public interface IDamageable
    {
        void ApplyDamage(float amount);
        bool IsDead { get; }
    }

    public static class DamageSystem
    {
        public static void ApplyDamage(GameObject target, float amount)
        {
            var d = target.GetComponent<IDamageable>();
            if (d != null)
            {
                d.ApplyDamage(amount);
            }
        }
    }
}

