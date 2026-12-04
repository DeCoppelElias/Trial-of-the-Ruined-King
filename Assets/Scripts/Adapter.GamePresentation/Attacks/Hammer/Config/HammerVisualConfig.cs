using UnityEngine;
[System.Serializable]
public class HammerVisualConfig
{
    public GameObject HammerPrefab;
    public Vector3 InitialScale;
    public Vector3 FinalScale;

    public float ArenaShakeDuration;
    public float ArenaShakeMagnitude;

    public float TelegraphStartOffsetX;
    public float TelegraphEndOffsetX;
    public float TelegraphOffsetY;

    // Each clip's length sets the animator speed so it fills its stage.
    public AnimationClip TelegraphClip;
    public AnimationClip CommitClip;
    public AnimationClip ImpactClip;
    public string AttackTrigger = "Attack";
}