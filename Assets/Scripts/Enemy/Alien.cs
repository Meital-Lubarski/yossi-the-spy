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
            Exiting,
            GroupIdle
        }

        [Header("Components")]
        [Tooltip("The trigger area for listening")]
        [SerializeField] private ListenZone listenZone;
        [Tooltip("The script that handles visual suspicion")]
        [SerializeField] private EnemySuspiciousTest suspicionTest;
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Header("Visuals")]
        [Tooltip("Random sprite assigned each time the alien spawns")]
        [SerializeField] private Sprite[] spritePool;
        [SerializeField] private Color regularEnemyColor = Color.white;
        [SerializeField] private Color targetEnemyColor = Color.magenta;
        [SerializeField] private Color groupAlienColor = Color.cyan;

        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float minTalkTime = 2f;
        [SerializeField] private float maxTalkTime = 5f;

        [Header("Group Idle Settings")]
        [SerializeField] private float idleSwayRadius = 0.3f;
        [SerializeField] private float idleSwaySpeed = 0.5f;

        public bool IsTarget { get; private set; }

        private EnemyState _currentState;

        // Navigation Variables
        private AlienSpawner _spawner;
        private Transform _currentWaypoint;
        private Vector3 _currentDestination;
        private Transform _exitPoint;

        // Group Idle Variables
        private Vector3 _idleCenter;
        private Vector3 _idleTargetOffset;
        private float _idleSwayTimer;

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
            RandomizeSprite();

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
                _leaveTimer = Mathf.Infinity;
            }
            else
            {
                spriteRenderer.color = regularEnemyColor;
                _leaveTimer = Random.Range(10f, 25f);
            }

            PickNextDestination();
        }

        public void InitializeAsGroupMember(Transform idlePosition)
        {
            Reset();

            IsTarget = false;
            _spawner = null;
            _onReturnToPool = null;
            _currentState = EnemyState.GroupIdle;

            transform.position = idlePosition.position;
            _idleCenter = idlePosition.position;
            _idleSwayTimer = Random.Range(0f, 10f);
            PickNewIdleTarget();

            gameObject.SetActive(true);
            RandomizeSprite();

            if (listenZone != null)
            {
                Collider2D zoneCollider = listenZone.GetComponent<Collider2D>();
                if (zoneCollider != null)
                {
                    zoneCollider.enabled = false;
                }
                listenZone.enabled = false;
            }

            if (suspicionTest != null) suspicionTest.enabled = false;

            //spriteRenderer.color = groupAlienColor;
        }

        private void Update()
        {
            if (_currentState == EnemyState.GroupIdle)
            {
                HandleGroupIdle();
                return;
            }

            HandleGlobalTimer();
            HandleStateMachine();
        }

        private void HandleGroupIdle()
        {
            _idleSwayTimer -= Time.deltaTime;

            if (_idleSwayTimer <= 0f)
            {
                PickNewIdleTarget();
            }

            Vector3 targetPosition = _idleCenter + _idleTargetOffset;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, idleSwaySpeed * Time.deltaTime);
        }

        private void PickNewIdleTarget()
        {
            Vector2 randomOffset = Random.insideUnitCircle * idleSwayRadius;
            _idleTargetOffset = new Vector3(randomOffset.x, randomOffset.y, 0f);
            _idleSwayTimer = Random.Range(1.5f, 3.5f);
        }

        private void RandomizeSprite()
        {
            if (spritePool == null || spritePool.Length == 0) return;
            spriteRenderer.sprite = spritePool[Random.Range(0, spritePool.Length)];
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

            if (_currentWaypoint != null)
            {
                _spawner.ReleaseWaypoint(_currentWaypoint);
                _currentWaypoint = null;
            }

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
                StartExiting();
            }
        }

        private void StartExiting()
        {
            _currentState = EnemyState.Exiting;
            _currentDestination = _exitPoint.position;

            if (_currentWaypoint != null)
            {
                _spawner.ReleaseWaypoint(_currentWaypoint);
                _currentWaypoint = null;
            }
        }
    }
}
