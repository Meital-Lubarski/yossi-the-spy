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

        [Tooltip("Extra seconds of invulnerability AFTER Yossi respawns from a strike. " +
                 "During the blink, the respawn delay and this window he cannot lose another strike.")]
        [SerializeField] private float postRespawnInvulnerabilityDuration = 2.5f;

        // True from the moment Yossi is caught until the post-respawn grace window ends.
        // Read by CopAlienStrike and CharacterTimeManagement to suppress strikes.
        public static bool IsInvulnerable { get; private set; }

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

            IsInvulnerable = false;
        }

        private void HandleDayStarted(DayConfig dayConfig)
        {
            StopRespawnCoroutineIfNeeded();
            IsInvulnerable = false;
            SpawnCharacter();
        }

        private void HandleCleanerCaught()
        {
            // Go invulnerable immediately so no further strike can land while Yossi
            // is blinking and waiting to respawn.
            IsInvulnerable = true;

            StopRespawnCoroutineIfNeeded();
            _respawnCoroutine = StartCoroutine(RespawnAfterDelay());
        }

        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(respawnDelayAfterCaught);
            SpawnCharacter();

            // Keep Yossi safe for a short grace window after he reappears, so a cop
            // patrolling near the spawn point cannot instantly take another strike.
            if (postRespawnInvulnerabilityDuration > 0f)
            {
                yield return new WaitForSeconds(postRespawnInvulnerabilityDuration);
            }

            IsInvulnerable = false;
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