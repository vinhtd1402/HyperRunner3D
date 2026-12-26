using System.Collections.Generic;
using UnityEngine;
using HyperRunner3D.Core;

namespace HyperRunner3D.World
{
    /// <summary>
    /// Spawns endless ground tiles ahead of the player and recycles passed tiles
    /// using ObjectPools, placing low/high obstacles, coin lines, and occasional power-ups.
    /// </summary>
    public class TrackManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private ObjectPool tilePool;
        [SerializeField] private ObjectPool obstacleLowPool;
        [SerializeField] private ObjectPool obstacleHighPool;
        [SerializeField] private ObjectPool coinPool;
        [SerializeField] private ObjectPool magnetPool;
        [SerializeField] private ObjectPool shieldPool;

        [Header("Track Settings")]
        [SerializeField] private float tileLength = 20f;
        [SerializeField] private int initialTiles = 7;
        [SerializeField] private int safeStartTiles = 2;
        [SerializeField] private float laneDistance = 3f;
        [Range(0f, 1f)]
        [SerializeField] private float powerUpSpawnChance = 0.2f;

        private readonly Queue<SpawnedTile> _activeTiles = new Queue<SpawnedTile>();
        private float _nextSpawnZ;
        private int _spawnedTileCount;

        private class SpawnedTile
        {
            public GameObject Tile;
            public readonly List<(ObjectPool pool, GameObject obj)> PooledObjects = new List<(ObjectPool, GameObject)>();
        }

        private void Start()
        {
            for (int i = 0; i < initialTiles; i++)
            {
                SpawnTile();
            }
        }

        private void Update()
        {
            if (player == null || _activeTiles.Count == 0) return;

            SpawnedTile oldest = _activeTiles.Peek();
            if (player.position.z - oldest.Tile.transform.position.z > tileLength * 1.5f)
            {
                RecycleOldestTile();
                SpawnTile();
            }
        }

        private void SpawnTile()
        {
            GameObject tileObj = tilePool.Get(new Vector3(0f, 0f, _nextSpawnZ), Quaternion.identity);
            var spawned = new SpawnedTile { Tile = tileObj };

            if (_spawnedTileCount >= safeStartTiles)
            {
                PopulateTile(spawned, _nextSpawnZ);
            }

            _activeTiles.Enqueue(spawned);
            _nextSpawnZ += tileLength;
            _spawnedTileCount++;
        }

        private void PopulateTile(SpawnedTile spawned, float tileZ)
        {
            // Pick 1 or 2 obstacle lanes while always guaranteeing at least 1 free lane
            int safeLane = Random.Range(0, 3);
            int obstacleCount = Random.value > 0.55f ? 2 : 1;
            int spawnedObstacles = 0;

            for (int lane = 0; lane < 3; lane++)
            {
                if (lane == safeLane || spawnedObstacles >= obstacleCount) continue;

                bool useHighBarrier = obstacleHighPool != null && Random.value > 0.5f;
                ObjectPool poolToUse = useHighBarrier ? obstacleHighPool : obstacleLowPool;
                if (poolToUse == null) continue;

                float yPos = useHighBarrier ? 1.5f : 0.6f;
                Vector3 obsPos = new Vector3((lane - 1) * laneDistance, yPos, tileZ + tileLength * 0.5f);
                GameObject obs = poolToUse.Get(obsPos, Quaternion.identity);
                spawned.PooledObjects.Add((poolToUse, obs));
                spawnedObstacles++;
            }

            // Spawn coins on the guaranteed safe lane
            if (coinPool != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    float coinZ = tileZ + 4f + i * 3f;
                    Vector3 coinPos = new Vector3((safeLane - 1) * laneDistance, 0.9f, coinZ);
                    spawned.PooledObjects.Add((coinPool, coinPool.Get(coinPos, Quaternion.identity)));
                }
            }

            // Occasional Power-up at the end of the safe lane
            if (Random.value < powerUpSpawnChance)
            {
                bool spawnMagnet = Random.value > 0.5f;
                ObjectPool puPool = spawnMagnet ? magnetPool : shieldPool;
                if (puPool != null)
                {
                    Vector3 puPos = new Vector3((safeLane - 1) * laneDistance, 1.0f, tileZ + 15f);
                    spawned.PooledObjects.Add((puPool, puPool.Get(puPos, Quaternion.identity)));
                }
            }
        }

        private void RecycleOldestTile()
        {
            SpawnedTile oldest = _activeTiles.Dequeue();

            foreach (var (pool, obj) in oldest.PooledObjects)
            {
                if (pool != null && obj != null)
                    pool.Return(obj);
            }

            tilePool.Return(oldest.Tile);
        }
    }
}
