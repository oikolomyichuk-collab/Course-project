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
        public void SearchOrders_ShouldReturnOrders_WhenKeywordMatches()
        {
            // Arrange
            var orders = new List<Order>
            {
                new Order("Test Order 1", "Description 1", new Category(1, "Category 1", "Description 1"), 100.00m),
                new Order("Another Test Order", "Description 2", new Category(2, "Category 2", "Description 2"), 200.00m),
            };
            var categories = new List<Category>
            {
                new Category(1, "Category 1", "Description 1"),
                new Category(2, "Category 2", "Description 2")
            };

            var service = new SearchService(orders, categories);  // Инициализируем SearchService с заказами и категориями
            var keyword = "Test";

            // Act
            var result = service.SearchOrders(keyword);

            // Assert
            Assert.IsTrue(result.Count > 0, "Search results should not be empty.");
            Assert.IsTrue(result.All(o => o.Title.Contains(keyword)), "All order titles should contain the keyword.");
        }

        [TestMethod]
        public void SearchCategories_ShouldReturnCategories_WhenKeywordMatches()
        {
            // Arrange
            var orders = new List<Order>();  // Пустой список заказов
            var categories = new List<Category>
            {
                new Category(1, "Test Category 1", "Description 1"),
                new Category(2, "Another Test Category", "Description 2"),
            };

            var service = new SearchService(orders, categories);  // Инициализируем SearchService с заказами и категориями
            var keyword = "Test";

            // Act
            var result = service.SearchCategories(keyword);

            // Assert
            Assert.IsTrue(result.Count > 0, "Search results should not be empty.");
            Assert.IsTrue(result.All(c => c.Name.Contains(keyword)), "All category names should contain the keyword.");
        }
    }
}