using System.Collections.Generic;
using UnityEngine;

namespace HyperRunner3D.Core
{
    /// <summary>
    /// Lightweight Queue-based Object Pool to avoid runtime Instantiate/Destroy GC spikes.
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 10;

        private readonly Queue<GameObject> _pool = new Queue<GameObject>();

        private void Awake()
        {
            if (prefab == null) return;
            for (int i = 0; i < initialSize; i++)
            {
                CreateNewInstance();
            }
        }

        public GameObject Get(Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (_pool.Count == 0)
            {
                CreateNewInstance();
            }

            GameObject obj = _pool.Dequeue();
            obj.transform.SetParent(parent);
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.SetActive(true);
            return obj;
        }

        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.SetParent(transform);
            _pool.Enqueue(obj);
        }

        private void CreateNewInstance()
        {
            GameObject obj = Instantiate(prefab, transform);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }
}
