// Tests du choix par défaut de la voiture à la fin d'une box (D33).
using NUnit.Framework;
using Project.Boxes.Opening.Data;
using Project.Save;

namespace Project.Tests.Boxes
{
    public class OpeningChoicesTests
    {
        [Test]
        public void DefaultCar_Wreck_IsRecycle()
        {
            Assert.AreEqual(OpeningChoices.Recycle, OpeningChoices.DefaultCar("wreck"));
        }

        [Test]
        public void DefaultCar_Damaged_IsKeep()
        {
            Assert.AreEqual(OpeningChoices.Keep, OpeningChoices.DefaultCar("damaged"));
        }

        [Test]
        public void Begin_WreckDrawn_RecyclesCar()
        {
            OpeningChoices.Begin(new SaveDrawnCar { state = "wreck" });
            Assert.AreEqual(OpeningChoices.Recycle, OpeningChoices.Car);
        }

        [Test]
        public void Begin_DamagedDrawn_KeepsCar()
        {
            OpeningChoices.Begin(new SaveDrawnCar { state = "damaged" });
            Assert.AreEqual(OpeningChoices.Keep, OpeningChoices.Car);
        }

        [Test]
        public void Begin_NoCar_LeavesCarNull()
        {
            OpeningChoices.Begin(null);
            Assert.IsNull(OpeningChoices.Car);
        }
    }
}
