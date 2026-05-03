using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Models;
using Service.Services;
using System.Linq;

namespace ServiceTest
{
    [TestClass]
    public class PlatformManagerTests
    {
        [TestMethod]
        public void AddUser_ShouldReturnTrue()
        {
            // Arrange
            var manager = new PlatformManager();
            var user = new ClientUser("UserTest1")
            {
                Login = "unique_login",
                Password = "Password123"
            };

            // Act
            var result = manager.AddUser(user);

            // Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(manager.Users.FirstOrDefault(u => u.Login == "unique_login"));
        }

        [TestMethod]
        public void AddOrder_ShouldReturnTrue()
        {
            // Arrange
            var manager = new PlatformManager();
            var category = new Category(1, "Test Category");
            var order = new Order("Unique Order", "Test", category, 100.00m);

            // Act
            var result = manager.AddOrder(order);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void AddCategory_ShouldReturnTrue()
        {
            // Arrange
            var manager = new PlatformManager();
            var category = new Category(999, "Unique Category");

            // Act
            var result = manager.AddCategory(category);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void RemoveOrder_ShouldReturnTrue()
        {
            // Arrange
            var manager = new PlatformManager();
            var category = new Category(1, "Test Category");
            var order = new Order("OrderToRemove", "Test", category, 100.00m);

            manager.AddOrder(order);

            // Act
            var result = manager.RemoveOrder(order);

            // Assert
            Assert.IsTrue(result);
        }
    }
}