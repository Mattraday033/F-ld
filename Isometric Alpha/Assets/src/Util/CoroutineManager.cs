using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class CoroutineManager : MonoBehaviour
{
    public static GameObject holder => instance.gameObject;

    private static CoroutineManager instance;

    // Lets static classes run coroutines. Returns false when there is no live CoroutineManager
    // (e.g. a scene was entered without passing through the Start Menu), so callers can fall back.
    public static bool tryStartCoroutine(IEnumerator routine)
    {
        if (instance == null || !instance.isActiveAndEnabled)
        {
            return false;
        }

        instance.StartCoroutine(routine);
        return true;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }
}
