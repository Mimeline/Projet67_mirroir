// Tests des libellés français des états et des raretés, et du repli pour une valeur inconnue.
using NUnit.Framework;
using Project.Common.Labels;
using Project.Inventory.Data;

namespace Project.Tests.Common
{
    public class CarLabelsTests
    {
        [TestCase("common", "Commune")]
        [TestCase("rare", "Rare")]
        public void Rarity_Known_IsFrench(string rarity, string expected)
        {
            Assert.AreEqual(expected, CarLabels.Rarity(rarity));
        }

        [TestCase("damaged", "Cassée")]
        [TestCase("wreck", "Épave")]
        public void State_Known_IsFrench(string state, string expected)
        {
            Assert.AreEqual(expected, CarLabels.State(state));
        }

        [TestCase("inconnu")]
        [TestCase("")]
        [TestCase(null)]
        public void Unknown_FallsBackToMissing(string value)
        {
            Assert.AreEqual(InventoryCatalog.Missing, CarLabels.Rarity(value));
            Assert.AreEqual(InventoryCatalog.Missing, CarLabels.State(value));
        }
    }
}
