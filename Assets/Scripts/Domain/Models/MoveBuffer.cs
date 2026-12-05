using System;

namespace Domain.Models
{
    // The cooldown between moves and the newest press waiting for it. A press is stamped
    // with the clock's step count, which counts real time, so it ages through pauses.
    // See docs/adr/movement.md.
    public sealed class MoveBuffer
    {
        // Absorbs float error so a cooldown of whole steps ends on time.
        private const float Epsilon = 1e-5f;

        private readonly float _cooldown;
        private readonly long _maxAgeSteps;
        private float _cooldownLeft;
        private GridDirection? _pressed;
        private long _pressedAt;

        public MoveBuffer(MoveSettings settings, float stepLength)
        {
            _cooldown = settings.Cooldown;
            // A press always gets the step after it, or a max age under half a step would
            // drop every press.
            _maxAgeSteps = Math.Max(1L, (long)Math.Round(settings.BufferMaxAge / stepLength));
        }

        public void Press(GridDirection direction, long step)
        {
            _pressed = direction;
            _pressedAt = step;
        }

        // Called once per step: counts the cooldown down by the step's game time, then hands
        // out the press once the cooldown is over, unless it has grown too old.
        public bool TryTake(float gameDelta, long step, out GridDirection direction)
        {
            direction = default;
            _cooldownLeft = Math.Max(0f, _cooldownLeft - gameDelta);

            if (_pressed == null) return false;
            if (step - _pressedAt > _maxAgeSteps)
            {
                _pressed = null;
                return false;
            }
            if (_cooldownLeft > Epsilon) return false;

            direction = _pressed.Value;
            _pressed = null;
            return true;
        }

        public void StartCooldown()
        {
            _cooldownLeft = _cooldown;
        }

        public void Clear()
        {
            _pressed = null;
            _cooldownLeft = 0f;
        }
    }
}
