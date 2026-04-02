using Service.Enums;
using System.Xml.Linq;

namespace Service.Models
{
    public class Order
    {
        // Унікальний ідентифікатор послуги
        public int Id { get; set; }

        private static int _nextId = 1;

        // Назва послуги
        public string Title { get; set; }

        // Опис послуги
        public string Description { get; set; }

        // Категорія послуги
        public Category Category { get; set; }

        // Користувач, який виклав послугу
        public ClientUser Creator { get; set; }

        // Користувач, який замовив послугу
        public ClientUser Client { get; set; }

        // Поточний статус послуги
        public OrderStatus Status { get; set; }

        // Вартість послуги
        public decimal Price { get; set; }

        // Поточний статус оплати
        public PaymentStatus PaymentStatus { get; set; }

        //Конструктор з параметрами
        public Order(string title, string description, Category category, decimal price)
        {
            Id = _nextId++;
            Title = title;
            Description = description;
            Category = category;
            Price = price;
            Status = OrderStatus.New;
            PaymentStatus = PaymentStatus.Pending;
        }

        // Зміна статусу послуги
        public bool ChangeStatus(OrderStatus newStatus)
        {
            if (this.Status == OrderStatus.New && newStatus == OrderStatus.InProgress)
            {
                this.Status = OrderStatus.InProgress;
                return true;
            }

            if (this.Status == OrderStatus.InProgress && newStatus == OrderStatus.Completed)
            {
                this.Status = OrderStatus.Completed;
                return true;
            }

            if (this.Status == OrderStatus.InProgress && newStatus == OrderStatus.Cancelled)
            {
                this.Status = OrderStatus.Cancelled;
                return true;
            }

            if (this.Status == OrderStatus.Completed || this.Status == OrderStatus.Cancelled)
            {
                return false;
            }

            return false;
        }
    }
}