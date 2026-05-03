using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Models;
using System.Collections.Generic;

namespace ServiceTest
{
    [TestClass]
    public class AdminTests
    {
        [TestMethod]
        public void DeleteAnyOrder_ShouldReturnTrue()
        {
            // Arrange
            var admin = new Admin("AdminTest1");
            var category = new Category(1, "Test Category");
            var order = new Order("Test", "Test", category, 100.00m);
            var orders = new List<Order> { order };

            // Act
            var result = admin.DeleteAnyOrder(order, orders);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void AddCategory_ShouldReturnTrue()
        {
            // Arrange
            var admin = new Admin("AdminTest1");
            var category = new Category(1, "Test Category");

            // Act
            var result = admin.AddCategory(category);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void EditCategory_ShouldReturnTrue()
        {
            // Arrange
            var admin = new Admin("AdminTest1");
            var category = new Category(1, "Test Category");
            admin.AddCategory(category);
            var updatedCategory = new Category(1, "Updated Category");

            // Act
            var result = admin.EditCategory(updatedCategory);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void DeleteCategory_ShouldReturnTrue()
        {
            // Arrange
            var admin = new Admin("AdminTest1");
            var category = new Category(1, "Test Category");
            admin.AddCategory(category);

            // Act
            var result = admin.DeleteCategory(category);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void BlockUser_ShouldReturnTrue()
        {
            // Arrange
            var admin = new Admin("AdminTest1");
            var user = new ClientUser("UserTest1");

            // Act
            var result = admin.BlockUser(user);

            // Assert
            Assert.IsTrue(result);
            Assert.IsTrue(user.IsBlocked);
        }
    }
}