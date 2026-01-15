using UnityEngine;
using Demo.Gameplay.Combat;

namespace Demo.Gameplay.Weapon
{
    public class Gun : WeaponBase
    {
        public GameObject BulletPrefab;
        public float BulletSpeed = 40f;
        public bool TriggerHeld;
        float cooldown;
        public Demo.Data.WeaponData Data;

        void Awake()
        {
            if (Data != null)
            {
                Damage = Data.Damage;
                FireRate = Data.FireRate;
                BulletSpeed = Data.BulletSpeed;
            }
        }

        void Update()
        {
            cooldown -= Time.deltaTime;
            if (TriggerHeld && cooldown <= 0f)
            {
                cooldown = 1f / FireRate;
                Fire();
            }
        }

        public override void SetTrigger(bool held)
        {
            TriggerHeld = held;
        }

        void Fire()
        {
            if (BulletPrefab == null || Muzzle == null) return;
            var go = Instantiate(BulletPrefab, Muzzle.position, Muzzle.rotation);
            var b = go.GetComponent<Bullet>();
            if (b != null)
            {
                b.Speed = BulletSpeed;
                b.Damage = Damage;
            }
        }
    }
}
