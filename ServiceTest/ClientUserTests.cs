using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Models;

namespace ServiceTest
{
    [TestClass]
    public class ClientUserTests
    {
        [TestMethod]
        public void CreateOrder_ShouldReturnOrder()
        {
            // Arrange
            var user = new ClientUser("UserTest2");
            var category = new Category(1, "Test Category", "Test description");

            // Act
            var result = user.CreateOrder("Test", "Test", category, 100.00m);

            // Assert
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void CancelOrder_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest1");
            var category = new Category(1, "Test Category", "Test Description");
            var order = user.CreateOrder("Test Order", "Test Description", category, 100.00m);

            // Act
            var result = user.CancelOrder(order);

            // Assert
            Assert.IsTrue(result, "Order should be cancelled successfully.");
        }

        [TestMethod]
        public void DeleteOrder_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest1");
            var category = new Category(1, "Test Category", "Test Description");
            var order = user.CreateOrder("Test Order", "Test Description", category, 100.00m);

            // Act
            var result = user.DeleteOrder(order);

            // Assert
            Assert.IsTrue(result, "Order should be deleted successfully.");
        }

        [TestMethod]
        public void PayOrder_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest2");
            var category = new Category(1, "Test Category", "Test description");
            var order = new Order("Test", "Test", category, 100.00m);

            // Act
            var result = user.PayOrder(order);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void AcceptOrder_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest2");
            var category = new Category(1, "Test Category", "Test description");
            var order = new Order("Test", "Test", category, 100.00m);

            // Act
            var result = user.AcceptOrder(order);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ReceivePayment_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest2");
            var pay = new Payment();

            // Act
            var result = user.ReceivePayment(pay);

            // Assert
            Assert.IsTrue(result);
        }

    }
}