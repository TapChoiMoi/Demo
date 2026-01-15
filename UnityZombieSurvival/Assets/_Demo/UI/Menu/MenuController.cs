using UnityEngine;
using Demo.Core;

namespace Demo.UI.Menu
{
    public class MenuController : MonoBehaviour
    {
        public void OnPlay()
        {
            GameManager.Instance.StartGame();
        }

        public void OnQuit()
        {
            Application.Quit();
        }
    }
}

