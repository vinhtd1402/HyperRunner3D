using UnityEngine;

namespace HyperRunner3D.World
{
    public class CoinRotator : MonoBehaviour
    {
        [SerializeField] private float rotateSpeed = 120f;

        private void Update()
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        }
    }
}
