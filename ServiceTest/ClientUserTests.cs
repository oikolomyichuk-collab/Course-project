using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Enums;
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
            var category = new Category(1, "Test Category");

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
            var category = new Category(1, "Test Category");
            var order = user.CreateOrder("Test Order", "Test Description", category, 100.00m);

            // Act
            var result = user.CancelOrder(order);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(OrderStatus.Cancelled, order.Status);
        }

        [TestMethod]
        public void DeleteOrder_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest1");
            var category = new Category(1, "Test Category");
            var order = user.CreateOrder("Test Order", "Test Description", category, 100.00m);

            // Act
            var result = user.DeleteOrder(order);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void PayOrder_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest2")
            {
                Balance = 200.00m
            };
            var category = new Category(1, "Test Category");
            var order = new Order("Test", "Test", category, 100.00m);

            // Act
            var result = user.PayOrder(order);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(PaymentStatus.Paid, order.PaymentStatus);
        }

        [TestMethod]
        public void AcceptOrder_ShouldReturnTrue()
        {
            // Arrange
            var creator = new ClientUser("Creator");
            var executor = new ClientUser("Executor");
            var category = new Category(1, "Test Category");
            var order = creator.CreateOrder("Test", "Test", category, 100.00m);

            // Act
            var result = executor.AcceptOrder(order);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(OrderStatus.InProgress, order.Status);
        }

        [TestMethod]
        public void ReceivePayment_ShouldReturnTrue()
        {
            // Arrange
            var user = new ClientUser("UserTest2");
            var pay = new Payment
            {
                Method = PaymentMethod.Card,
                Status = PaymentStatus.Pending
            };

            // Act
            var result = user.ReceivePayment(pay);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(PaymentStatus.Paid, pay.Status);
        }
    }
}