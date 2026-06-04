using System;
using System.Collections.Generic;
using GeneralScripts;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enemy
{
    public class EnemyPrefub : MonoBehaviour, IPoolable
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

        private EnemyState _currentState;
        
        // Navigation Variables
        private Vector3 _currentDestination;
        private Transform _exitPoint;
        private List<Transform> _patrolPoints;
        
        // Timers & Logic
        private float _leaveTimer;
        private float _talkTimer;
        private bool _isTarget;
        private Action<EnemyPrefub> _onReturnToPool;

        public void Reset()
        {
            _leaveTimer = 0f;
            _talkTimer = 0f;
            _currentState = EnemyState.MovingToWaypoint;
        }

        public void Initialize(bool isTarget, DayConfig dayConfig, Transform startPoint, Transform exitPoint, List<Transform> patrolPoints, Action<EnemyPrefub> onReturnCallback)
        {
            _isTarget = isTarget;
            _exitPoint = exitPoint;
            _patrolPoints = patrolPoints;
            _onReturnToPool = onReturnCallback;

            transform.position = startPoint.position;

            if (listenZone != null) listenZone.gameObject.SetActive(isTarget);
            if (suspicionTest != null) suspicionTest.enabled = isTarget;

            if (_isTarget)
            {
                spriteRenderer.color = targetEnemyColor;
                float bufferTime = 15f; 
                _leaveTimer = dayConfig.requiredListeningTime + bufferTime;
            }
            else
            {
                spriteRenderer.color = regularEnemyColor;
                _leaveTimer = Random.Range(10f, 25f); 
            }

            PickRandomDestination();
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
                        PickRandomDestination();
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

        private void PickRandomDestination()
        {
            if (_patrolPoints == null || _patrolPoints.Count == 0) return;
            
            int randomIndex = Random.Range(0, _patrolPoints.Count);
            _currentDestination = _patrolPoints[randomIndex].position;
        }
    }
}
