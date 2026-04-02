using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Enums;
using Service.Models;
using System.Xml.Linq;

namespace ServiceTest
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void ChangeStatus_ShouldReturnTrue()
        {
            // Arrange
            var order = new Order("Test Order", "Test Description", new Category(1, "Category", "Description"), 100.00m);
            order.Status = OrderStatus.New;

            // Act
            var result = order.ChangeStatus(OrderStatus.InProgress);

            // Assert
            Assert.IsTrue(result, "Status should be changed successfully.");
        }
    }
}