using ShopApplication.DAL.Entities;
using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Interfaces
{
    public interface ICustomerService
    {
        Task<IReadOnlyList<CustomerDto>> GetAllCustomersAsync();
        Task<IReadOnlyList<CustomerDto>> GetActiveCustomersAsync();
        Task<IReadOnlyList<CustomerDto>> GetInactiveCustomersAsync();
        Task<IReadOnlyList<CustomerDto>> GetSuspendedCustomersAsync();
        Task<CustomerDto?> GetCustomerByCodeAsync(string customerCode);
        Task<bool> ExistsCustomerAsync(string customerCode);
        Task<ServiceResult> AddCustomerAsync(CustomerDto customerCode);
        Task<ServiceResult> UpdateCustomerAsync(CustomerDto customer);
        Task<ServiceResult> DeleteCustomerAsync(string customerCode);
    }
}
