using System;
using System.Collections.Generic;
using DayManagement;
using GeneralScripts;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enemy
{
    public class Alien : MonoBehaviour, IPoolable
    {
        private enum EnemyState
        {
            MovingToWaypoint,
            Talking,
            Exiting
        }

        [Header("Components")]
        [Tooltip("The trigger area for listening")]
        [SerializeField] private ListenZone listenZone; 
        [Tooltip("The script that handles visual suspicion")]
        [SerializeField] private EnemySuspiciousTest suspicionTest;
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Header("Visuals (Debug)")]
        [SerializeField] private Color regularEnemyColor = Color.white;
        [SerializeField] private Color targetEnemyColor = Color.magenta;

        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float minTalkTime = 2f;
        [SerializeField] private float maxTalkTime = 5f;

        public bool IsTarget { get; private set; }
        
        private EnemyState _currentState;
        
        // Navigation Variables
        private AlienSpawner _spawner;
        private Transform _currentWaypoint;
        private Vector3 _currentDestination;
        private Transform _exitPoint;
        
        // Timers & Logic
        private float _leaveTimer;
        private float _talkTimer;
        private Action<Alien> _onReturnToPool;

        public void Reset()
        {
            _leaveTimer = 0f;
            _talkTimer = 0f;
            _currentState = EnemyState.MovingToWaypoint;
            
            if (_currentWaypoint != null && _spawner != null)
            {
                _spawner.ReleaseWaypoint(_currentWaypoint);
                _currentWaypoint = null;
            }
        }

        public void Initialize(bool isTarget, DayConfig dayConfig, Transform startPoint, Transform exitPoint, AlienSpawner spawner, Action<Alien> onReturnCallback)
        {
            Reset();
                
            IsTarget = isTarget;
            _exitPoint = exitPoint;
            _spawner = spawner;
            _onReturnToPool = onReturnCallback;

            transform.position = startPoint.position;
            gameObject.SetActive(true);
            
            if (listenZone != null) 
            {
                Collider2D zoneCollider = listenZone.GetComponent<Collider2D>();
                if (zoneCollider != null)
                {
                    zoneCollider.enabled = isTarget;
                }
                listenZone.enabled = isTarget;
            }
            
            if (suspicionTest != null) suspicionTest.enabled = isTarget;

            if (IsTarget)
            {
                spriteRenderer.color = targetEnemyColor;
                // Target stays infinitely until the player finishes listening or the day ends!
                _leaveTimer = Mathf.Infinity;
            }
            else
            {
                spriteRenderer.color = regularEnemyColor;
                _leaveTimer = Random.Range(10f, 25f); 
            }

            PickNextDestination();
        }

        private void Update()
        {
            HandleGlobalTimer();
            HandleStateMachine();
        }

        private void HandleGlobalTimer()
        {
            if (_currentState == EnemyState.Exiting) return;

            _leaveTimer -= Time.deltaTime;
            
            if (_leaveTimer <= 0)
            {
                _currentState = EnemyState.Exiting;
                _currentDestination = _exitPoint.position;
            }
        }

        private void HandleStateMachine()
        {
            switch (_currentState)
            {
                case EnemyState.MovingToWaypoint:
                    MoveTowardsDestination();
                    if (HasReachedDestination())
                    {
                        StartTalking();
                    }
                    break;

                case EnemyState.Talking:
                    _talkTimer -= Time.deltaTime;
                    if (_talkTimer <= 0)
                    {
                        PickNextDestination();
                        _currentState = EnemyState.MovingToWaypoint;
                    }
                    break;

                case EnemyState.Exiting:
                    MoveTowardsDestination();
                    if (HasReachedDestination())
                    {
                        _onReturnToPool?.Invoke(this);
                    }
                    break;
            }
        }

        private void MoveTowardsDestination()
        {
            transform.position = Vector3.MoveTowards(transform.position, _currentDestination, moveSpeed * Time.deltaTime);
        }

        private bool HasReachedDestination()
        {
            return Vector3.Distance(transform.position, _currentDestination) < 0.1f;
        }

        private void StartTalking()
        {
            _currentState = EnemyState.Talking;
            _talkTimer = Random.Range(minTalkTime, maxTalkTime);
            
            EventManager.OnEnemyStartedTalking?.Invoke(this.transform);
        }

        private void PickNextDestination()
        {
            Transform oldWaypoint = _currentWaypoint;

            // Release the point we are currently standing on so others can use it
            if (_currentWaypoint != null)
            {
                _spawner.ReleaseWaypoint(_currentWaypoint);
                _currentWaypoint = null;
            }

            // Ask the spawner for a free point, ignoring the one we just stood on
            Transform newWaypoint = _spawner.GetFreeWaypoint(oldWaypoint);
            
            if (newWaypoint != null)
            {
                _currentState = EnemyState.MovingToWaypoint;
                _currentWaypoint = newWaypoint;
                _spawner.ClaimWaypoint(_currentWaypoint);
                _currentDestination = _currentWaypoint.position;
            }
            else
            {
                // If there are literally no free points in the room, just exit early
                StartExiting();
            }
        }
        private void StartExiting()
        {
            _currentState = EnemyState.Exiting;
            _currentDestination = _exitPoint.position;
            
            // Release waypoint immediately so another enemy can take it while this one walks out
            if (_currentWaypoint != null)
            {
                _spawner.ReleaseWaypoint(_currentWaypoint);
                _currentWaypoint = null;
            }
        }
    }
}
