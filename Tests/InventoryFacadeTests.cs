namespace LazySloth.Inventory
{
    using System.Collections.Generic;
    using NUnit.Framework;
    using Logger;
    using Storage;
    using NSubstitute;

    [TestFixture]
    public class InventoryFacadeTests
    {
        private IStorage _storage;
        private ILogger _logger;
        private InventoryService _service;
        private InventoryFacade _facade;

        [SetUp]
        public void SetUp()
        {
            _storage = Substitute.For<IStorage>();
            _logger = Substitute.For<ILogger>();
            _service = new InventoryService(_storage, _logger);
            _facade = new InventoryFacade(_service);
        }

        [Test]
        public void AddItem_DelegatesToService()
        {
            // Arrange
            const string key = "Gold";
            const int amount = 10;
            _storage.TryGetData(key, out InventoryItem _).Returns(false);

            // Act
            _facade.AddItem(key, amount);

            // Assert
            _storage.Received(1).SaveData(key, Arg.Is<InventoryItem>(item => item.Key == key && item.Amount == amount));
        }

        [Test]
        public void TryConsumeItem_DelegatesToService()
        {
            // Arrange
            const string key = "Gold";
            const int amount = 5;
            var item = new InventoryItem(key, 10);
            _storage.TryGetData(key, out InventoryItem _).Returns(x =>
            {
                x[1] = item;
                return true;
            });

            // Act
            var result = _facade.TryConsumeItem(key, amount);

            // Assert
            Assert.IsTrue(result);
            _storage.Received(1).SaveData(key, Arg.Is<InventoryItem>(i => i.Amount == 5));
        }

        [Test]
        public void ConsumeItem_DelegatesToService()
        {
            // Arrange
            const string key = "Gold";
            const int amount = 5;
            var item = new InventoryItem(key, 10);
            _storage.TryGetData(key, out InventoryItem _).Returns(x =>
            {
                x[1] = item;
                return true;
            });

            // Act
            _facade.ConsumeItem(key, amount);

            // Assert
            _storage.Received(1).SaveData(key, Arg.Is<InventoryItem>(i => i.Amount == 5));
        }

        [Test]
        public void TryGetItem_DelegatesToService()
        {
            // Arrange
            const string key = "Gold";
            var item = new InventoryItem(key, 10);
            _storage.TryGetData(key, out InventoryItem _).Returns(x =>
            {
                x[1] = item;
                return true;
            });

            // Act
            var success = _facade.TryGetItem(key, out var result);

            // Assert
            Assert.IsTrue(success);
            Assert.AreEqual(item, result);
        }

        [Test]
        public void GetAmount_DelegatesToService()
        {
            // Arrange
            const string key = "Gold";
            var item = new InventoryItem(key, 10);
            _storage.TryGetData(key, out InventoryItem _).Returns(x =>
            {
                x[1] = item;
                return true;
            });

            // Act
            var amount = _facade.GetAmount(key);

            // Assert
            Assert.AreEqual(10, amount);
        }

        [Test]
        public void TrySpend_DelegatesToService()
        {
            // Arrange
            var costs = new Costs(new List<Cost> { new Cost("Gold", 10) });
            var item = new InventoryItem("Gold", 20);
            _storage.TryGetData("Gold", out InventoryItem _).Returns(x =>
            {
                x[1] = item;
                return true;
            });

            // Act
            var result = _facade.TrySpend(costs);

            // Assert
            Assert.IsTrue(result);
            _storage.Received(1).SaveData("Gold", Arg.Is<InventoryItem>(i => i.Amount == 10));
        }

        [Test]
        public void CanAfford_Costs_DelegatesToService()
        {
            // Arrange
            var costs = new Costs(new List<Cost> { new Cost("Gold", 10) });
            var item = new InventoryItem("Gold", 20);
            _storage.TryGetData("Gold", out InventoryItem _).Returns(x =>
            {
                x[1] = item;
                return true;
            });

            // Act
            var result = _facade.CanAfford(costs);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void CanAfford_Cost_DelegatesToService()
        {
            // Arrange
            var cost = new Cost("Gold", 10);
            var item = new InventoryItem("Gold", 20);
            _storage.TryGetData("Gold", out InventoryItem _).Returns(x =>
            {
                x[1] = item;
                return true;
            });

            // Act
            var result = _facade.CanAfford(cost);

            // Assert
            Assert.IsTrue(result);
        }
    }
}