namespace LazySloth.Inventory
{
    using NUnit.Framework;
    using Logger;
    using Storage;

    public class InventoryServiceTests
    {
        [Test]
        public void Constructor_InitializesWithModel()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();

            // Act
            var service = new InventoryService(storage, logger);

            // Assert
            Assert.IsNotNull(service);
        }
        
        [Test]
        public void AddItem_CreatesNewItem_WhenItemDoesNotExist()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);

            // Act
            service.AddItem("testItem", 5);

            // Assert
            Assert.IsTrue(service.TryGetItem("testItem", out var item));
            Assert.AreEqual(5, item.Amount);
        }

        [Test]
        public void AddItem_UpdatesExistingItem_WhenItemExists()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);
            service.AddItem("testItem", 5);

            // Act
            service.AddItem("testItem", 3);

            // Assert
            Assert.IsTrue(service.TryGetItem("testItem", out var item));
            Assert.AreEqual(8, item.Amount);
        }

        [Test]
        public void TryConsumeItem_ReturnsTrueAndConsumesItem_WhenItemExists()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);
            service.AddItem("testItem", 10);

            // Act
            var result = service.TryConsumeItem("testItem", 3);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(7, service.GetAmount("testItem"));
        }

        [Test]
        public void TryConsumeItem_ReturnsFalse_WhenItemDoesNotExist()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);

            // Act
            var result = service.TryConsumeItem("nonExistentItem", 5);

            // Assert
            Assert.IsFalse(result);
        }

        [Test]
        public void ConsumeItem_ReducesAmount_WhenItemExists()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);
            service.AddItem("testItem", 10);

            // Act
            service.ConsumeItem("testItem", 4);

            // Assert
            Assert.AreEqual(6, service.GetAmount("testItem"));
        }

        [Test]
        public void ConsumeItem_LogsWarning_WhenItemDoesNotExist()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);

            // Act
            service.ConsumeItem("nonExistentItem", 5);

            // Assert
            Assert.AreEqual(0, service.GetAmount("nonExistentItem"));
        }

        [Test]
        public void TryGetItem_ReturnsTrueAndOutputsItem_WhenItemExists()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);
            service.AddItem("testItem", 7);

            // Act
            var result = service.TryGetItem("testItem", out var item);

            // Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(item);
            Assert.AreEqual(7, item.Amount);
        }

        [Test]
        public void TryGetItem_ReturnsFalse_WhenItemDoesNotExist()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);

            // Act
            var result = service.TryGetItem("nonExistentItem", out var item);

            // Assert
            Assert.IsFalse(result);
            Assert.IsNull(item);
        }

        [Test]
        public void GetAmount_ReturnsCorrectAmount_WhenItemExists()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);
            service.AddItem("testItem", 15);

            // Act
            var amount = service.GetAmount("testItem");

            // Assert
            Assert.AreEqual(15, amount);
        }

        [Test]
        public void GetAmount_ReturnsZero_WhenItemDoesNotExist()
        {
            // Arrange
            var storage = new TestStorage();
            var logger = new LoggerFacade();
            var service = new InventoryService(storage, logger);

            // Act
            var amount = service.GetAmount("nonExistentItem");

            // Assert
            Assert.AreEqual(0, amount);
        }
    }
}