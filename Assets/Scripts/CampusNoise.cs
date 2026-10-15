using System;
using UnityEngine;

public static class CampusNoise
{
    public static event Action<Vector3, float> Emitted;

    public static void Emit(Vector3 position, float radius)
    {
        Emitted?.Invoke(position, radius);
    }
}
