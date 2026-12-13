using System;
using UnityEngine;

public class GameEventManager : MonoBehaviour
{
    public static GameEventManager Instance { get; private set; }

    //プレイヤー生成時に呼ばれるイベント
    public Action<Player> OnSpawnPlayer;
    //プレイヤー死亡時に呼ばれるイベント
    public Action OnDeathPlayer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
