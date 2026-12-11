// Tests du recalage du minuteur : attente avant revérification et horloge du serveur recalée.
using NUnit.Framework;
using Project.Common.Clock;
using Project.Repairs.Slot;

namespace Project.Tests.Repairs
{
    public class RepairRealignTests : CountdownFixture
    {
        [Test]
        public void Defer_Finished_KeepsTwoSecondsToRecheck()
        {
            var countdown = new RepairCountdown();
            countdown.Defer(true);
            countdown.Set(Slot(90000L, 60000L));
            Assert.AreEqual(
                2f,
                countdown.Left,
                0.5f);
        }

        [Test]
        public void Set_AfterClockResync_RealignsLeft()
        {
            var countdown = new RepairCountdown();
            var slot = Slot(10000L, 60000L);
            countdown.Set(slot);
            ServerClock.OffsetMs = 20000L;
            countdown.Set(slot);
            Assert.AreEqual(
                30f,
                countdown.Left,
                Tolerance);
        }
    }
}
