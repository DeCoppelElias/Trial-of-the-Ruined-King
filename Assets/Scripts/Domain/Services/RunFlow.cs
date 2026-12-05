using Domain.Models;
using Domain.Ports.Driving;

namespace Domain.Services
{
    public class RunFlow : IRunFlow
    {
        private readonly GameStateService _state;
        private readonly TimeService _clock;
        private readonly AttackService _attacks;
        private readonly AttackSpawner _spawner;
        private readonly CoinService _coins;
        private readonly PlayerService _players;

        private readonly MoveBuffer _moves;
        private readonly TimeHoldSettings _holds;

        public RunFlow(GameStateService state, TimeService clock, AttackService attacks, AttackSpawner spawner,
            CoinService coins, PlayerService players, MoveSettings moves, TimeHoldSettings holds)
        {
            _holds = holds;
            _state = state;
            _clock = clock;
            _attacks = attacks;
            _spawner = spawner;
            _coins = coins;
            _players = players;
            _moves = new MoveBuffer(moves, clock.StepLength);
            clock.SetStep(Step);
            // A press never outlives the state it was made in, so none reaches the next run.
            state.OnStateChanged += (from, to) => _moves.Clear();
        }

        // A queued move applies first, so it acts on the world the player saw when pressing.
        // Existing attacks move next. New attacks spawn after, each advanced only by the time
        // since its scheduled moment. A coin follows, so its rolls come after the attacks'.
        // Hits are checked on the moved-to tile, then again last, so a new attack is checked
        // in the step it spawns.
        // See docs/adr/game-state.md, docs/adr/movement.md and docs/adr/domain-spawning.md.
        public void Step(float gameDelta)
        {
            if (_state.CurrentState == GameState.Playing) ApplyQueuedMove(gameDelta);
            _attacks.Advance(gameDelta);
            _spawner.Step(gameDelta);
            _coins.Step(gameDelta);
            if (_state.CurrentState == GameState.Playing) CheckForHits();
        }

        // Only queues the press. The next step applies it, after the cooldown.
        public void Move(GridDirection direction)
        {
            if (_state.CurrentState != GameState.Playing) return;

            _moves.Press(direction, _clock.StepCount);
        }

        // The move is reported before the hit is checked, so a coin on the tile is
        // collected even when the same move kills the player. The new tile is checked
        // before attacks advance, so stepping into an Impact that ends within this step
        // still hits. A blocked move starts no cooldown, so the next press corrects it at once.
        private void ApplyQueuedMove(float gameDelta)
        {
            if (!_moves.TryTake(gameDelta, _clock.StepCount, out GridDirection direction)) return;
            if (!_players.MovePlayer(direction)) return;

            _moves.StartCooldown();
            _attacks.Rearm();
            CheckForHits();
        }

        // A hit that kills gets the death's ramp from PlayerDied instead of a hit stop.
        // See docs/adr/game-clock.md.
        private void CheckForHits()
        {
            bool hit = _players.CheckForHits();
            if (!_players.IsPlayerAlive()) _state.PlayerDied();
            else if (hit && _holds.HitStop > 0f) _clock.Pause(_holds.HitStop);
        }
    }
}
