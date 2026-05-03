using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Enums;
using Service.Models;

namespace ServiceTest
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void ChangeStatus_ShouldReturnTrue()
        {
            // Arrange
            var order = new Order("Test Order", "Test Description", new Category(1, "Category"), 100.00m);

            // Act
            var result = order.ChangeStatus(OrderStatus.InProgress);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(OrderStatus.InProgress, order.Status);
        }
    }
}