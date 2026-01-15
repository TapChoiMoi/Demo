using UnityEngine;
using UnityEngine.SceneManagement;

namespace Demo.Core
{
    public class SceneLoader : MonoBehaviour
    {
        public void LoadMenu()
        {
            SceneManager.LoadScene("Menu");
            GameManager.Instance.SetState(GameState.Menu);
        }

        public void LoadGame()
        {
            SceneManager.LoadScene("Game");
            GameManager.Instance.SetState(GameState.Playing);
        }

        public void Reload()
        {
            var name = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(name);
        }
    }
}

