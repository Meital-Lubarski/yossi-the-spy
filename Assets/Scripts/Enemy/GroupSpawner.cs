using System.Collections;
using System.Collections.Generic;
using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class GroupSpawner : MonoBehaviour
    {
        [Header("Group Spots Pool")]
        [SerializeField] private ListeningGroup[] groupSpotPool;

        [Header("Walk-In Entry Point")]
        [SerializeField] private Transform doorEntryPoint;

        [Header("Conversations")]
        [SerializeField] private AlienConversation[] realConversations;
        [SerializeField] private AlienConversation[] fakeConversations;

        private DayConfig _currentDayConfig;
        private List<ListeningGroup> _activeGroups = new List<ListeningGroup>();
        private List<Alien> _spawnedGroupAliens = new List<Alien>();
        private List<int> _usedSpotIndices = new List<int>();

        private void OnEnable()
        {
            EventManager.OnGameStarted += HandleDayStarted;
            EventManager.OnGameOver += HandleDayEnded;
            EventManager.OnListenComplete += HandleHintCollected;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= HandleDayStarted;
            EventManager.OnGameOver -= HandleDayEnded;
            EventManager.OnListenComplete -= HandleHintCollected;
        }

        private void HandleDayStarted(DayConfig dayConfig)
        {
            _currentDayConfig = dayConfig;
            DeactivateAllGroups();
            ReturnAllAliensToPool();
            _usedSpotIndices.Clear();
            StartCoroutine(SpawnInitialGroupNextFrame());
        }

        private IEnumerator SpawnInitialGroupNextFrame()
        {
            yield return null;
            SpawnInitialGroup();
        }

        private void SpawnInitialGroup()
        {
            int spotIndex = Random.Range(0, groupSpotPool.Length);
            _usedSpotIndices.Add(spotIndex);

            ListeningGroup group = groupSpotPool[spotIndex];
            AlienConversation conv = GetRealConversation(DaysHandle.CluesNumber);

            group.Initialize(true, conv);
            _activeGroups.Add(group);
            SpawnAliensForGroup(group);
        }

        private void HandleHintCollected()
        {
            if (_usedSpotIndices.Count < groupSpotPool.Length)
            {
                SpawnGroupWalkIn();
            }

            ReshuffleConversations();
        }

        private void SpawnGroupWalkIn()
        {
            List<int> available = new List<int>();
            for (int i = 0; i < groupSpotPool.Length; i++)
            {
                if (!_usedSpotIndices.Contains(i))
                    available.Add(i);
            }

            int spotIndex = available[Random.Range(0, available.Count)];
            _usedSpotIndices.Add(spotIndex);

            ListeningGroup group = groupSpotPool[spotIndex];
            AlienConversation conv = GetFakeConversation();

            group.InitializeWalkIn(false, conv);
            _activeGroups.Add(group);

            int alienCount = Mathf.Min(_currentDayConfig.aliensPerGroup, group.GetIdlePositionCount());
            for (int i = 0; i < alienCount; i++)
            {
                Alien alien = AlienPool.Instance.Get();
                group.AssignAlienWalkIn(alien, i, doorEntryPoint.position);
                _spawnedGroupAliens.Add(alien);
            }
        }

        private void ReshuffleConversations()
        {
            if (_activeGroups.Count == 0) return;

            int realIndex = Random.Range(0, _activeGroups.Count);
            int clueIndex = DaysHandle.CluesNumber;

            for (int i = 0; i < _activeGroups.Count; i++)
            {
                bool isReal = (i == realIndex);
                AlienConversation conv = isReal
                    ? GetRealConversation(clueIndex)
                    : GetFakeConversation();

                _activeGroups[i].Reassign(isReal, conv);
            }
        }

        private void HandleDayEnded()
        {
            DeactivateAllGroups();
            ReturnAllAliensToPool();
        }

        private void SpawnAliensForGroup(ListeningGroup group)
        {
            int alienCount = Mathf.Min(_currentDayConfig.aliensPerGroup, group.GetIdlePositionCount());

            for (int i = 0; i < alienCount; i++)
            {
                Alien alien = AlienPool.Instance.Get();
                group.AssignAlien(alien, i);
                _spawnedGroupAliens.Add(alien);
            }
        }

        private void DeactivateAllGroups()
        {
            foreach (ListeningGroup group in _activeGroups)
            {
                group.Deactivate();
            }
            _activeGroups.Clear();
        }

        private void ReturnAllAliensToPool()
        {
            foreach (Alien alien in _spawnedGroupAliens)
            {
                if (alien.gameObject.activeSelf)
                {
                    AlienPool.Instance.Return(alien);
                }
            }
            _spawnedGroupAliens.Clear();
        }

        private AlienConversation GetRealConversation(int clueIndex)
        {
            if (realConversations == null || realConversations.Length == 0) return null;
            int index = Mathf.Min(clueIndex, realConversations.Length - 1);
            return realConversations[index];
        }

        private AlienConversation GetFakeConversation()
        {
            if (fakeConversations == null || fakeConversations.Length == 0) return null;
            return fakeConversations[Random.Range(0, fakeConversations.Length)];
        }
    }
}
