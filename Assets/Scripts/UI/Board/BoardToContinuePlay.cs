using System;
using GeneralScripts;
using UnityEngine;

namespace UI.Board
{
    public class BoardToContinuePlay : MonoBehaviour
    {
        [SerializeField] private GameObject continuePlayText;
        private bool _canContinue = true;

        private void Awake()
        {
            continuePlayText.SetActive(_canContinue);
        }

        private void OnEnable()
        {
            EventManager.OnPassMaxDays += ChangeContinueFalse;
            EventManager.OnAllCluesCollected += ChangeContinueFalse;
        }

        private void OnDisable()
        {
            EventManager.OnPassMaxDays -= ChangeContinueFalse;
            EventManager.OnAllCluesCollected -=  ChangeContinueFalse;
        }
        private void ChangeContinueFalse()
        {
            ChangeContinue(false);
        }
        
        private void ChangeContinueTrue()
        {
            ChangeContinue(true);
        }


        private void ChangeContinue(bool showContinue)
        {
            continuePlayText.SetActive(showContinue);
        }
    }
}
