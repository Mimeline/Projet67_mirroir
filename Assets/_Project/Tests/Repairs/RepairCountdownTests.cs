// Tests du temps restant du minuteur de réparation.
using NUnit.Framework;
using Project.Repairs.Slot;

namespace Project.Tests.Repairs
{
    public class RepairCountdownTests : CountdownFixture
    {
        [Test]
        public void Set_Running_LeftIsDurationMinusElapsed()
        {
            var countdown = new RepairCountdown();
            countdown.Set(Slot(10000L, 60000L));
            Assert.AreEqual(
                50f,
                countdown.Left,
                Tolerance);
        }

        [Test]
        public void Set_Finished_LeftIsZero()
        {
            var countdown = new RepairCountdown();
            countdown.Set(Slot(90000L, 60000L));
            Assert.AreEqual(
                0f,
                countdown.Left,
                Tolerance);
        }

        [Test]
        public void Text_IsMinutesAndSeconds()
        {
            var countdown = new RepairCountdown();
            countdown.Set(Slot(0L, 125000L));
            Assert.That(countdown.Text, Is.EqualTo("02:05").Or.EqualTo("02:04"));
        }
    }
}
