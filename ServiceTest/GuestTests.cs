using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service.Models;
using System.Xml.Linq;

namespace ServiceTest
{
    [TestClass]
    public class GuestTests
    {
        [TestMethod]
        public void ViewServices_ShouldReturnServices()
        {
            // Arrange
            var user = new Guest();

            // Act
            var result = user.ViewServices();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void SearchServices_ShouldReturnServices()
        {
            // Arrange
            var user = new Guest();
            var keyword = "Test";
                
            // Act
            var result = user.SearchServices(keyword);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Register_ShouldReturnClientUser()
        {
            // Arrange
            var user = new Guest();

            // Act
            var result = user.Register("name", "login", "password");

            // Assert
            Assert.IsNotNull(result);
        }



    }
}