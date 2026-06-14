using System.Collections.Generic;
using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class AlienSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private float minSpawnDelay = 1f;
        [SerializeField] private float maxSpawnDelay = 2.5f;

        [Header("Room Waypoints")]
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private List<Transform> patrolPoints;

        private DayConfig _currentDayConfig;
        private bool _isSpawningActive = false;
        private float _nextSpawnTimer = 0f;

        private HashSet<Transform> _occupiedWaypoints = new HashSet<Transform>();

        private void OnEnable()
        {
            EventManager.OnDayStarted += StartSpawning;
            EventManager.OnDayFailed += StopSpawning;
            EventManager.OnListenComplete += StopSpawning;
            EventManager.OnCleanerCaught += StopSpawning;
        }

        private void OnDisable()
        {
            EventManager.OnDayStarted -= StartSpawning;
            EventManager.OnDayFailed -= StopSpawning;
            EventManager.OnListenComplete -= StopSpawning;
            EventManager.OnCleanerCaught -= StopSpawning;
        }

        private void StartSpawning(DayConfig dayConfig)
        {
            _currentDayConfig = dayConfig;
            _isSpawningActive = true;
            _occupiedWaypoints.Clear();

            SetNextSpawnTimer();
        }

        private void StopSpawning()
        {
            _isSpawningActive = false;
        }

        private void Update()
        {
            if (!_isSpawningActive) return;

            _nextSpawnTimer -= Time.deltaTime;
            if (_nextSpawnTimer <= 0)
            {
                SpawnWalker();
                SetNextSpawnTimer();
            }
        }

        private void SpawnWalker()
        {
            if (_occupiedWaypoints.Count >= patrolPoints.Count) return;

            Alien newAlien = AlienPool.Instance.Get();
            newAlien.Initialize(
                false,
                _currentDayConfig,
                startPoint,
                exitPoint,
                this,
                ReturnToPool
            );
        }

        private void ReturnToPool(Alien enemy)
        {
            AlienPool.Instance.Return(enemy);
        }

        private void SetNextSpawnTimer()
        {
            _nextSpawnTimer = Random.Range(minSpawnDelay, maxSpawnDelay);
        }

        public Transform GetFreeWaypoint(Transform ignorePoint)
        {
            List<Transform> freePoints = patrolPoints.FindAll(p => !_occupiedWaypoints.Contains(p) && p != ignorePoint);

            if (freePoints.Count == 0)
            {
                freePoints = patrolPoints.FindAll(p => !_occupiedWaypoints.Contains(p));
            }

            if (freePoints.Count == 0) return null;

            return freePoints[Random.Range(0, freePoints.Count)];
        }

        public void ClaimWaypoint(Transform point)
        {
            if (point != null) _occupiedWaypoints.Add(point);
        }

        public void ReleaseWaypoint(Transform point)
        {
            if (point != null) _occupiedWaypoints.Remove(point);
        }
    }
}
