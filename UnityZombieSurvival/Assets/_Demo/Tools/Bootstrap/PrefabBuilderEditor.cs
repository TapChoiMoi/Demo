using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Cinemachine;

namespace Demo.Tools.Bootstrap
{
    public static class PrefabBuilderEditor
    {
        [MenuItem("Demo/Setup/Create Prefabs")]
        public static void CreatePrefabs()
        {
            System.IO.Directory.CreateDirectory("Assets/_Demo/Prefabs");
            var bullet = CreateBulletPrefab();
            var player = CreatePlayerPrefab(bullet);
            var zombieWalker = CreateZombiePrefab("Zombie_Walker", "Assets/_Demo/Data/Zombie_Walker.asset");
            var zombieRunner = CreateZombiePrefab("Zombie_Runner", "Assets/_Demo/Data/Zombie_Runner.asset");
            var zombieBrute = CreateZombiePrefab("Zombie_Brute", "Assets/_Demo/Data/Zombie_Brute.asset");
            AssetDatabase.SaveAssets();
        }

        static GameObject CreateBulletPrefab()
        {
            var go = new GameObject("Bullet");
            var b = go.AddComponent<Demo.Gameplay.Weapon.Bullet>();
            var col = go.AddComponent<SphereCollider>();
            col.isTrigger = true;
            var rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            var path = "Assets/_Demo/Prefabs/Bullet.prefab";
            var saved = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        static GameObject CreatePlayerPrefab(GameObject bulletPrefab)
        {
            var root = new GameObject("Player");
            var cc = root.AddComponent<CharacterController>();
            var input = root.AddComponent<Demo.Gameplay.Player.PlayerInput>();
            var health = root.AddComponent<Demo.Gameplay.Player.PlayerHealth>();
            var controller = root.AddComponent<Demo.Gameplay.Player.PlayerController>();
            var pivot = new GameObject("CameraPivot");
            pivot.transform.SetParent(root.transform);
            pivot.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var camGo = new GameObject("MainCamera");
            camGo.transform.SetParent(pivot.transform);
            camGo.transform.localPosition = new Vector3(0f, 0f, 0f);
            var cam = camGo.AddComponent<Camera>();
            var gunGo = new GameObject("Gun");
            gunGo.transform.SetParent(root.transform);
            gunGo.transform.localPosition = new Vector3(0.25f, 1.2f, 0.5f);
            var gun = gunGo.AddComponent<Demo.Gameplay.Weapon.Gun>();
            var muzzle = new GameObject("Muzzle");
            muzzle.transform.SetParent(gunGo.transform);
            muzzle.transform.localPosition = new Vector3(0f, 0f, 0.5f);
            gun.Muzzle = muzzle.transform;
            gun.BulletPrefab = bulletPrefab;
            controller.InputSource = input;
            controller.CameraPivot = pivot.transform;
            controller.PlayerCamera = cam;
            controller.PrimaryGun = gun;
            var path = "Assets/_Demo/Prefabs/Player.prefab";
            var saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        static GameObject CreateZombiePrefab(string name, string dataPath)
        {
            var root = new GameObject(name);
            var ctrl = root.AddComponent<Demo.AI.Zombie.ZombieController>();
            var attack = root.AddComponent<Demo.AI.Zombie.ZombieAttack>();
            ctrl.Attack = attack;
            var data = AssetDatabase.LoadAssetAtPath<Demo.Data.ZombieData>(dataPath);
            ctrl.Data = data;
            var col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1f, 0f);
            col.height = 2f;
            var hit = new GameObject("HitBox");
            hit.transform.SetParent(root.transform);
            hit.transform.localPosition = new Vector3(0f, 1f, 0f);
            var box = hit.AddComponent<BoxCollider>();
            box.isTrigger = true;
            var hb = hit.AddComponent<Demo.Gameplay.Combat.HitBox>();
            hb.Owner = root;
            var path = $"Assets/_Demo/Prefabs/{name}.prefab";
            var saved = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
    }
}
