using System.ComponentModel;

namespace Service.Models
{
    public class Category
    {
        // Унікальний ідентифікатор категорії
        public int Id { get; set; }

        private static int _nextId = 1;

        // Назва категорії
        public string Name { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();

        public Category(string name)
        {
            Id = _nextId++;
            Name = name;
        }

        public Category(int id, string name)
        {
            Id = id;
            Name = name;

            if (id >= _nextId)
                _nextId = id + 1;
        }

        public Category()
        {
        }

        public void AddOrder(Order order)
        {
            if (order != null && !Orders.Any(o => o.Id == order.Id))
            {
                Orders.Add(order);
            }
        }

        public string GetCategoryInfo()
        {
            return $" Категорія: {Name}, Кількість оголошень {Orders.Count}";
        }


    }
}