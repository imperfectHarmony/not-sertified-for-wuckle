using System;
using System.Collections;
using UnityEngine;

namespace NefariousWuckleMod.MonoBehaviours
{
    public class CatMembraneCoroutineRunner : MonoBehaviour
    {
        public static CatMembraneCoroutineRunner? Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        public void Run(IEnumerator coroutine)
        {
            StartCoroutine(coroutine);
        }
    }
}
