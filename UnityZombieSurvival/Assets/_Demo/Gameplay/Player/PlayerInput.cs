using UnityEngine;

namespace Demo.Gameplay.Player
{
    public class PlayerInput : MonoBehaviour
    {
        public Vector2 MoveAxis { get; private set; }
        public Vector2 LookAxis { get; private set; }
        public bool FirePressed { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool PausePressed { get; private set; }

        void Update()
        {
            MoveAxis = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            LookAxis = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
            FirePressed = Input.GetButton("Fire1");
            JumpPressed = Input.GetButtonDown("Jump");
            PausePressed = Input.GetKeyDown(KeyCode.Escape);
        }
    }
}

