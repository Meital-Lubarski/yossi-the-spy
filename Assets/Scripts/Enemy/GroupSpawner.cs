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
        [Tooltip("All possible group spots placed in the scene (5-6 recommended)")]
        [SerializeField] private ListeningGroup[] groupSpotPool;

        [Header("Conversations")]
        [Tooltip("Real hint conversations, indexed by day (clue index)")]
        [SerializeField] private AlienConversation[] realConversations;
        [Tooltip("Fake/confusing conversations for decoy groups")]
        [SerializeField] private AlienConversation[] fakeConversations;

        private DayConfig _currentDayConfig;
        private List<ListeningGroup> _activeGroups = new List<ListeningGroup>();
        private List<Alien> _spawnedGroupAliens = new List<Alien>();

        private void OnEnable()
        {
            EventManager.OnGameStarted += HandleDayStarted;
            EventManager.OnGameOver += HandleDayEnded;
            EventManager.OnListenComplete += ReshuffleGroups;
            EventManager.OnConfusingHintCompleted += ReshuffleGroups;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= HandleDayStarted;
            EventManager.OnGameOver -= HandleDayEnded;
            EventManager.OnListenComplete -= ReshuffleGroups;
            EventManager.OnConfusingHintCompleted -= ReshuffleGroups;
        }

        private void HandleDayStarted(DayConfig dayConfig)
        {
            _currentDayConfig = dayConfig;
            DeactivateAllGroups();
            _spawnedGroupAliens.Clear();
            StartCoroutine(SpawnGroupsNextFrame());
        }

        private IEnumerator SpawnGroupsNextFrame()
        {
            yield return null;
            SpawnGroups();
        }

        private void HandleDayEnded()
        {
            DeactivateAllGroups();
            ReturnAllAliensToPool();
        }

        private void ReshuffleGroups()
        {
            DeactivateAllGroups();
            ReturnAllAliensToPool();
            SpawnGroups();
        }

        private void SpawnGroups()
        {
            int groupCount = Mathf.Clamp(_currentDayConfig.numberOfGroups, 1, groupSpotPool.Length);
            List<int> chosenIndices = PickRandomIndices(groupSpotPool.Length, groupCount);
            int realGroupIndex = Random.Range(0, groupCount);

            int clueIndex = DaysHandle.CluesNumber;

            for (int i = 0; i < chosenIndices.Count; i++)
            {
                ListeningGroup group = groupSpotPool[chosenIndices[i]];
                bool isReal = (i == realGroupIndex);

                AlienConversation assignedConversation = isReal
                    ? GetRealConversation(clueIndex)
                    : GetFakeConversation();

                group.Initialize(isReal, assignedConversation);
                _activeGroups.Add(group);

                SpawnAliensForGroup(group);
            }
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

        private List<int> PickRandomIndices(int total, int count)
        {
            List<int> available = new List<int>();
            for (int i = 0; i < total; i++)
            {
                available.Add(i);
            }

            List<int> chosen = new List<int>();
            for (int i = 0; i < count && available.Count > 0; i++)
            {
                int randomIndex = Random.Range(0, available.Count);
                chosen.Add(available[randomIndex]);
                available.RemoveAt(randomIndex);
            }

            return chosen;
        }
    }
}
