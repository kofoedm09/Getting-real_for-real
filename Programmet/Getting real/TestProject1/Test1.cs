using Getting_real.Models;
using Getting_real;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Unitest_Getting_Real
{
    [TestClass]
    public class CustomerTests
    {
        [TestMethod]
        public void CreateCustomer_SetsAllPropertiesCorrectly()
        {
            // Arrange & Act (opretter en kunde med kendte værdier)
            Customer customer = new Customer("Kristina", "Swagger", 60679090, "kjeldsen@gmail.com", 1);

            // Assert (tjekker at kunden har fået alle de rigtige oplysninger)
            Assert.AreEqual("Kristina", customer.Name);
            Assert.AreEqual("Swagger", customer.LastName);
            Assert.AreEqual("Kristina Swagger", customer.FullName);
            Assert.AreEqual(60679090, customer.Number);
            Assert.AreEqual("kjeldsen@gmail.com", customer.Email);
            Assert.AreEqual(1, customer.CustomerID);
        }
    }
}