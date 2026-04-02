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

        // Опис категорії
        public string Description { get; set; }

        public List<Order> Orders { get; set; } = new List<Order>();

        public Category( int id, string name, string description)
        {
            if (id == 0)
            {
                Id = _nextId++; 
            }
            else
            {
                Id = id;
            }
            Name = name;
            Description = description;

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
            return $" Категорія: {Name} , Опис: {Description}, Кількість оголошень {Orders.Count}";
        }


    }
}