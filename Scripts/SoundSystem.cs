using UnityEngine;

namespace Player.Scripts
{
    public class SoundSystem : MonoBehaviour
    {
        [Header("Components")]
        // References assigned in inspector
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Movement playerMovement;
        [SerializeField] private Rigidbody playerBody;
        
        [Header("Sounds")]
        // You can give a list of sounds for each action
        [SerializeField] private AudioClip[] footstepSounds;
        [SerializeField] private AudioClip[] jumpSounds;
        [SerializeField] private AudioClip[] landingSounds;
        [SerializeField] private AudioClip[] crouchSounds;

        [Header("Step Intervals")]
        [SerializeField] private float walkStepInterval = 0.45f;
        [SerializeField] private float runStepInterval = 0.3f;
        [SerializeField] private float crouchStepInterval = 0.65f;
        
        [Header("Variance")]
        [Range(0f, 0.3f)] [SerializeField] private float volumeVariance = 0.05f; 
        [Range(0f, 0.3f)] [SerializeField] private float pitchVariance = 0.05f;  

        private float _stepTimer;
        private bool _wasGrounded;

        private void Start()
        {
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (playerMovement == null) playerMovement = GetComponent<Movement>();
            if (playerBody == null) playerBody = GetComponent<Rigidbody>();

            if (playerMovement != null)
            {
                _wasGrounded = playerMovement.CheckIfGrounded();
            }
        }

        private void Update()
        {
            if (playerMovement == null || playerBody == null) return;

            bool isGrounded = playerMovement.CheckIfGrounded();

            HandleFootsteps(isGrounded);
            HandleLandingDetection(isGrounded);
        }

        private void HandleFootsteps(bool isGrounded)
        {
            Vector3 horizontalVelocity = new Vector3(playerBody.linearVelocity.x, 0, playerBody.linearVelocity.z);

            if (!isGrounded || horizontalVelocity.sqrMagnitude < 0.1f)
            {
                _stepTimer = 0f;
                return;
            }

            float currentInterval = walkStepInterval;

            if (playerMovement.IsCrouching)
            {
                currentInterval = crouchStepInterval;
            }
            else if (playerMovement.IsSprinting)
            {
                currentInterval = runStepInterval;
            }

            _stepTimer += Time.deltaTime;

            if (_stepTimer >= currentInterval)
            {
                PlayFootstepSound();
                _stepTimer = 0f;
            }
        }

        private void HandleLandingDetection(bool isGrounded)
        {
            if (!_wasGrounded && isGrounded)
            {
                PlayLandingSound();
            }
            _wasGrounded = isGrounded;
        }

        private void PlayFootstepSound() => PlayRandomSound(footstepSounds);
        public void PlayJumpSound() => PlayRandomSound(jumpSounds);
        private void PlayLandingSound() => PlayRandomSound(landingSounds);
        public void PlayCrouchSound() => PlayRandomSound(crouchSounds);

        private void PlayRandomSound(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0 || audioSource == null) return;

            AudioClip clip = clips[Random.Range(0, clips.Length)];
            
            audioSource.pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
            float randomVolume = 1f - Random.Range(0f, volumeVariance);

            audioSource.PlayOneShot(clip, randomVolume);
        }
    }
}