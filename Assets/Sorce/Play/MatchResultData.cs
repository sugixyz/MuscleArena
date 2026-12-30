using UnityEngine;

public static class MatchResultHolder
{
    public static int winner;
    public static TrainingParamData p1TrainingData;
    public static TrainingParamData p2TrainingData;

    public static void Reset()
    {
        winner = 0;
        p1TrainingData = new TrainingParamData();
        p2TrainingData = new TrainingParamData();
    }
}
