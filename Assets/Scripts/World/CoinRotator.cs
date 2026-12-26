using UnityEngine;
using HyperRunner3D.Core;

namespace HyperRunner3D.World
{
    /// <summary>
    /// Spins collectibles and pulls coins toward the player when the Magnet power-up is active.
    /// </summary>
    public class CoinRotator : MonoBehaviour
    {
        [SerializeField] private float rotateSpeed = 120f;
        [SerializeField] private bool affectedByMagnet = true;
        [SerializeField] private float magnetRadius = 10f;
        [SerializeField] private float magnetPullSpeed = 18f;

        private Transform _player;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);

            if (!affectedByMagnet || _player == null || GameManager.Instance == null) return;

            if (GameManager.Instance.IsMagnetActive)
            {
                float dist = Vector3.Distance(transform.position, _player.position);
                if (dist <= magnetRadius)
                {
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        _player.position + Vector3.up * 0.5f,
                        magnetPullSpeed * Time.deltaTime
                    );
                }
            }
        }
    }
}
