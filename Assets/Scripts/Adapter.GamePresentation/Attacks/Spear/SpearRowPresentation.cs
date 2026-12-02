using Domain.Models;
using UnityEngine;
public class SpearRowPresentation : SpearPresentationBase
{
    public SpearRowPresentation(
        Attack attack,
        ArenaSpace arenaSpace,
        Transform parent,
        TileVisualizer tileVisualizer,
        AudioPlayer audioPlayer,
        SpearVisualConfig visualConfig,
        SpearAudioConfig audioConfig)
        : base(attack, arenaSpace, parent, tileVisualizer, audioPlayer, visualConfig, audioConfig)
    {
    }

    protected override Quaternion CalculateSpearRotation(Vector3 direction)
    {
        float zRotation = direction.x > 0 ? -90f : 90f;
        return Quaternion.Euler(90f, 0f, zRotation);
    }

    protected override string GetSpearInstanceName()
    {
        return "SpearProjectile_Row";
    }
}
