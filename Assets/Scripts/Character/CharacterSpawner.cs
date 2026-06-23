using System.Collections;
using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Character
{
    public class CharacterSpawner : MonoBehaviour
    {
        [SerializeField] private Transform character;
        [SerializeField] private Transform[] spawnPoints;

        [Header("Caught Respawn")]
        [SerializeField] private float respawnDelayAfterCaught = 1.2f;

        private int _lastSpawnIndex = -1;
        private Coroutine _respawnCoroutine;

        private void OnEnable()
        {
            EventManager.OnGameStarted += HandleDayStarted;
            EventManager.OnCleanerCaught += HandleCleanerCaught;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= HandleDayStarted;
            EventManager.OnCleanerCaught -= HandleCleanerCaught;
        }

        private void HandleDayStarted(DayConfig dayConfig)
        {
            StopRespawnCoroutineIfNeeded();
            SpawnCharacter();
        }

        private void HandleCleanerCaught()
        {
            StopRespawnCoroutineIfNeeded();
            _respawnCoroutine = StartCoroutine(RespawnAfterDelay());
        }

        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(respawnDelayAfterCaught);
            SpawnCharacter();
            _respawnCoroutine = null;
        }

        private void StopRespawnCoroutineIfNeeded()
        {
            if (_respawnCoroutine != null)
            {
                StopCoroutine(_respawnCoroutine);
                _respawnCoroutine = null;
            }
        }

        private void SpawnCharacter()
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