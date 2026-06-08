using ShopApplication.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.DAL.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IReadOnlyList<Customer>> GetAllCustomersAsync();
        Task<IReadOnlyList<Customer>> GetActiveCustomersAsync();
        Task<IReadOnlyList<Customer>> GetInactiveCustomersAsync();
        Task<IReadOnlyList<Customer>> GetSuspendedCustomersAsync();
        Task<Customer?> GetCustomerByCodeAsync(string customerCode);
        Task<bool> ExistsCustomerAsync(string customerCode);
        Task<bool> AddCustomerAsync(Customer customer);
        Task<bool> UpdateCustomerAsync(Customer customer);
        Task<bool> DeleteCustomerAsync(string customerCode);
    }
}
