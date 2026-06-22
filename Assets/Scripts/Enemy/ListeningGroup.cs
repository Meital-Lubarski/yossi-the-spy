using System;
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
        private int _pendingArrivals;

        public void Initialize(bool isRealHint, AlienConversation assignedConversation)
        {
            IsRealHint = isRealHint;
            HasBeenCompleted = false;
            _memberAliens.Clear();
            _pendingArrivals = 0;

            if (assignedConversation != null)
            {
                conversation = assignedConversation;
                conversation.ResetConversationState();
            }

            SetListenZoneActive(true);
            gameObject.SetActive(true);
        }

        public void InitializeWalkIn(bool isRealHint, AlienConversation assignedConversation)
        {
            IsRealHint = isRealHint;
            HasBeenCompleted = false;
            _memberAliens.Clear();
            _pendingArrivals = 0;

            if (assignedConversation != null)
            {
                conversation = assignedConversation;
                conversation.ResetConversationState();
            }

            SetListenZoneActive(false);
            gameObject.SetActive(true);
        }

        public void Reassign(bool isRealHint, AlienConversation assignedConversation)
        {
            IsRealHint = isRealHint;
            HasBeenCompleted = false;

            if (assignedConversation != null)
            {
                conversation = assignedConversation;
                conversation.ResetConversationState();
            }
        }

        public void AssignAlien(Alien alien, int positionIndex)
        {
            if (positionIndex < 0 || positionIndex >= idlePositions.Length) return;

            _memberAliens.Add(alien);
            alien.InitializeAsGroupMember(idlePositions[positionIndex]);
        }

        public void AssignAlienWalkIn(Alien alien, int positionIndex, Vector3 startPosition)
        {
            if (positionIndex < 0 || positionIndex >= idlePositions.Length) return;

            _memberAliens.Add(alien);
            _pendingArrivals++;
            alien.InitializeAsGroupMemberWalkIn(idlePositions[positionIndex], startPosition, OnAlienArrived);
        }

        private void OnAlienArrived()
        {
            _pendingArrivals--;
            if (_pendingArrivals <= 0 && gameObject.activeSelf)
            {
                SetListenZoneActive(true);
            }
        }

        public void Deactivate()
        {
            _memberAliens.Clear();
            _pendingArrivals = 0;
            HasBeenCompleted = false;
            gameObject.SetActive(false);
        }

        public int GetIdlePositionCount()
        {
            return idlePositions.Length;
        }

        private void SetListenZoneActive(bool active)
        {
            if (listenZone != null)
                listenZone.gameObject.SetActive(active);
        }
    }
}
