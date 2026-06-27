using Service.Models;
using System.Collections.Generic;
using System.Linq;

namespace Service.Models
{
    public class Admin : User
    {
        private List<Category> categories = new();

        public Admin(string name) : base(name) { }

        public bool DeleteAnyOrder(Order order, List<Order> orders)
        {
            if (order == null || orders == null)
                return false;

            return orders.Remove(order);
        }

        public bool AddCategory(Category category)
        {
            if (category == null || string.IsNullOrWhiteSpace(category.Name))
                return false;

            if (categories.Any(c => c.Id == category.Id))
                return false;

            categories.Add(category);
            return true;
        }

        public bool EditCategory(Category updatedCategory)
        {
            if (updatedCategory == null)
                return false;

            var existing = categories.FirstOrDefault(c => c.Id == updatedCategory.Id);

            if (existing == null)
                return false;

            existing.Name = updatedCategory.Name;
            return true;
        }

        public bool DeleteCategory(Category category)
        {
            if (category == null)
                return false;

            return categories.Remove(category);
        }

        public bool BlockUser(User user)
        {
            if (user == null || user.IsBlocked)
                return false;

            user.IsBlocked = true;
            return true;
        }
    }
}

// Тимчасовий коментар для перевірки команди git stash
// 27.06.2026 22:00