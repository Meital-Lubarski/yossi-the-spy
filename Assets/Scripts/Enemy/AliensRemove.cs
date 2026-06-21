using DayManagement;
using GeneralScripts;
using UnityEngine;

namespace Enemy
{
    public class AliensRemove : MonoBehaviour
    {
        private void OnEnable()
        {
            // Whenever a new day starts, wipe the room clean
            EventManager.OnGameStarted += ResetAllEnemies;
        }

        private void OnDisable()
        {
            EventManager.OnGameStarted -= ResetAllEnemies;
        }

        private void ResetAllEnemies(DayConfig config)
        {
            // FindObjectsSortMode.None is the most performant way to search in modern Unity
            Alien[] activeAliens = FindObjectsByType<Alien>(FindObjectsSortMode.None);
        
            foreach (Alien alien in activeAliens)
            {
                if (alien.gameObject.activeInHierarchy)
                {
                    // Force the alien back into the pool. 
                    // The SimplePool handles turning gameObject.SetActive(false).
                    AlienPool.Instance.Return(alien);
                }
            }
        }
    }
}
