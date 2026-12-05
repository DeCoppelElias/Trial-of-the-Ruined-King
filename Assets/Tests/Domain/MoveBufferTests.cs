using Domain.Models;
using NUnit.Framework;

namespace Domain.Tests
{
    // A step is 0.0625 s, as on the test clock. The cooldown lasts 2 steps of game time,
    // and a press lives at most 3 steps of real time.
    [TestFixture]
    public class MoveBufferTests
    {
        private const float Step = 0.0625f;
        private MoveBuffer _moves;

        [SetUp]
        public void SetUp()
        {
            _moves = new MoveBuffer(new MoveSettings(cooldown: 0.125f, bufferMaxAge: 0.1875f), Step);
        }

        private bool Take(long step, out GridDirection direction, float gameDelta = Step)
        {
            return _moves.TryTake(gameDelta, step, out direction);
        }

        [Test]
        public void NoPress_TakesNothing()
        {
            Assert.IsFalse(Take(1, out _));
        }

        [Test]
        public void APress_IsTakenOnTheNextStep_Once()
        {
            _moves.Press(GridDirection.Up, 0);

            Assert.IsTrue(Take(1, out GridDirection direction));
            Assert.AreEqual(GridDirection.Up.DeltaY, direction.DeltaY);
            Assert.IsFalse(Take(2, out _), "a press is taken once");
        }

        [Test]
        public void DuringTheCooldown_APressWaitsForItsEnd()
        {
            _moves.StartCooldown();
            _moves.Press(GridDirection.Left, 0);

            Assert.IsFalse(Take(1, out _), "one step of cooldown left");
            Assert.IsTrue(Take(2, out GridDirection direction));
            Assert.AreEqual(GridDirection.Left.DeltaX, direction.DeltaX);
        }

        [Test]
        public void TheNewestPress_Wins()
        {
            _moves.StartCooldown();
            _moves.Press(GridDirection.Left, 0);
            _moves.Press(GridDirection.Right, 1);

            Take(1, out _);
            Assert.IsTrue(Take(2, out GridDirection direction));
            Assert.AreEqual(GridDirection.Right.DeltaX, direction.DeltaX);
        }

        [Test]
        public void APressOlderThanTheMaxAge_IsDropped()
        {
            var moves = new MoveBuffer(new MoveSettings(cooldown: 1f, bufferMaxAge: 0.1875f), Step);
            moves.StartCooldown();
            moves.Press(GridDirection.Up, 10);

            for (long step = 11; step <= 14; step++) Assert.IsFalse(moves.TryTake(Step, step, out _));
            for (long step = 15; step <= 40; step++) Assert.IsFalse(moves.TryTake(Step, step, out _), "dropped, never taken");
        }

        [Test]
        public void APressAtTheMaxAge_IsStillTaken()
        {
            _moves.Press(GridDirection.Up, 10);

            Assert.IsTrue(Take(13, out _), "3 steps old");
        }

        [Test]
        public void TheCooldown_CountsGameTime()
        {
            _moves.StartCooldown();
            _moves.Press(GridDirection.Up, 2);

            for (long step = 1; step <= 3; step++) Assert.IsFalse(Take(step, out _, gameDelta: Step / 2f));
            Assert.IsTrue(Take(4, out _, gameDelta: Step / 2f), "half speed takes twice the steps");
        }

        [Test]
        public void InSlowMotion_APressMadeEarlyInTheCooldown_Expires()
        {
            _moves.StartCooldown();
            _moves.Press(GridDirection.Up, 0);

            for (long step = 1; step <= 8; step++) Assert.IsFalse(Take(step, out _, gameDelta: Step / 2f));
        }

        [Test]
        public void Clear_DropsThePressAndTheCooldown()
        {
            _moves.StartCooldown();
            _moves.Press(GridDirection.Up, 0);

            _moves.Clear();

            Assert.IsFalse(Take(1, out _), "the press is gone");
            _moves.Press(GridDirection.Up, 1);
            Assert.IsTrue(Take(2, out _), "no cooldown is left");
        }

        [Test]
        public void Settings_RejectNegativeLengths()
        {
            Assert.Throws<System.ArgumentException>(() => new MoveSettings(-0.1f, 0.1f));
            Assert.Throws<System.ArgumentException>(() => new MoveSettings(0.1f, -0.1f));
        }

        [Test]
        public void WithAMaxAgeOfZero_APressStillLandsOnTheNextStep()
        {
            var moves = new MoveBuffer(new MoveSettings(cooldown: 0f, bufferMaxAge: 0f), Step);
            moves.Press(GridDirection.Up, 0);

            Assert.IsTrue(moves.TryTake(Step, 1, out _));
        }
    }
}
