using System;
using UnityEngine;

// Pressure meter step
[Serializable]
public class PressureStage
{
    [Tooltip("How full the meter must be (0-1).")]
    [Range(0f, 1f)] public float at = 1f / 3f;

    [Tooltip("How many perks the AI takes.")]
    public int perksLost = 1;

    [Tooltip("Lock out the most-invested skill tree branch and resets meter.")]
    public bool locksBranch = false;
}