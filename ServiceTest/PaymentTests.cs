using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Enums;
using Service.Models;
using System.Xml.Linq;

namespace ServiceTest
{
    [TestClass]
    public class PaymentTests
    {
        [TestMethod]
        public void ProcessPayment_ShouldReturnStatus()
        {
            // Arrange
            var payment = new Payment
            {
                Status = PaymentStatus.Pending
            };

            // Act
            var result = payment.ProcessPayment(PaymentStatus.Paid);  
            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(PaymentStatus.Paid, payment.Status);
        }

    }
}