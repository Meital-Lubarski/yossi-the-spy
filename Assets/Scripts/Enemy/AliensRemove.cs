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
                if (alien.gameObject.activeInHierarchy && !alien.IsWalker)
                {
                    AlienPool.Instance.Return(alien);
                }
            }
        }
    }
}
