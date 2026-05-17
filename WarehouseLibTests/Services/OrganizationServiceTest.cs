using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WarehouseLib.Data;
using WarehouseLib.Models;
using WarehouseLib.Services;

namespace WarehouseTests.Services
{
    [TestClass]
    public class OrganizationServiceTests : IDisposable
    {
        private readonly OrganizationService _service;
        private readonly DataContext _context;
        private bool _disposed = false;

        public OrganizationServiceTests()
        {
            _context = DataContext.Instance;
            _context.Clear();
            _context.InitializeTestData();
            _service = new OrganizationService();
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (!_disposed)
            {
                _context.Clear();
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Cleanup();
            GC.SuppressFinalize(this);
        }

        [TestMethod]
        public void GetAll_ShouldReturnAllOrganizations()
        {
            var result = _service.GetAll();

            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        public void GetById_WithValidId_ShouldReturnOrganization()
        {
            var result = _service.GetById(1);

            Assert.IsNotNull(result);
            Assert.AreEqual("ООО 'Улитка'", result.OrgName);
        }

        [TestMethod]
        public void GetById_WithInvalidId_ShouldReturnNull()
        {
            var result = _service.GetById(999);

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Add_WithValidData_ShouldAddOrganization()
        {
            var newOrg = new Organization { OrgName = "Новая организация" };
            int initialCount = _service.GetAll().Count;

            var result = _service.Add(newOrg);

            Assert.IsNotNull(result);
            Assert.AreEqual("Новая организация", result.OrgName);
            Assert.AreEqual(initialCount + 1, _service.GetAll().Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Add_WithEmptyName_ShouldThrowException()
        {
            var newOrg = new Organization { OrgName = "" };

            _service.Add(newOrg);
        }

        [TestMethod]
        public void Update_WithValidData_ShouldUpdateOrganization()
        {
            var org = _service.GetById(1);
            org.OrgName = "Обновленное название";

            var result = _service.Update(org);

            Assert.AreEqual("Обновленное название", result.OrgName);
            Assert.AreEqual("Обновленное название", _service.GetById(1).OrgName);
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void Update_WithInvalidId_ShouldThrowException()
        {
            var org = new Organization { Id = 999, OrgName = "Тест" };

            _service.Update(org);
        }

        [TestMethod]
        public void Delete_WithValidId_ShouldDeleteOrganization()
        {
            var newOrg = new Organization { OrgName = "Временная организация" };
            var addedOrg = _service.Add(newOrg);
            int addedId = addedOrg.Id;
            int initialCount = _service.GetAll().Count;

            var result = _service.Delete(addedId);

            Assert.IsTrue(result);
            int newCount = _service.GetAll().Count;
            Assert.AreEqual(initialCount - 1, newCount);
        }

        [TestMethod]
        public void Delete_WithInvalidId_ShouldReturnFalse()
        {
            var result = _service.Delete(999);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Validate_WithEmptyName_ReturnsFalse()
        {
            var org = new Organization { OrgName = "" };

            var result = _service.Validate(org, out string errorMessage);

            Assert.IsFalse(result);
            StringAssert.Contains(errorMessage, "не может быть пустым");
        }

        [TestMethod]
        public void Validate_WithValidName_ReturnsTrue()
        {
            var org = new Organization { OrgName = "Тестовая организация" };

            var result = _service.Validate(org, out string errorMessage);

            Assert.IsTrue(result);
            Assert.AreEqual(string.Empty, errorMessage);
        }
    }
}