using UnityEngine;
using Demo.Gameplay.Weapon;

namespace Demo.Gameplay.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public PlayerInput InputSource;
        public Transform CameraPivot;
        public Camera PlayerCamera;
        public Gun PrimaryGun;
        public float MoveSpeed = 5f;
        public float Gravity = -9.81f;
        public float MouseSensitivity = 2f;
        Vector3 velocity;
        float pitch;
        CharacterController controller;
        bool paused;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            Cursor.lockState = CursorLockMode.Locked;
        }

        void Update()
        {
            if (InputSource == null) return;
            if (InputSource.PausePressed)
            {
                paused = !paused;
                if (paused) Demo.Core.GameManager.Instance.PauseGame();
                else Demo.Core.GameManager.Instance.ResumeGame();
            }
            if (Demo.Core.GameManager.Instance.State != Demo.Core.GameState.Playing) return;
            Vector3 move = transform.right * InputSource.MoveAxis.x + transform.forward * InputSource.MoveAxis.y;
            controller.Move(move * MoveSpeed * Time.deltaTime);
            velocity.y += Gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
            float yaw = InputSource.LookAxis.x * MouseSensitivity;
            transform.Rotate(0f, yaw, 0f);
            pitch -= InputSource.LookAxis.y * MouseSensitivity;
            pitch = Mathf.Clamp(pitch, -80f, 80f);
            if (CameraPivot != null) CameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            if (PrimaryGun != null)
            {
                PrimaryGun.TriggerHeld = InputSource.FirePressed;
            }
        }
    }
}
