namespace LazySloth.Inventory
{
    using NUnit.Framework;

    [TestFixture]
    public class InventoryItemTests
    {
        private const string TestKey = "test_item";
        private const int InitialAmount = 10;

        [Test]
        public void Constructor_SetsKeyAndAmount()
        {
            var item = new InventoryItem(TestKey, InitialAmount);

            Assert.AreEqual(TestKey, item.Key);
            Assert.AreEqual(InitialAmount, item.Amount);
        }

        [Test]
        public void Add_IncreasesAmount()
        {
            var item = new InventoryItem(TestKey, InitialAmount);
            const int addAmount = 5;

            item.Add(addAmount);

            Assert.AreEqual(InitialAmount + addAmount, item.Amount);
        }

        [Test]
        public void Subtract_DecreasesAmount()
        {
            var item = new InventoryItem(TestKey, InitialAmount);
            const int subtractAmount = 5;

            item.Subtract(subtractAmount);

            Assert.AreEqual(InitialAmount - subtractAmount, item.Amount);
        }

        [Test]
        public void Subtract_DoesNotGoBelowZero()
        {
            var item = new InventoryItem(TestKey, InitialAmount);
            const int subtractAmount = InitialAmount + 5;

            item.Subtract(subtractAmount);

            Assert.AreEqual(0, item.Amount);
        }
    }
}