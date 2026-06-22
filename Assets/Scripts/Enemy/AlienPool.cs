using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class AlienPool : MonoSingleton<AlienPool>
    {
        [SerializeField] private Alien[] prefabs;
        [SerializeField] private int poolSize = 10;
        [SerializeField] private int increaseSize = 5;

        private readonly Stack<Alien> _available = new Stack<Alien>();

        private void Awake()
        {
            IncreasePoolSize(poolSize);
        }

        public Alien Get()
        {
            var alien = _available.Pop();
            alien.gameObject.SetActive(true);
            alien.Reset();

            if (_available.Count < 1)
            {
                IncreasePoolSize(increaseSize);
            }

            return alien;
        }

        public void Return(Alien alien)
        {
            alien.gameObject.SetActive(false);
            _available.Push(alien);
        }

        private void IncreasePoolSize(int size)
        {
            for (int i = 0; i < size; i++)
            {
                Alien prefab = prefabs[Random.Range(0, prefabs.Length)];
                var instance = Instantiate(prefab, transform);
                Return(instance);
            }
        }
    }
}
