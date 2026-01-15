using UnityEngine;

namespace Demo.Data
{
    [CreateAssetMenu(menuName = "Demo/WeaponData")]
    public class WeaponData : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public float Damage = 20f;
        public float FireRate = 8f;
        public float BulletSpeed = 40f;
    }
}

