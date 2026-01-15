using UnityEngine;
using Demo.Gameplay.Combat;

namespace Demo.Gameplay.Weapon
{
    public abstract class WeaponBase : MonoBehaviour
    {
        public Transform Muzzle;
        public float Damage = 20f;
        public float FireRate = 8f;
        public abstract void SetTrigger(bool held);
    }
}

