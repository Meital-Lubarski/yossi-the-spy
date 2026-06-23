using System;
using System.Collections;
using Character;
using UnityEngine;

namespace Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        private void Start()
        {
            TutorialEventManager.OnTutorialStart?.Invoke();
        }
    }
}
