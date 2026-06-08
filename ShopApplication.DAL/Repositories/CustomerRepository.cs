using Microsoft.EntityFrameworkCore;
using ShopApplication.DAL.Context;
using ShopApplication.DAL.Entities;
using ShopApplication.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.DAL.Repositories
{
    internal class CustomerRepository : ICustomerRepository
    {
        private readonly ShopDbDevContext _db;
        public CustomerRepository(ShopDbDevContext db)
        {
                _db = db;
        }

        public async Task<IReadOnlyList<Customer>> GetAllCustomersAsync() 
        {
            return await _db.Customers
                .OrderBy(c => c.Status)
                .ThenBy(c => c.CustomerCode)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IReadOnlyList<Customer>> GetActiveCustomersAsync()
        {
            return await GetCustomersByStatusAsync("Active");
        }
        public async Task<IReadOnlyList<Customer>> GetInactiveCustomersAsync()
        {
            return await GetCustomersByStatusAsync("Inactive");
        }
        public async Task<IReadOnlyList<Customer>> GetSuspendedCustomersAsync() 
        {
            return await GetCustomersByStatusAsync("Suspended");
        }
        public async Task<Customer?> GetCustomerByCodeAsync(string customerCode)
        {
            return await _db.Customers
                .FirstOrDefaultAsync(c => c.CustomerCode == customerCode);

        }
        public async Task<bool> ExistsCustomerAsync(string customerCode)
        {
            return await _db.Customers
                .AnyAsync(c => c.CustomerCode == customerCode);
        }
        public async Task<bool> AddCustomerAsync(Customer customer)
        {
            await _db.Customers.AddAsync(customer);
            return await _db.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateCustomerAsync(Customer customer)
        {
            int affectedRows = await _db.Customers
                .Where(c => c.CustomerCode == customer.CustomerCode)
                .ExecuteUpdateAsync(s => s
                .SetProperty(s => s.FirstName, customer.FirstName)
                .SetProperty(s => s.LastName, customer.LastName)
                .SetProperty(s => s.Email, customer.Email)
                .SetProperty(s => s.Phone, customer.Phone)
                .SetProperty(s => s.DateOfBirth, customer.DateOfBirth)
                .SetProperty(s => s.Status, customer.Status)
                .SetProperty(s => s.UpdatedAt, customer.UpdatedAt));
            return affectedRows > 0;
        }
        public async Task<bool> DeleteCustomerAsync(string customerCode)
        {
            return await _db.Customers
                .Where(c => c.CustomerCode == customerCode)
                .ExecuteDeleteAsync() > 0;
        }

        private async Task<IReadOnlyList<Customer>> GetCustomersByStatusAsync(string status)
        {
            return await _db.Customers
                .Where(c => c.Status == status)
                .OrderBy(c => c.CustomerCode)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
