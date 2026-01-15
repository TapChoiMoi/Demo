using UnityEditor;
using UnityEngine;

namespace Demo.Tools.Bootstrap
{
    public static class DataBootstrapEditor
    {
        [MenuItem("Demo/Setup/Create Data Assets")]
        public static void CreateDataAssets()
        {
            System.IO.Directory.CreateDirectory("Assets/_Demo/Data");
            var weapon = ScriptableObject.CreateInstance<Demo.Data.WeaponData>();
            weapon.Id = "gun_default";
            weapon.DisplayName = "Rifle";
            weapon.Damage = 20f;
            weapon.FireRate = 8f;
            weapon.BulletSpeed = 40f;
            AssetDatabase.CreateAsset(weapon, "Assets/_Demo/Data/WeaponData.asset");

            var walker = ScriptableObject.CreateInstance<Demo.Data.ZombieData>();
            walker.Id = "z_walker";
            walker.DisplayName = "Walker";
            walker.MaxHealth = 100f;
            walker.MoveSpeed = 2.2f;
            walker.DetectionRange = 15f;
            walker.AttackRange = 1.8f;
            walker.Damage = 10f;
            walker.AttackCooldown = 1.3f;
            AssetDatabase.CreateAsset(walker, "Assets/_Demo/Data/Zombie_Walker.asset");

            var runner = ScriptableObject.CreateInstance<Demo.Data.ZombieData>();
            runner.Id = "z_runner";
            runner.DisplayName = "Runner";
            runner.MaxHealth = 80f;
            runner.MoveSpeed = 3.6f;
            runner.DetectionRange = 18f;
            runner.AttackRange = 1.6f;
            runner.Damage = 8f;
            runner.AttackCooldown = 0.9f;
            AssetDatabase.CreateAsset(runner, "Assets/_Demo/Data/Zombie_Runner.asset");

            var brute = ScriptableObject.CreateInstance<Demo.Data.ZombieData>();
            brute.Id = "z_brute";
            brute.DisplayName = "Brute";
            brute.MaxHealth = 160f;
            brute.MoveSpeed = 1.6f;
            brute.DetectionRange = 12f;
            brute.AttackRange = 2.2f;
            brute.Damage = 16f;
            brute.AttackCooldown = 1.6f;
            AssetDatabase.CreateAsset(brute, "Assets/_Demo/Data/Zombie_Brute.asset");

            AssetDatabase.SaveAssets();
        }
    }
}

