using UnityEngine;

namespace HyperRunner3D.Camera
{
    /// <summary>
    /// Smoothly follows the player along the Z axis in LateUpdate with optional screen shake.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        public static CameraFollow Instance { get; private set; }

        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5.5f, -8f);
        [SerializeField] private float followSmoothness = 8f;

        private float _shakeDuration;
        private float _shakeMagnitude;

        private void Awake()
        {
            Instance = this;
        }

        public void TriggerShake(float duration, float magnitude)
        {
            _shakeDuration = duration;
            _shakeMagnitude = magnitude;
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPos = new Vector3(
                Mathf.Lerp(transform.position.x, target.position.x * 0.5f, followSmoothness * Time.deltaTime),
                offset.y,
                target.position.z + offset.z
            );

            if (_shakeDuration > 0f)
            {
                desiredPos += Random.insideUnitSphere * _shakeMagnitude;
                _shakeDuration -= Time.deltaTime;
            }

            transform.position = desiredPos;
        }
    }
}
