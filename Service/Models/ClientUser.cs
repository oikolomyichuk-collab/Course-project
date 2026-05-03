using Service.Enums;
using System.Collections.Generic;

namespace Service.Models
{
    public class ClientUser : User
    {
        // Рейтинг користувача
        public double Rating { get; set; }

        // Баланс користувача
        public decimal Balance { get; set; }

        // Список замовлень користувача
        public List<Order> Orders { get; set; } = new List<Order>();

        public ClientUser(string name) : base(name) { }

        // Створення нової послуги
        public Order CreateOrder(string title, string description, Category category, decimal price)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) ||
                category == null ||
                price <= 0)
                return null;

            var order = new Order(title, description, category, price)
            {
                Status = OrderStatus.New,
                Creator = this
            };

            Orders.Add(order);
            return order;
        }

        // Скасування послуги
        public bool CancelOrder(Order order)
        {
            if (order == null || order.Creator != this)
                return false;

            if (order.Status == OrderStatus.Completed)
                return false;

            order.Status = OrderStatus.Cancelled;
            return true;
        }

        // Видалення власної послуги
        public bool DeleteOrder(Order order)
        {
            if (order == null || order.Creator != this)
                return false;

            return Orders.Remove(order);
        }

        // Оплата послуги
        public bool PayOrder(Order order)
        {
            if (order == null)
                return false;

            if (order.PaymentStatus != PaymentStatus.Pending)
                return false;

            if (Balance < order.Price)
                return false;

            Balance -= order.Price;
            order.PaymentStatus = PaymentStatus.Paid;

            return true;
        }

        // Прийняття послуги
        public bool AcceptOrder(Order order)
        {
            if (order == null)
                return false;

            if (order.Status != OrderStatus.New)
                return false;

            if (order.Creator == this)
                return false;

            order.Client = this;
            order.Status = OrderStatus.InProgress;

            return true;
        }

        // Отримання оплати (упрощённая версия)
        public bool ReceivePayment(Payment payment)
        {
            if (payment == null)
                return false;

            if (payment.Method == PaymentMethod.Cash)
            {
                payment.Status = PaymentStatus.Paid_Cash;
                return true;
            }

            if (payment.Method == PaymentMethod.Card)
            {
                payment.Status = PaymentStatus.Paid;
                return true;
            }

            return false;
        }
    }
}