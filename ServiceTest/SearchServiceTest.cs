using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Models;
using Service.Services;
using System.Collections.Generic;
using System.Linq;

namespace ServiceTest
{
    [TestClass]
    public class SearchServiceTests
    {
        [TestMethod]
        public void SearchOrders_ShouldReturnOrders()
        {
            // Arrange
            var orders = new List<Order>
            {
                new Order("Test Order 1", "Description", new Category(1, "Cat"), 100),
                new Order("Another Test", "Desc", new Category(2, "Cat2"), 200)
            };

            var categories = new List<Category>();

            var service = new SearchService(orders, categories);

            // Act
            var result = service.SearchOrders("Test");

            // Assert
            Assert.IsTrue(result.Count > 0);
        }

        [TestMethod]
        public void SearchCategories_ShouldReturnCategories()
        {
            // Arrange
            var categories = new List<Category>
            {
                new Category(1, "Test Category"),
                new Category(2, "Another Test")
            };

            var service = new SearchService(new List<Order>(), categories);

            // Act
            var result = service.SearchCategories("Test");

            // Assert
            Assert.IsTrue(result.Count > 0);
        }
    }
}