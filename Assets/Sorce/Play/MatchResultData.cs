using UnityEngine;

public struct MatchResultData
{
    public TrainingParamData p1TrainingData;
    public TrainingParamData p2TrainingData;
    public int winner;
}

public static class MatchResultHolder
{
    public static MatchResultData matchResultData;
}
