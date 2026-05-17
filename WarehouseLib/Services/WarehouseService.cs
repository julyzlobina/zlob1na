using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseLib.Data;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly DataContext _context;
        private readonly IOrganizationService _organizationService;

        public WarehouseService()
        {
            _context = DataContext.Instance;
            _organizationService = new OrganizationService();
        }

        public List<Warehouse> GetAll()
        {
            return _context.Warehouses.ToList();
        }

        public List<Warehouse> GetByOrganizationId(int orgId)
        {
            return _context.Warehouses.Where(w => w.OrgId == orgId).ToList();
        }

        public Warehouse GetById(int id)
        {
            return _context.Warehouses.FirstOrDefault(w => w.Id == id);
        }

        public Warehouse Add(Warehouse warehouse)
        {
            string errorMessage;
            if (!Validate(warehouse, out errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            var org = _organizationService.GetById(warehouse.OrgId);
            if (org == null)
            {
                throw new ArgumentException(string.Format("Организация с ID {0} не существует", warehouse.OrgId));
            }

            int newId = _context.Warehouses.Any()
                ? _context.Warehouses.Max(w => w.Id) + 1
                : 1;
            warehouse.Id = newId;
            warehouse.Products = new List<Product>();
            warehouse.Organization = org;
            _context.Warehouses.Add(warehouse);
            org.Warehouses.Add(warehouse);

            return warehouse;
        }

        public Warehouse Update(Warehouse warehouse)
        {
            string errorMessage;
            if (!Validate(warehouse, out errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            var existing = GetById(warehouse.Id);
            if (existing == null)
            {
                throw new KeyNotFoundException(string.Format("Склад с ID {0} не найден", warehouse.Id));
            }

            existing.WhName = warehouse.WhName;
            existing.WhAddress = warehouse.WhAddress;

            return existing;
        }

        public bool Delete(int id)
        {
            var warehouse = GetById(id);
            if (warehouse == null)
            {
                return false;
            }

            if (warehouse.Products.Count > 0)
            {
                throw new InvalidOperationException("Нельзя удалить склад, на котором есть товары");
            }

            var org = _organizationService.GetById(warehouse.OrgId);
            if (org != null)
            {
                org.Warehouses.Remove(warehouse);
            }

            return _context.Warehouses.Remove(warehouse);
        }

        public bool Validate(Warehouse warehouse, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(warehouse.WhName))
            {
                errorMessage = "Название склада не может быть пустым";
                return false;
            }

            if (warehouse.WhName.Length > 100)
            {
                errorMessage = "Название склада не должно превышать 100 символов";
                return false;
            }

            if (string.IsNullOrWhiteSpace(warehouse.WhAddress))
            {
                errorMessage = "Адрес склада не может быть пустым";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}