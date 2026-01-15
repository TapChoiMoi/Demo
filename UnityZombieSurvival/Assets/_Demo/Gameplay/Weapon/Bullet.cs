using UnityEngine;
using Demo.Gameplay.Combat;

namespace Demo.Gameplay.Weapon
{
    public class Bullet : MonoBehaviour
    {
        public float Speed = 40f;
        public float LifeTime = 3f;
        public float Damage = 20f;
        float t;

        void Update()
        {
            transform.position += transform.forward * Speed * Time.deltaTime;
            t += Time.deltaTime;
            if (t >= LifeTime) Destroy(gameObject);
        }

        void OnTriggerEnter(Collider other)
        {
            var hb = other.GetComponent<HitBox>();
            if (hb != null)
            {
                DamageSystem.ApplyDamage(hb.gameObject, Damage);
                Destroy(gameObject);
            }
        }
    }
}

