using System.Collections.Generic;
using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private float minSpawnDelay = 3f;
        [SerializeField] private float maxSpawnDelay = 8f;
    
        [Header("Room Waypoints")]
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private List<Transform> patrolPoints;

        private DayConfig _currentDayConfig;
        private bool _isSpawningActive = false;
        private float _nextSpawnTimer = 0f;
    
        private bool _targetSpawnedToday = false; 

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
            Debug.Log("Spawner received OnDayStarted event!");
            _currentDayConfig = dayConfig;
            _isSpawningActive = true;
            _targetSpawnedToday = false;
        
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
            EnemyPrefub newEnemy = EnemyPool.Instance.Get();

            bool isTarget = false;
            if (!_targetSpawnedToday)
            {
                if (Random.value > 0.5f)
                {
                    isTarget = true;
                    _targetSpawnedToday = true;
                }
            }

            newEnemy.Initialize(
                isTarget, 
                _currentDayConfig, 
                startPoint, 
                exitPoint, 
                patrolPoints, 
                ReturnToPool
            );
        }

        private void ReturnToPool(EnemyPrefub enemy)
        {
            EnemyPool.Instance.Return(enemy);
        }

        private void SetNextSpawnTimer()
        {
            _nextSpawnTimer = Random.Range(minSpawnDelay, maxSpawnDelay);
        }
    }
}
