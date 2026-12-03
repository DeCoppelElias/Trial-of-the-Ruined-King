using UnityEngine;

// The scene objects an attack presentation may use, which an asset cannot hold.
public sealed class AttackPresentationContext
{
    public ArenaSpace ArenaSpace { get; }
    public Transform Parent { get; }
    public TileVisualizer TileVisualizer { get; }
    public AudioPlayer AudioPlayer { get; }
    public ArenaShaker ArenaShaker { get; }

    public AttackPresentationContext(ArenaSpace arenaSpace, Transform parent, TileVisualizer tileVisualizer,
        AudioPlayer audioPlayer, ArenaShaker arenaShaker)
    {
        ArenaSpace = arenaSpace;
        Parent = parent;
        TileVisualizer = tileVisualizer;
        AudioPlayer = audioPlayer;
        ArenaShaker = arenaShaker;
    }
}
