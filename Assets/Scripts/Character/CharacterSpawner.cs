using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Character
{
    public class CharacterSpawner : MonoBehaviour
    {
        [SerializeField] private Transform character;
        [SerializeField] private Transform[] spawnPoints;

        private int _lastSpawnIndex = -1;

        private void OnEnable()
        {
            EventManager.OnGameStarted += HandleDayStarted;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= HandleDayStarted;
        }

        private void HandleDayStarted(DayConfig dayConfig)
        {
            if (character == null || spawnPoints == null || spawnPoints.Length == 0) return;

            int index;
            if (spawnPoints.Length == 1)
            {
                index = 0;
            }
            else
            {
                do
                {
                    index = Random.Range(0, spawnPoints.Length);
                } while (index == _lastSpawnIndex);
            }

            _lastSpawnIndex = index;
            character.position = spawnPoints[index].position;
        }
    }
}
