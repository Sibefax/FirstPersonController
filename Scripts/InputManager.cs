using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Scripts
{
    public class InputManager : MonoBehaviour
    {
        private PlayerInput _playerInput;
        
        // This script tries to find Input Map called "Player"
        // You can find this map in "InputSystem" folder
        void Awake()
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (_playerInput != null && _playerInput.actions != null)
            {
                _playerInput.actions.Disable();

            var defaultMap = _playerInput.actions.FindActionMap("Player");

            if (defaultMap != null)
            {
                defaultMap.Enable();
            }
            else
            {
                Debug.LogWarning("No map found for Player");
            }
            }
        }
    }
}