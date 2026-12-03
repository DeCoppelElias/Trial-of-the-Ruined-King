using System;

namespace Domain.Models
{
    // Where on the arena an attack goes and which way it faces. Sequence assets store
    // placements by [SerializeReference], so renaming or moving a subclass empties every
    // step that holds it. See docs/adr/attacks.md.
    [Serializable]
    public abstract class Placement
    {
        public abstract bool FitsIn(IArena arena);

        public abstract Placement Copy();
    }
}
