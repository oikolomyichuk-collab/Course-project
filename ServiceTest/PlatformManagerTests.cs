using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Enums;
using Service.Models;
using Service.Services;
using System.Xml.Linq;

namespace ServiceTest
{
    [TestClass]
    public class PlatformManagerTests
    {
        [TestMethod]
        public void AddUser_ShouldReturnTrue()
        {
            // Arrange
            var platformManager = new PlatformManager();
            var user = new ClientUser("UserTest1")
            {
                Login = "user_test1",
                Password = "Password123"
            };

            // Act
            var result = platformManager.AddUser(user);

            // Assert
            Assert.IsTrue(result);

            // Verify that the user was added to the list
            var addedUser = platformManager.Users.FirstOrDefault(u => u.Name == user.Name);
            Assert.IsNotNull(addedUser);
        }

        [TestMethod]
        public void AddOrder_ShouldReturnTrue()
        {
            // Arrange
            var manager = new PlatformManager();
            var category = new Category(1, "Test Category", "Test description");
            var order = new Order("Test", "Test", category, 100.00m);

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
            var category = new Category(1, "Test Category", "Test description");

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
            var category = new Category(1, "Test Category", "Test description");
            var order = new Order("Test", "Test", category, 100.00m);

            manager.AddOrder(order);

            // Act
            var result = manager.RemoveOrder(order);

            // Assert
            Assert.IsTrue(result);
        }

    }
}