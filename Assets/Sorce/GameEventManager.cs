using System;
using UnityEngine;

public class GameEventManager : MonoBehaviour
{
    public static GameEventManager Instance { get; private set; }

    //プレイヤー生成時に呼ばれるイベント
    public Action<Player> OnSpawnPlayer;
    //プレイヤー死亡時に呼ばれるイベント
    public Action OnDeathPlayer;
    //タイマーが更新された時に呼ばれるイベント（1秒毎）
    public Action<int> OnUpdateTimer;
    //トレーニングの効果を更新するときに呼ばれるイベント
    public Action<string, int> OnUpdateTrainingStat;
    //トレーニングの効果表示を消す時に呼ばれるイベント
    public Action<int> OnCloseTrainingStat;
    //HPの初期化時に呼ぶイベント
    public Action<float, float, int> OnSetHpUI;
    //HPの更新時に呼ばれるイベント
    public Action<float, int> OnUpdateHpUI;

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
