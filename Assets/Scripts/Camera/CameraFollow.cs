using UnityEngine;

namespace HyperRunner3D.Camera
{
    /// <summary>
    /// Smoothly follows the player along the Z axis in LateUpdate.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 5.5f, -8f);
        [SerializeField] private float followSmoothness = 8f;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPos = new Vector3(
                Mathf.Lerp(transform.position.x, target.position.x * 0.5f, followSmoothness * Time.deltaTime),
                offset.y,
                target.position.z + offset.z
            );
            transform.position = desiredPos;
        }
    }
}
