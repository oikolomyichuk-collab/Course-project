using System.Collections.Generic;
using System.Linq;
using Service.Models;

namespace Service.Services
{
    // Клас для керування основними сутностями платформи
    public class PlatformManager
    {
        // Список користувачів системи
        public List<User> Users { get; set; } = new List<User>();

        // Список замовлень системи
        public List<Order> Orders { get; set; } = new List<Order>();

        // Список категорій системи
        public List<Category> Categories { get; set; } = new List<Category>();

        // Додавання користувача
        public bool AddUser(User user)
        {
            if (user == null)
                return false;

            if (Users.Any(u => u.Id == user.Id))
                return false;

            if (Users.Any(u => u.Login == user.Login))
                return false; 

            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Login) || string.IsNullOrWhiteSpace(user.Password))
                return false;

            Users.Add(user);
            return true;
        }

        // Додавання замовлення
        public bool AddOrder(Order order)
        {
            if (order == null)
                return false;

            if (string.IsNullOrWhiteSpace(order.Title))
                return false;

            if (string.IsNullOrWhiteSpace(order.Description))
                return false;

            if (Orders.Any(o => o.Id == order.Id))
                return false;

            Orders.Add(order);
            return true;
        }

        // Додавання категорії
        public bool AddCategory(Category category)
        {
            if (category == null)
                return false;

            if (string.IsNullOrWhiteSpace(category.Name))
                return false;

            if (Categories.Any(c => c.Id == category.Id))
                return false;

            Categories.Add(category);
            return true;
        }

        // Видалення послуги
        public bool RemoveOrder(Order order)
        {
            if (order == null)
                return false;

            return Orders.Remove(order);
        }
    }
}