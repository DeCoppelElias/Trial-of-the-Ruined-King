using Domain.Models;
using NUnit.Framework;

namespace Domain.Tests
{
    [TestFixture]
    public class RunFlowTests
    {
        private TestRun _run;

        [SetUp]
        public void SetUp()
        {
            _run = new TestRun();
        }

        [Test]
        public void Start_EntersGameplay_AndEnd_ReturnsToTheMenu()
        {
            _run.Flow.Start();
            Assert.AreEqual(GameState.Gameplay, _run.State.CurrentState);

            _run.Flow.End();
            Assert.AreEqual(GameState.MainMenu, _run.State.CurrentState);
        }

        [Test]
        public void TheClock_RunsOnlyDuringARun()
        {
            _run.Clock.Advance(1f);
            Assert.AreEqual(0f, _run.Clock.TotalElapsedTime);

            _run.Flow.Start();
            _run.Clock.Advance(1f);
            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);

            _run.Flow.End();
            _run.Clock.Advance(1f);
            Assert.AreEqual(1f, _run.Clock.TotalElapsedTime);
        }

        [Test]
        public void Move_OutsideARun_DoesNothing()
        {
            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_WhenDead_DoesNothing()
        {
            _run.Flow.Start();
            _run.Players.DamagePlayer(1);

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(_run.Start, _run.Players.GetPlayerGridPosition());
        }

        [Test]
        public void Move_DuringARun_MovesThePlayer()
        {
            _run.Flow.Start();

            _run.Flow.Move(GridDirection.Up);

            Assert.AreEqual(new GridPosition(1, 2), _run.Players.GetPlayerGridPosition());
        }
    }
}
