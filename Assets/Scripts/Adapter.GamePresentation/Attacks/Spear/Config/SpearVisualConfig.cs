using System;
using UnityEngine;

[Serializable]
public class SpearVisualConfig
{
    public GameObject SpearPrefab;
    public float SpearGroundY;
    public float SpearChargeY;
    [Tooltip("From the model's pivot to its tip, in tiles.")]
    public float TipOffset;
}