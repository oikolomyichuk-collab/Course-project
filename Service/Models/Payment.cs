using Service.Enums;
using System.Xml.Linq;

namespace Service.Models
{
    public class Payment
    {
        // Унікальний ідентифікатор оплати
        public int Id { get; set; }

        // Послуга, до якого належить оплата
        public Order Order { get; set; }

        // Сума оплати
        public decimal Amount { get; set; }

        // Метод оплати
        public PaymentMethod Method { get; set; }

        // Статус оплати
        public PaymentStatus Status { get; set; }

        private static int _nextId = 1;

        public Payment()
        {
            Id = _nextId++;
        }

        // Виконання оплати
        public bool ProcessPayment(PaymentStatus newStatuspay)
        {
            if (this.Status == PaymentStatus.Pending && newStatuspay == PaymentStatus.Paid)
            {
                this.Status = PaymentStatus.Paid;
                return true;
            }

            if (this.Status == PaymentStatus.Pending && newStatuspay == PaymentStatus.Paid_Cash)
            {
                this.Status = PaymentStatus.Paid_Cash;
                return true;
            }

            if (this.Status == PaymentStatus.Pending && newStatuspay == PaymentStatus.Failed)
            {
                this.Status = PaymentStatus.Failed;
                return true;
            }

            if (this.Status == PaymentStatus.Pending && newStatuspay == PaymentStatus.Cancelled)
            {
                this.Status = PaymentStatus.Cancelled;
                return true;
            }

            if (this.Status == PaymentStatus.Failed || this.Status == PaymentStatus.Cancelled || this.Status == PaymentStatus.Paid || this.Status == PaymentStatus.Paid_Cash)
            {
                return false;
            }

            return false;
        }
    }
}