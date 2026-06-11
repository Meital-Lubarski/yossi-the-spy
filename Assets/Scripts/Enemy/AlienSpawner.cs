using System.Collections.Generic;
using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class AlienSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private float minSpawnDelay = 0.5f;
        [SerializeField] private float maxSpawnDelay = 1f;
        [Tooltip("Chance (0.0 to 1.0) that the spawned enemy is the target")]
        [SerializeField, Range(0f, 1f)] private float targetSpawnChance = 0.4f;
    
        [Header("Room Waypoints")]
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private List<Transform> patrolPoints;
        
        private DayConfig _currentDayConfig;
        private bool _isSpawningActive = false;
        private float _nextSpawnTimer = 0f;
    
        private bool _targetSpawnedToday = false; 
        private bool _isTargetActive = false; // Tracks if the target is currently in the room
        
        // Keeps track of which waypoints are currently claimed by an enemy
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
            _targetSpawnedToday = false;
            _occupiedWaypoints.Clear();
            _isTargetActive = false;
            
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
                SpawnEnemy();
                SetNextSpawnTimer();
            }
        }

        private void SpawnEnemy()
        {
            if (_occupiedWaypoints.Count >= patrolPoints.Count) return;
            Alien newEnemy = AlienPool.Instance.Get();

            bool isTarget = false;
            if (!_targetSpawnedToday && !_isTargetActive)
            {
                if (Random.value <= targetSpawnChance)
                {
                    isTarget = true;
                    _targetSpawnedToday = true;
                    _isTargetActive = true;
                }
            }

            if (isTarget)
            {
                Debug.Log("initialized enemy that is a target!");
            }

            newEnemy.Initialize(
                isTarget, 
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
            // Find all points that are NOT occupied and are NOT the point the enemy is already standing on
            List<Transform> freePoints = patrolPoints.FindAll(p => !_occupiedWaypoints.Contains(p) && p != ignorePoint);
            
            // Fallback: If the only free point happens to be the one they are standing on, allow it
            if (freePoints.Count == 0)
            {
                freePoints = patrolPoints.FindAll(p => !_occupiedWaypoints.Contains(p));
            }

            if (freePoints.Count == 0) return null; // Room is completely full
            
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
