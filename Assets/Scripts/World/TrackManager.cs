using System.Collections.Generic;
using UnityEngine;
using HyperRunner3D.Core;

namespace HyperRunner3D.World
{
    /// <summary>
    /// Spawns endless ground tiles ahead of the player and recycles passed tiles
    /// using ObjectPool, placing randomized obstacles and coins on 3 lanes.
    /// </summary>
    public class TrackManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private ObjectPool tilePool;
        [SerializeField] private ObjectPool obstaclePool;
        [SerializeField] private ObjectPool coinPool;

        [Header("Track Settings")]
        [SerializeField] private float tileLength = 20f;
        [SerializeField] private int initialTiles = 6;
        [SerializeField] private int safeStartTiles = 2;
        [SerializeField] private float laneDistance = 3f;

        private readonly Queue<SpawnedTile> _activeTiles = new Queue<SpawnedTile>();
        private float _nextSpawnZ;
        private int _spawnedTileCount;

        private class SpawnedTile
        {
            public GameObject Tile;
            public readonly List<GameObject> Obstacles = new List<GameObject>();
            public readonly List<GameObject> Coins = new List<GameObject>();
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

            // Leave initial tiles safe so player doesn't die immediately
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
            // Spawn 1 or 2 obstacles on random lanes (always leave at least 1 lane free!)
            int obstacleLane = Random.Range(0, 3);
            int coinLane = (obstacleLane + Random.Range(1, 3)) % 3;

            Vector3 obstaclePos = new Vector3((obstacleLane - 1) * laneDistance, 0.5f, tileZ + tileLength * 0.5f);
            spawned.Obstacles.Add(obstaclePool.Get(obstaclePos, Quaternion.identity));

            // Spawn a row of 3 coins on a safe lane
            for (int i = 0; i < 3; i++)
            {
                float coinZ = tileZ + 4f + i * 3f;
                Vector3 coinPos = new Vector3((coinLane - 1) * laneDistance, 1f, coinZ);
                spawned.Coins.Add(coinPool.Get(coinPos, Quaternion.identity));
            }
        }

        private void RecycleOldestTile()
        {
            SpawnedTile oldest = _activeTiles.Dequeue();

            foreach (GameObject obs in oldest.Obstacles)
                obstaclePool.Return(obs);

            foreach (GameObject coin in oldest.Coins)
                coinPool.Return(coin);

            tilePool.Return(oldest.Tile);
        }
    }
}
