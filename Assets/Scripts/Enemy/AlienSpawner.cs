using System.Collections.Generic;
using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class AlienSpawner : MonoBehaviour
    {
        [Header("Walker Prefab")]
        [SerializeField] private Alien walkerPrefab;
        [SerializeField] private int walkerPoolSize = 5;

        [Header("Spawn Settings")]
        [SerializeField] private float minSpawnDelay = 1f;
        [SerializeField] private float maxSpawnDelay = 2.5f;

        [Header("Cop Difficulty")]
        [SerializeField] private int initialMaxCops = 1;
        [SerializeField] private int copsAddedPerClue = 1;

        [Header("Room Waypoints")]
        [SerializeField] private Transform startPoint;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private List<Transform> patrolPoints;

        private DayConfig _currentDayConfig;
        private bool _isSpawningActive = false;
        private float _nextSpawnTimer = 0f;
        private int _cluesCollected = 0;

        private HashSet<Transform> _occupiedWaypoints = new HashSet<Transform>();
        private readonly Stack<Alien> _walkerPool = new Stack<Alien>();
        private readonly List<Alien> _activeWalkers = new List<Alien>();

        private void OnEnable()
        {
            EventManager.OnGameStarted += StartSpawning;
            EventManager.OnGameOver += StopSpawning;
            EventManager.OnListenComplete += IncreaseCopLimit;
            EventManager.OnCaughtGameOver += StopSpawning;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= StartSpawning;
            EventManager.OnGameOver -= StopSpawning;
            EventManager.OnListenComplete -= IncreaseCopLimit;
            EventManager.OnCaughtGameOver -= StopSpawning;
        }

        private void StartSpawning(DayConfig dayConfig)
        {
            _currentDayConfig = dayConfig;
            _isSpawningActive = true;
            _cluesCollected = 0;
            _occupiedWaypoints.Clear();

            ReturnAllWalkers();
            InitializePool();
            SetNextSpawnTimer();
        }

        private void StopSpawning()
        {
            _isSpawningActive = false;
            ReturnAllWalkers();
        }

        private void InitializePool()
        {
            if (_walkerPool.Count > 0) return;

            for (int i = 0; i < walkerPoolSize; i++)
            {
                var alien = Instantiate(walkerPrefab, transform);
                alien.IsCop = true;
                alien.gameObject.SetActive(false);
                _walkerPool.Push(alien);
            }
        }

        private void ReturnAllWalkers()
        {
            foreach (Alien walker in _activeWalkers)
            {
                if (walker != null)
                {
                    walker.Reset();
                    walker.gameObject.SetActive(false);

                    if (!_walkerPool.Contains(walker))
                    {
                        _walkerPool.Push(walker);
                    }
                }
            }

            _activeWalkers.Clear();
            _occupiedWaypoints.Clear();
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
            int currentMaxCops;

            if (_cluesCollected < 3)
            {
                currentMaxCops = initialMaxCops + _cluesCollected * copsAddedPerClue;
            }
            else
            {
                currentMaxCops = (initialMaxCops + _cluesCollected * copsAddedPerClue) * 2;
            }
            if (_activeWalkers.Count >= currentMaxCops) return;
            if (_occupiedWaypoints.Count >= patrolPoints.Count) return;
            if (_walkerPool.Count == 0) return;

            Alien newAlien = _walkerPool.Pop();

            newAlien.gameObject.SetActive(true);

            newAlien.Initialize(
                false,
                _currentDayConfig,
                startPoint,
                exitPoint,
                this,
                ReturnToPool
            );

            _activeWalkers.Add(newAlien);
        }

        private void ReturnToPool(Alien enemy)
        {
            if (enemy == null) return;

            _activeWalkers.Remove(enemy);
            enemy.Reset();
            enemy.gameObject.SetActive(false);

            if (!_walkerPool.Contains(enemy))
            {
                _walkerPool.Push(enemy);
            }
        }

        private void SetNextSpawnTimer()
        {
            _nextSpawnTimer = Random.Range(minSpawnDelay, maxSpawnDelay);
        }

        private void IncreaseCopLimit()
        {
            _cluesCollected++;
        }

        public Transform GetFreeWaypoint(Transform ignorePoint)
        {
            List<Transform> freePoints = patrolPoints.FindAll(
                p => !_occupiedWaypoints.Contains(p) && p != ignorePoint
            );

            if (freePoints.Count == 0)
            {
                freePoints = patrolPoints.FindAll(
                    p => !_occupiedWaypoints.Contains(p)
                );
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