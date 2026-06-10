using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Scripts
{
    public class Looking : MonoBehaviour
    {
        // References assigned in inspector
        [SerializeField] private Rigidbody playerBody;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float sensitivity = 0.1f;

        private float _xRotation;

        private void Start()
        {
            playerBody.freezeRotation = true;
        }

        // Method is connected with "Player Input" component
        public void OnLook(InputAction.CallbackContext context)
        {
            Vector2 mouse = context.ReadValue<Vector2>();

            float mouseX = mouse.x * sensitivity;
            float mouseY = mouse.y * sensitivity;

            _xRotation -= mouseY;
            _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

            cameraPivot.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

            playerBody.MoveRotation(
                playerBody.rotation * Quaternion.Euler(0f, mouseX, 0f)
            );
        }
    }
}