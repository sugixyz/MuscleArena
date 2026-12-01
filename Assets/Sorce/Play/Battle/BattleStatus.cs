using System;
using UnityEngine;

[Serializable]
public struct BattleStatus
{
    public int attackPower;   // 攻撃力（実数値）
    public float attackSpeed;   //攻撃速度（割合値）
    public float moveSpeed;     //移動速度（割合値）
    public float jumpForce;     //ジャンプ力（割合値）
    public int hp;            //体力（実数値）

    public void CalculateBattleStatus(TrainingParamData trainingData)
    {
        // トレーニングデータに基づいてステータスを計算
        attackPower = trainingData.attackPowerCount;                //入力回数を実数値そのまま使用
        attackSpeed = trainingData.attackSpeedCount * 0.01f + 1.0f; //入力回数を％に変換して使用
        moveSpeed = trainingData.moveSpeedCount * 0.01f + 1.0f;     //入力回数を％に変換して使用
        jumpForce = trainingData.jumpForceCount * 0.01f + 1.0f;     //入力回数を％に変換して使用
        hp = trainingData.hpCount;                                  //入力回数を実数値そのまま使用
    }
}
