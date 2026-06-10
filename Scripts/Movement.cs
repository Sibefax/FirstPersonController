using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Scripts
{
    public class Movement : MonoBehaviour
    {
        // References assigned in inspector
        [SerializeField] private Rigidbody playerBody;
        [SerializeField] private CapsuleCollider capsule;
        [SerializeField] private SoundSystem soundSystem;
        
        [SerializeField] private float normalSpeed = 3.0f;
        [SerializeField] private float sprintSpeed = 5.0f;
        [SerializeField] private float crouchSpeed = 1.0f;

        [SerializeField] private float standHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.0f;
        
        [SerializeField] private float jumpForce = 300.0f;
        
        [SerializeField] private bool canSprint = true;
        [SerializeField] private bool canCrouch = true;
        [SerializeField] private bool canJump = true;
        [SerializeField] private bool isStunnedOnJump = true;      // True is recommended for non-platformers

        private Vector2 _input;
        private bool _isSprinting;
        private bool _isCrouching;
        private float _currentSpeed;

        public bool IsCrouching => _isCrouching;
        public bool IsSprinting => _isSprinting;

        private void Start()
        {
            _currentSpeed = normalSpeed;
        }
        
        // Methods are connected with "Player Input" component
        public void OnMove(InputAction.CallbackContext context)
        {
            _input = context.ReadValue<Vector2>();
        }

        public void OnSprint(InputAction.CallbackContext context)
        {
            _isSprinting = context.ReadValueAsButton();
        }

        public void OnCrouch(InputAction.CallbackContext context)
        {
            _isCrouching = context.ReadValueAsButton();
            
            if (context.started && _isCrouching && canCrouch && soundSystem != null) 
            {
                soundSystem.PlayCrouchSound();
            }
        }
        
        public void OnJump(InputAction.CallbackContext context)
        {
            if (!context.started)
                return;

            if (!CheckIfGrounded())
                return;

            if (canJump && !_isCrouching)
            {
                Vector3 velocity = playerBody.linearVelocity;
                velocity.y = 0.0f;
                playerBody.linearVelocity = velocity;

                if (soundSystem != null) 
                    soundSystem.PlayJumpSound();

                playerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }

        private void FixedUpdate()
        {
            UpdateSpeed();
            UpdateCrouch();

            Vector3 move = transform.forward * _input.y + transform.right * _input.x;
            Vector3 velocity = move.normalized * _currentSpeed;

            if (CheckIfGrounded() || !isStunnedOnJump)
            {
                playerBody.linearVelocity = new Vector3(
                    velocity.x,
                    playerBody.linearVelocity.y,
                    velocity.z
                );
            }
        }

        private void UpdateSpeed()
        {
            if (_isCrouching && canCrouch)
            {
                _currentSpeed = crouchSpeed;
                return;
            }

            if (_isSprinting && canSprint)
            {
                _currentSpeed = sprintSpeed;
                return;
            }

            _currentSpeed = normalSpeed;
        }

        private void UpdateCrouch()
        {
            capsule.height = _isCrouching ? crouchHeight : standHeight;
        }
        
        public bool CheckIfGrounded()
        {
            return Physics.Raycast(transform.position, Vector3.down, 1.1f);
        }
    }
}