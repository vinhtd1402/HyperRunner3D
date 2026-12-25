using UnityEngine;
using HyperRunner3D.Core;

namespace HyperRunner3D.Player
{
    /// <summary>
    /// Handles 3-lane endless runner movement, jumping, swipe/keyboard input,
    /// progressive speed scaling, and obstacle/coin collision.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Speed Settings")]
        [SerializeField] private float startSpeed = 10f;
        [SerializeField] private float maxSpeed = 24f;
        [SerializeField] private float speedIncreasePerSecond = 0.25f;

        [Header("Lane Settings")]
        [SerializeField] private float laneDistance = 3f; // Lanes: -3, 0, +3
        [SerializeField] private float laneSwitchSpeed = 12f;
        [SerializeField] private float tiltAngle = 15f;

        [Header("Jump Settings")]
        [SerializeField] private float jumpForce = 8.5f;
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.25f;

        private Rigidbody _rb;
        private float _currentSpeed;
        private int _currentLane = 1; // 0 = Left, 1 = Center, 2 = Right
        private bool _isGrounded;
        private float _startZ;
        private Vector2 _touchStartPos;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.freezeRotation = true;
        }

        private void Start()
        {
            _currentSpeed = startSpeed;
            _startZ = transform.position.z;
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
                return;

            // Gradually ramp up difficulty
            _currentSpeed = Mathf.Min(maxSpeed, _currentSpeed + speedIncreasePerSecond * Time.deltaTime);

            HandleKeyboardInput();
            HandleTouchSwipeInput();
            UpdateLanePositionAndTilt();

            // Distance-based score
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

            // Ground detection
            if (groundCheck != null)
            {
                _isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundLayer);
            }
            else
            {
                _isGrounded = Mathf.Abs(_rb.linearVelocity.y) < 0.05f;
            }

            // Constant forward velocity
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, _rb.linearVelocity.y, _currentSpeed);
        }

        private void HandleKeyboardInput()
        {
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                ChangeLane(-1);
            else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                ChangeLane(1);

            if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && _isGrounded)
                Jump();

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
                GameManager.Instance.TogglePause();
        }

        private void HandleTouchSwipeInput()
        {
            if (Input.touchCount == 0) return;

            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                _touchStartPos = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                Vector2 delta = touch.position - _touchStartPos;
                if (delta.magnitude < 50f) return;

                if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                {
                    ChangeLane(delta.x > 0 ? 1 : -1);
                }
                else if (delta.y > 0 && _isGrounded)
                {
                    Jump();
                }
            }
        }

        private void ChangeLane(int direction)
        {
            _currentLane = Mathf.Clamp(_currentLane + direction, 0, 2);
        }

        private void Jump()
        {
            _rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
            _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            _isGrounded = false;
        }

        private void UpdateLanePositionAndTilt()
        {
            float targetX = (_currentLane - 1) * laneDistance;
            Vector3 pos = transform.position;
            float newX = Mathf.Lerp(pos.x, targetX, laneSwitchSpeed * Time.deltaTime);
            transform.position = new Vector3(newX, pos.y, pos.z);

            // Visual tilt feedback when switching lanes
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
            else if (other.CompareTag("Obstacle"))
            {
                GameManager.Instance.TriggerGameOver();
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Obstacle"))
            {
                GameManager.Instance.TriggerGameOver();
            }
        }
    }
}
