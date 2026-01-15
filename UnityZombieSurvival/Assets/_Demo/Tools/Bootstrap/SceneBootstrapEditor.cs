using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Cinemachine;

namespace Demo.Tools.Bootstrap
{
    public static class SceneBootstrapEditor
    {
        [MenuItem("Demo/Setup/Create Scenes")]
        public static void CreateScenes()
        {
            System.IO.Directory.CreateDirectory("Assets/_Demo/Scenes");
            CreateMenuScene();
            CreateGameScene();
            AssetDatabase.SaveAssets();
        }

        static void CreateMenuScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var gm = new GameObject("GameManager");
            gm.AddComponent<Demo.Core.GameManager>();
            var loader = new GameObject("SceneLoader");
            loader.AddComponent<Demo.Core.SceneLoader>();
            var menu = new GameObject("MenuController");
            menu.AddComponent<Demo.UI.Menu.MenuController>();
            EditorSceneManager.SaveScene(scene, "Assets/_Demo/Scenes/Menu.unity");
        }

        static void CreateGameScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var gm = new GameObject("GameManager");
            gm.AddComponent<Demo.Core.GameManager>();
            var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Demo/Prefabs/Player.prefab");
            if (playerPrefab != null)
            {
                var player = Object.Instantiate(playerPrefab);
                player.name = "Player";
                var vcamGo = new GameObject("CM vcam");
                var vcam = vcamGo.AddComponent<CinemachineVirtualCamera>();
                var controller = player.GetComponent<Demo.Gameplay.Player.PlayerController>();
                if (controller != null)
                {
                    vcam.Follow = controller.CameraPivot;
                    vcam.LookAt = controller.CameraPivot;
                }
            }
            var spawnerGo = new GameObject("ZombieSpawner");
            var spawner = spawnerGo.AddComponent<Demo.AI.Spawn.ZombieSpawner>();
            var walker = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Demo/Prefabs/Zombie_Walker.prefab");
            var runner = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Demo/Prefabs/Zombie_Runner.prefab");
            var brute = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Demo/Prefabs/Zombie_Brute.prefab");
            spawner.ZombiePrefabs = new[] { walker, runner, brute };
            EditorSceneManager.SaveScene(scene, "Assets/_Demo/Scenes/Game.unity");
        }
    }
}
