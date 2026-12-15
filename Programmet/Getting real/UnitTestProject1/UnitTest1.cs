using Getting_real.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UniTestProject1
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
    [TestClass]
    public class RepairCaseTests
    {
        [TestMethod]
        public void Constructor_SetsPropertiesAndStatus()
        {
            var date = new DateTime(2026, 12, 15);

            var rc = new RepairCase("Punktering", "Trek FX 3", 123456, "Baghjulet mister luft", date);

            Assert.AreEqual("Punktering", rc.DefectHeader);
            Assert.AreEqual("Trek FX 3", rc.Model);
            Assert.AreEqual(123456, rc.FrameNumber);
            Assert.AreEqual("Baghjulet mister luft", rc.DefectDesc);
            Assert.AreEqual(date, rc.StartDate);
            Assert.AreEqual(StatusEnum.Oprettet, rc.Status);
        }

        [TestMethod]
        public void RepairNumber_IncrementsForEachNewCase()
        {
            var first = new RepairCase("A", "B", 1, "C", DateTime.Now);
            var second = new RepairCase("A", "B", 1, "C", DateTime.Now);

            Assert.AreEqual(first.RepairNumber + 1, second.RepairNumber);
        }
    }
}