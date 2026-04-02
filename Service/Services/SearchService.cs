using System.Collections.Generic;
using System.Linq;
using Service.Models;

namespace Service.Services
{
    // Клас для реалізації сервісу пошуку
    public class SearchService : ISearchService
    {
        private List<Order> allOrders;  // Список всіх замовлень
        private List<Category> allCategories;  // Список всіх категорій

        // Конструктор для ініціалізації списків
        public SearchService(List<Order> orders, List<Category> categories)
        {
            allOrders = orders;
            allCategories = categories;
        }

        // Пошук замовлень за ключовим словом
        public List<Order> SearchOrders(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
                return new List<Order>(); // Якщо ключове слово порожнє, повертаємо порожній список

            // Використовую LINQ для пошуку замовлень по ключовому слову в назві та описі
            var results = allOrders
                .Where(o => o.Title.Contains(keyword, System.StringComparison.OrdinalIgnoreCase) ||
                            o.Description.Contains(keyword, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            return results;
        }

        // Пошук категорій за ключовим словом
        public List<Category> SearchCategories(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
                return new List<Category>(); // Якщо ключове слово порожнє, повертаємо порожній список

            // Використовую LINQ для пошуку категорій по ключовому слову в назві
            var results = allCategories
                .Where(c => c.Name.Contains(keyword, System.StringComparison.OrdinalIgnoreCase))
                .ToList();

            return results;
        }
    }
}