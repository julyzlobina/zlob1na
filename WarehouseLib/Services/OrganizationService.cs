using System;
using System.Collections.Generic;
using System.Linq;
using WarehouseLib.Data;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public class OrganizationService : IOrganizationService
    {
        private readonly DataContext _context;

        public OrganizationService()
        {
            _context = DataContext.Instance;
        }

        public List<Organization> GetAll()
        {
            return _context.Organizations.ToList();
        }

        public Organization GetById(int id)
        {
            return _context.Organizations.FirstOrDefault(o => o.Id == id);
        }

        public Organization Add(Organization organization)
        {
            string errorMessage;
            if (!Validate(organization, out errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            int newId = _context.Organizations.Any()
                ? _context.Organizations.Max(o => o.Id) + 1
                : 1;
            organization.Id = newId;
            _context.Organizations.Add(organization);
            return organization;
        }

        public Organization Update(Organization organization)
        {
            string errorMessage;
            if (!Validate(organization, out errorMessage))
            {
                throw new ArgumentException(errorMessage);
            }

            var existing = GetById(organization.Id);
            if (existing == null)
            {
                throw new KeyNotFoundException(string.Format("Организация с ID {0} не найдена", organization.Id));
            }

            existing.OrgName = organization.OrgName;
            return existing;
        }

        public bool Delete(int id)
        {
            var organization = GetById(id);
            if (organization == null)
            {
                return false;
            }

            if (organization.Warehouses.Count > 0)
            {
                throw new InvalidOperationException("Нельзя удалить организацию, у которой есть склады");
            }

            return _context.Organizations.Remove(organization);
        }

        public bool Validate(Organization organization, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(organization.OrgName))
            {
                errorMessage = "Название организации не может быть пустым";
                return false;
            }

            if (organization.OrgName.Length > 100)
            {
                errorMessage = "Название организации не должно превышать 100 символов";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }
    }
}