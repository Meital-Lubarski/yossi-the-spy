using System;
using System.Collections;
using Character;
using UnityEngine;

namespace Tutorial
{
    public class PlayerTutorial : MonoBehaviour
    {
        [SerializeField] private Transform playerStartPoint;
        [SerializeField] private float moveSpeed = 5f;

        private PlayerMovement _playerMovement;

        private void Awake()
        {
            this._playerMovement = this.GetComponent<PlayerMovement>();
            _playerMovement.enabled = false;
        }

        private void OnEnable()
        {
            TutorialEventManager.OnTutorialStart += MovePlayer;
        }

        private void OnDisable()
        {
            TutorialEventManager.OnTutorialStart -= MovePlayer;
        }

        private void MovePlayer()
        {
            StartCoroutine(MoveToPosition(playerStartPoint.position, moveSpeed));
        }
        private IEnumerator MoveToPosition(Vector3 destination, float speed)
        {
            while (Vector3.Distance(transform.position, destination) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
                yield return null; 
            }

            transform.position = destination;

            _playerMovement.enabled = true;
            
            TutorialEventManager.OnPlayerMoved?.Invoke();
        }
    }
}
