using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Models;
using Service.Services;
using System;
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
            // Генеруємо випадковий логін, щоб тест ніколи не дублювався в файлі
            string uniqueLogin = "user_" + Guid.NewGuid().ToString().Substring(0, 8);

            var user = new ClientUser("UserTest1")
            {
                Id = new Random().Next(1000, 99999),
                Login = uniqueLogin,
                Password = "Password123"
            };

            // Act
            var result = manager.AddUser(user);

            // Assert
            Assert.IsTrue(result);
            Assert.IsNotNull(manager.Users.FirstOrDefault(u => u.Login == uniqueLogin));
        }

        [TestMethod]
        public void AddOrder_ShouldReturnTrue()
        {
            // Arrange
            var manager = new PlatformManager();
            int uniqueId = new Random().Next(1000, 99999);
            var category = new Category(uniqueId, "Test Category");
            var order = new Order("Order_" + uniqueId, "Test", category, 100.00m)
            {
                Id = uniqueId
            };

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
            int uniqueId = new Random().Next(1000, 99999);
            var category = new Category(uniqueId, "Category_" + uniqueId);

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
            int uniqueId = new Random().Next(1000, 99999);
            var category = new Category(uniqueId, "Test Category");
            var order = new Order("OrderToRemove_" + uniqueId, "Test", category, 100.00m)
            {
                Id = uniqueId
            };

            manager.AddOrder(order);

            // Act
            var result = manager.RemoveOrder(order);

            // Assert
            Assert.IsTrue(result);
        }
    }
}