using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using HyperRunner3D.Camera;
using HyperRunner3D.Core;

namespace HyperRunner3D.Player
{
    /// <summary>
    /// Handles 3-lane endless runner movement, jumping, sliding/fast-fall,
    /// Input System keyboard + touch swipe controls, power-ups, and collisions.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Speed Settings")]
        [SerializeField] private float startSpeed = 10f;
        [SerializeField] private float maxSpeed = 24f;
        [SerializeField] private float speedIncreasePerSecond = 0.25f;

        [Header("Lane Settings")]
        [SerializeField] private float laneDistance = 3f; // Lanes: -3, 0, +3
        [SerializeField] private float laneSwitchSpeed = 13f;
        [SerializeField] private float tiltAngle = 15f;

        [Header("Jump & Slide Settings")]
        [SerializeField] private float jumpForce = 9f;
        [SerializeField] private float fastFallForce = 18f;
        [SerializeField] private float slideDuration = 0.65f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.25f;

        private Rigidbody _rb;
        private BoxCollider _collider;
        private float _currentSpeed;
        private int _currentLane = 1; // 0 = Left, 1 = Center, 2 = Right
        private bool _isGrounded;
        private bool _isSliding;
        private float _startZ;
        private float _invincibleTimer;

        private Vector3 _originalColliderSize;
        private Vector3 _originalColliderCenter;
        private Vector3 _originalScale;
        private Vector2 _swipeStartPos;
        private bool _isSwiping;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.freezeRotation = true;
            _collider = GetComponent<BoxCollider>();
            _originalColliderSize = _collider.size;
            _originalColliderCenter = _collider.center;
            _originalScale = transform.localScale;
        }

        private void Start()
        {
            _currentSpeed = startSpeed;
            _startZ = transform.position.z;
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;

            var keyboard = Keyboard.current;
            if (GameManager.Instance.CurrentState == GameState.Playing || GameManager.Instance.CurrentState == GameState.Paused)
            {
                if (keyboard != null && (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame))
                {
                    GameManager.Instance.TogglePause();
                    return;
                }
            }

            if (GameManager.Instance.CurrentState != GameState.Playing)
                return;

            if (_invincibleTimer > 0f)
                _invincibleTimer -= Time.deltaTime;

            // Ramp up speed smoothly
            _currentSpeed = Mathf.Min(maxSpeed, _currentSpeed + speedIncreasePerSecond * Time.deltaTime);
            GameManager.Instance.UpdateSpeedMultiplier(_currentSpeed / startSpeed);

            HandleKeyboardInput(keyboard);
            HandlePointerSwipeInput();
            UpdateLanePositionAndTilt();

            int distanceScore = Mathf.FloorToInt(transform.position.z - _startZ);
            GameManager.Instance.UpdateDistanceScore(distanceScore);
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            {
                _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
                return;
            }

            if (groundCheck != null)
            {
                _isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
            }
            else
            {
                _isGrounded = Mathf.Abs(_rb.linearVelocity.y) < 0.05f;
            }

            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, _rb.linearVelocity.y, _currentSpeed);
        }

        private void HandleKeyboardInput(Keyboard keyboard)
        {
            if (keyboard == null) return;

            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
                ChangeLane(-1);
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
                ChangeLane(1);

            if ((keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) && _isGrounded)
                Jump();

            if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
                TriggerSlideOrFastFall();
        }

        private void HandlePointerSwipeInput()
        {
            var touch = Touchscreen.current?.primaryTouch;
            if (touch != null)
            {
                if (touch.press.wasPressedThisFrame)
                {
                    _swipeStartPos = touch.position.ReadValue();
                    _isSwiping = true;
                }
                else if (touch.press.wasReleasedThisFrame && _isSwiping)
                {
                    _isSwiping = false;
                    ProcessSwipe(touch.position.ReadValue() - _swipeStartPos);
                }
                return;
            }

            var mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame)
                {
                    _swipeStartPos = mouse.position.ReadValue();
                    _isSwiping = true;
                }
                else if (mouse.leftButton.wasReleasedThisFrame && _isSwiping)
                {
                    _isSwiping = false;
                    ProcessSwipe(mouse.position.ReadValue() - _swipeStartPos);
                }
            }
        }

        private void ProcessSwipe(Vector2 delta)
        {
            if (delta.magnitude < 50f) return;

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                ChangeLane(delta.x > 0 ? 1 : -1);
            }
            else if (delta.y > 0 && _isGrounded)
            {
                Jump();
            }
            else if (delta.y < 0)
            {
                TriggerSlideOrFastFall();
            }
        }

        private void ChangeLane(int direction)
        {
            int nextLane = Mathf.Clamp(_currentLane + direction, 0, 2);
            if (nextLane != _currentLane)
            {
                _currentLane = nextLane;
                AudioManager.Instance?.PlayLaneSwitch();
            }
        }

        private void Jump()
        {
            if (_isSliding)
            {
                StopAllCoroutines();
                ResetSlideState();
            }

            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            _isGrounded = false;
            AudioManager.Instance?.PlayJump();
        }

        private void TriggerSlideOrFastFall()
        {
            if (!_isGrounded)
            {
                _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, -fastFallForce, _rb.linearVelocity.z);
                return;
            }

            if (!_isSliding)
            {
                StartCoroutine(SlideRoutine());
            }
        }

        private IEnumerator SlideRoutine()
        {
            _isSliding = true;
            AudioManager.Instance?.PlaySlide();

            _collider.size = new Vector3(_originalColliderSize.x, _originalColliderSize.y * 0.45f, _originalColliderSize.z);
            _collider.center = new Vector3(_originalColliderCenter.x, _originalColliderCenter.y - _originalColliderSize.y * 0.275f, _originalColliderCenter.z);
            transform.localScale = new Vector3(_originalScale.x, _originalScale.y * 0.45f, _originalScale.z);

            yield return new WaitForSeconds(slideDuration);
            ResetSlideState();
        }

        private void ResetSlideState()
        {
            _collider.size = _originalColliderSize;
            _collider.center = _originalColliderCenter;
            transform.localScale = _originalScale;
            _isSliding = false;
        }

        private void UpdateLanePositionAndTilt()
        {
            float targetX = (_currentLane - 1) * laneDistance;
            Vector3 pos = transform.position;
            float newX = Mathf.Lerp(pos.x, targetX, laneSwitchSpeed * Time.deltaTime);
            transform.position = new Vector3(newX, pos.y, pos.z);

            float xDiff = targetX - pos.x;
            float targetZRotation = Mathf.Clamp(-xDiff * tiltAngle, -tiltAngle, tiltAngle);
            Quaternion targetRot = Quaternion.Euler(0f, 0f, targetZRotation);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, laneSwitchSpeed * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Coin"))
            {
                GameManager.Instance.AddCoin(1);
                other.gameObject.SetActive(false);
            }
            else if (other.CompareTag("Magnet"))
            {
                GameManager.Instance.ActivateMagnet(6f);
                other.gameObject.SetActive(false);
            }
            else if (other.CompareTag("Shield"))
            {
                GameManager.Instance.ActivateShield();
                other.gameObject.SetActive(false);
            }
            else if (other.CompareTag("Obstacle"))
            {
                HandleObstacleHit(other.gameObject);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Obstacle"))
            {
                HandleObstacleHit(collision.gameObject);
            }
        }

        private void HandleObstacleHit(GameObject obstacle)
        {
            if (_invincibleTimer > 0f) return;

            if (GameManager.Instance.TryConsumeShield())
            {
                _invincibleTimer = 1f;
                obstacle.SetActive(false);
                CameraFollow.Instance?.TriggerShake(0.25f, 0.25f);
                return;
            }

            CameraFollow.Instance?.TriggerShake(0.35f, 0.35f);
            GameManager.Instance.TriggerGameOver();
        }
    }
}
