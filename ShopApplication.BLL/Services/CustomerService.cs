using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Enums;
using ShopApplication.BLL.Interfaces;
using ShopApplication.DAL.Entities;
using ShopApplication.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Services
{
    internal class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
                _customerRepository = customerRepository;
        }

        public async Task<IReadOnlyList<CustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllCustomersAsync();
            return [.. customers.Select(c => MapToDto(c))];
        }
        public async Task<IReadOnlyList<CustomerDto>> GetActiveCustomersAsync()
        {
            var customers = await _customerRepository.GetActiveCustomersAsync();
            return [.. customers.Select(c => MapToDto(c))];
        }
        public async Task<IReadOnlyList<CustomerDto>> GetInactiveCustomersAsync()
        {
            var customers = await _customerRepository.GetInactiveCustomersAsync();
            return [.. customers.Select(c => MapToDto(c))];
        }
        public async Task<IReadOnlyList<CustomerDto>> GetSuspendedCustomersAsync()
        {
            var customers = await _customerRepository.GetSuspendedCustomersAsync();
            return [.. customers.Select(c => MapToDto(c))];
        }
        public async Task<CustomerDto?> GetCustomerByCodeAsync(string customerCode)
        {
            var customer = await _customerRepository.GetCustomerByCodeAsync(customerCode);
            return customer is null ? null : MapToDto(customer);
        }
        public async Task<bool> ExistsCustomerAsync(string customerCode)
        {
            return await _customerRepository.ExistsCustomerAsync(customerCode);
        }
        public async Task<ServiceResult> AddCustomerAsync(CustomerDto customerDto)
        {
            var exists = await _customerRepository.ExistsCustomerAsync(customerDto.CustomerCode);

            if (exists)
            {
                return ServiceResult.AlreadyExists;
            }

            var entity = MapToEntity(customerDto);
            entity.CreatedAt = DateOnly.FromDateTime(DateTime.Today);
            entity.UpdatedAt = DateOnly.FromDateTime(DateTime.Today);

            var added = await _customerRepository.AddCustomerAsync(entity);

            return added ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> UpdateCustomerAsync(CustomerDto customerDto)
        {
            var exists = await _customerRepository.ExistsCustomerAsync(customerDto.CustomerCode);

            if (!exists)
            {
                return ServiceResult.NotFound;
            }

            var entity = MapToEntity(customerDto);
            entity.UpdatedAt = DateOnly.FromDateTime(DateTime.Today);

            var updated = await _customerRepository.UpdateCustomerAsync(entity);
            return updated ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> DeleteCustomerAsync(string customerCode)
        {
            var exist = await _customerRepository.ExistsCustomerAsync(customerCode);

            if (!exist)
            {
                return ServiceResult.NotFound;
            }

            var deleted = await _customerRepository.DeleteCustomerAsync(customerCode);
            return deleted ? ServiceResult.Success : ServiceResult.ValidationError;
        }

        private static CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                CustomerCode = customer.CustomerCode,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                Phone = customer.Phone,
                DateOfBirth = customer.DateOfBirth,
                Status = Enum.TryParse<CustomerStatus>(customer.Status, out var cs) ? cs : CustomerStatus.Active,
                CreatedAt = customer.CreatedAt,
                UpdatedAt = customer.UpdatedAt
            };
        }

        private static Customer MapToEntity(CustomerDto customerDto)
        {
            return new Customer
            {
                CustomerCode = customerDto.CustomerCode,
                FirstName = customerDto.FirstName,
                LastName = customerDto.LastName,
                Email = customerDto.Email,
                Phone = customerDto.Phone,
                DateOfBirth = customerDto.DateOfBirth,
                Status = customerDto.Status.ToString()
               // CreatedAt = customerDto.CreatedAt,
               // UpdatedAt = customerDto.UpdatedAt
            };
        }
    }
}
