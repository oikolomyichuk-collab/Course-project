using Service.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;
using System.Text.Json.Serialization;
namespace Service.Services
{
    // Клас для керування основними сутностями платформи
    public class PlatformManager
    {
        private Dictionary<int, Category> categoryLookup = new();

        // Список користувачів системи
        public List<ClientUser> Users { get; set; } = new List<ClientUser>();

        // Список замовлень системи
        public List<Order> Orders { get; set; } = new List<Order>();

        // Список категорій системи
        public List<Category> Categories { get; set; } = new List<Category>();

        public PlatformManager()
        {
            LoadUsers();
            LoadOrders();
            LoadCategories();
        }

        public void SaveUsers()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Users, options);
            File.WriteAllText("users.json", json);
        }

        public void LoadUsers()
        {
            if (File.Exists("users.json"))
            {
                string json = File.ReadAllText("users.json");
                Users = JsonSerializer.Deserialize<List<ClientUser>>(json) ?? new List<ClientUser>();
            }
        }

        public bool AddUser(ClientUser user)
        {
            if (user == null)
                return false;

            if (Users.Any(u => u.Id == user.Id))
                return false;

            if (Users.Any(u => u.Login.Trim().ToLower() == user.Login.Trim().ToLower()))
                return false;

            if (string.IsNullOrWhiteSpace(user.Name) ||
                string.IsNullOrWhiteSpace(user.Login) ||
                string.IsNullOrWhiteSpace(user.Password))
                return false;

            Users.Add(user);
            SaveUsers();
            return true;
        }

        public bool BlockUser(string login)
        {
            var user = Users.FirstOrDefault(u => u.Login == login);

            if (user == null)
                return false;

            if (user.IsBlocked)
                return false;

            user.IsBlocked = true;
            SaveUsers();
            return true;
        }

        public bool UnblockUser(string login)
        {
            var user = Users.FirstOrDefault(u => u.Login == login);

            if (user == null)
                return false;

            if (!user.IsBlocked)
                return false;

            user.IsBlocked = false;
            SaveUsers();
            return true;
        }

        public bool RegisterUser(string name, string login, string password)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
                return false;

            if (Users.Any(u => u.Login.Trim().ToLower() == login.Trim().ToLower()))
                return false;

            Users.Add(new ClientUser(name)
            {
                Login = login,
                Password = password
            });

            SaveUsers();
            return true;
        }

        public void SaveOrders()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles
            };

            string json = JsonSerializer.Serialize(Orders, options);
            File.WriteAllText("orders.json", json);
        }

        public void LoadOrders()
        {
            if (File.Exists("orders.json"))
            {
                string json = File.ReadAllText("orders.json");
                Orders = JsonSerializer.Deserialize<List<Order>>(json) ?? new List<Order>();
            }
        }

        public bool AddOrder(Order order)
        {
            if (order == null)
                return false;

            if (string.IsNullOrWhiteSpace(order.Title) ||
                string.IsNullOrWhiteSpace(order.Description))
                return false;

            if (Orders.Any(o => o.Id == order.Id))
                return false;

            Orders.Add(order);
            SaveOrders();
            return true;
        }

        public bool RemoveOrder(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return false;

            var order = Orders.FirstOrDefault(o =>
                o.Title.Trim().ToLower() == title.Trim().ToLower());

            if (order == null)
                return false;

            Orders.Remove(order);
            SaveOrders();
            return true;
        }

        public bool RemoveOrder(Order order)
        {
            if (order == null)
                return false;

            if (!Orders.Contains(order))
                return false;

            Orders.Remove(order);
            SaveOrders();
            return true;
        }

        public void SaveCategories()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(Categories, options);
            File.WriteAllText("categories.json", json);
        }

        public void LoadCategories()
        {
            if (File.Exists("categories.json"))
            {
                string json = File.ReadAllText("categories.json");
                Categories = JsonSerializer.Deserialize<List<Category>>(json) ?? new List<Category>();
            }
        }

        public bool AddCategory(Category category)
        {
            if (category == null)
                return false;

            if (string.IsNullOrWhiteSpace(category.Name))
                return false;

            if (Categories.Any(c => c.Id == category.Id))
                return false;

            if (Categories.Any(c =>
                c.Name.Trim().ToLower() == category.Name.Trim().ToLower()))
                return false;

            Categories.Add(category);
            SaveCategories();
            return true;
        }

        public bool DeleteCategory(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var category = Categories.FirstOrDefault(c =>
                c.Name.Trim().ToLower() == name.Trim().ToLower());

            if (category == null)
                return false;

            Categories.Remove(category);
            SaveCategories();
            return true;
        }
    }
}