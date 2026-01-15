using UnityEngine;

namespace Demo.AI.Spawn
{
    public class ZombieSpawner : MonoBehaviour
    {
        public GameObject[] ZombiePrefabs;
        public int MaxAlive = 12;
        public float Interval = 6f;
        public float Radius = 20f;
        float t;
        int alive;

        void Update()
        {
            t += Time.deltaTime;
            if (t >= Interval && alive < MaxAlive)
            {
                t = 0f;
                Spawn();
            }
        }

        void Spawn()
        {
            if (ZombiePrefabs == null || ZombiePrefabs.Length == 0) return;
            var prefab = ZombiePrefabs[Random.Range(0, ZombiePrefabs.Length)];
            if (prefab == null) return;
            var pos = transform.position + new Vector3(Random.Range(-Radius, Radius), 0f, Random.Range(-Radius, Radius));
            var go = Instantiate(prefab, pos, Quaternion.identity);
            alive += 1;
            Demo.Core.EventBus.OnZombieDied += OnZombieDied;
        }

        void OnZombieDied(GameObject z)
        {
            alive = Mathf.Max(0, alive - 1);
        }
    }
}
