using Service.Enums;
using System.Collections.Generic;
using System.ComponentModel;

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

        // Створення нової послуги
        public Order CreateOrder(string title, string description, Category category, decimal price)
        {
            var new_order = new Order(title, description, category, price)
            {

                Status = OrderStatus.New,
                Creator = this

            };

            Orders.Add(new_order);
            return new_order;

        }

        public ClientUser(string name) : base(name) { }

        // Скасування послуги
        public bool  CancelOrder(Order order)
        {
            if (order.Creator == this)
            {
                order.Status = OrderStatus.Cancelled;
                return true;
            }

            return false;
        }

        // Видалення власної послуги
        public bool DeleteOrder(Order order)
        {
            if (order.Creator == this)
            {
                Orders.Remove(order);
                return true;
            }

            return false;
        }

        // Оплата послуги
        public bool PayOrder(Order order)
        {
            if (order.PaymentStatus == PaymentStatus.Pending)
            {
                order.PaymentStatus = PaymentStatus.Paid;
                this.Balance -= order.Price;
                return true;
            }
            return false;
        }

        // Прийняття послуги
        public bool AcceptOrder(Order order)
        {
            if (order.Status == OrderStatus.New && order.Creator != this)
            {
                order.Client = this;
                order.Status = OrderStatus.InProgress;
                return true;

            }
            return false;
        }

        // Отримання оплати за виконану послуги
        public bool ReceivePayment(Payment payment)
        {
            if (payment.Method == PaymentMethod.Cash)
            {
                payment.Status = PaymentStatus.Paid_Cash;
                return true;
            }

            else if (payment.Method == PaymentMethod.Card) 
            {
                payment.Status = PaymentStatus.Paid;
                return true;
            }
            return false;
        }
    }
}