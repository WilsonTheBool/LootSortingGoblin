using UnityEngine;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;



public static class SeededRandom
{
    public static float GetNext01()
    {
        return Random.value;
    }

    /// <summary>
    /// min = inclusive, max = exclusive
    /// </summary>
    /// <param name="min"></param>
    /// <param name="max"></param>
    /// <returns></returns>
    public static int GetNext(int min, int max)
    {
        return Random.Range(min, max);
    }
}

