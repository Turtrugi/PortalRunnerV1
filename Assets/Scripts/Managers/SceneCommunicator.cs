using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneCommunicator : MonoBehaviour
{
    public static SceneCommunicator instance;

    #region fields
    public bool isNewGame = true;
    #endregion

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
