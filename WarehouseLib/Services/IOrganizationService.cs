using System.Collections.Generic;
using WarehouseLib.Models;

namespace WarehouseLib.Services
{
    public interface IOrganizationService
    {
        List<Organization> GetAll();
        Organization GetById(int id);
        Organization Add(Organization organization);
        Organization Update(Organization organization);
        bool Delete(int id);
        bool Validate(Organization organization, out string errorMessage);
    }
}