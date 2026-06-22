using System.Collections.Generic;
using UnityEngine;

namespace Enemy
{
    public class ListeningGroup : MonoBehaviour
    {
        [Header("Group Setup")]
        [SerializeField] private GroupListenZone listenZone;
        [SerializeField] private Transform[] idlePositions;
        [SerializeField] private AlienConversation conversation;

        public bool IsRealHint { get; private set; }
        public bool HasBeenCompleted { get; set; }
        public AlienConversation Conversation => conversation;

        private List<Alien> _memberAliens = new List<Alien>();

        public void Initialize(bool isRealHint, AlienConversation assignedConversation)
        {
            IsRealHint = isRealHint;
            HasBeenCompleted = false;
            _memberAliens.Clear();

            if (assignedConversation != null)
            {
                conversation = assignedConversation;
                conversation.ResetConversationState();
            }

            gameObject.SetActive(true);
        }

        public void AssignAlien(Alien alien, int positionIndex)
        {
            if (positionIndex < 0 || positionIndex >= idlePositions.Length) return;

            _memberAliens.Add(alien);
            alien.InitializeAsGroupMember(idlePositions[positionIndex]);
        }

        public void Deactivate()
        {
            _memberAliens.Clear();
            HasBeenCompleted = false;
            gameObject.SetActive(false);
        }

        public int GetIdlePositionCount()
        {
            return idlePositions.Length;
        }
    }
}
