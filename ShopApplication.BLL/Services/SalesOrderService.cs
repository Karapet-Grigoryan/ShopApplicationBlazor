using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Interfaces;
using ShopApplication.DAL.Interfaces;
using ShopApplication.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using ShopApplication.DAL.Entities;

namespace ShopApplication.BLL.Services
{
    internal class SalesOrderService : ISalesOrderService
    {
        private readonly ISalesOrderRepository _salesOrderRepository;
        private readonly ICustomerRepository _customerRepository;

        public SalesOrderService(ISalesOrderRepository salesOrderRepository, ICustomerRepository customerRepository)
        {
            _salesOrderRepository = salesOrderRepository;
            _customerRepository = customerRepository;
        }

        public async Task<IReadOnlyList<SalesOrderDto>> GetAllOrdersAsync()
        {
            var orders = await _salesOrderRepository.GetAllOrdersAsync();
            return [.. orders.Select(o => MapToDto(o))];
        }
        public async Task<IReadOnlyList<SalesOrderDto>> GetAllPendingOrdersAsync()
        {
            var orders = await _salesOrderRepository.GetAllPendingOrdersAsync();
            return [.. orders.Select(o => MapToDto(o))];
        }
        public async Task<IReadOnlyList<SalesOrderDto>> GetAllShippedOrdersAsync()
        {
            var orders = await _salesOrderRepository.GetAllShippedOrdersAsync();
            return [.. orders.Select(o => MapToDto(o))];
        }
        public async Task<IReadOnlyList<SalesOrderDto>> GetAllDeliveredOrdersAsync()
        {
            var orders = await _salesOrderRepository.GetAllDeliveredOrdersAsync();
            return [.. orders.Select(o => MapToDto(o))];
        }
        public async Task<SalesOrderDto?> GetByOrderNbrAsync(string orderNbr)
        {
            var entity = await _salesOrderRepository.GetByOrderNbrAsync(orderNbr);
            return entity is null ? null : MapToDto(entity);
        }
        public async Task<bool> ExistsOrderAsync(string orderNbr)
        {
            return await _salesOrderRepository.ExistsOrderAsync(orderNbr);
        }
        public async Task<ServiceResult> AddOrderAsync(SalesOrderDto orderDto)
        {
            var exists = await _salesOrderRepository.ExistsOrderAsync(orderDto.OrderNbr);

            if (exists)
            {
                return ServiceResult.AlreadyExists;
            }

            var entity = MapToEntity(orderDto);
            entity.OrderDate = DateOnly.FromDateTime(DateTime.Today);

            var added = await _salesOrderRepository.AddOrderAsync(entity);
            return added ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> UpdateOrderAsync(SalesOrderDto orderDto)
        {
            var exists = await _salesOrderRepository.ExistsOrderAsync(orderDto.OrderNbr);

            if (!exists)
            {
                return ServiceResult.NotFound;
            }

            var updated = await _salesOrderRepository.UpdateOrderAsync(MapToEntity(orderDto));
            return updated ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> DeleteOrderAsync(string orderNbr)
        {
            var exists = await _salesOrderRepository.ExistsOrderAsync(orderNbr);

            if (!exists) 
            {
                return ServiceResult.NotFound;
            }

            var deleted = await _salesOrderRepository.DeleteOrderAsync(orderNbr);
            return deleted ? ServiceResult.Success : ServiceResult.ValidationError;
        }

        private static SalesOrderDto MapToDto(SalesOrder salesOrder)
        {
            return new SalesOrderDto()
            {
                OrderNbr = salesOrder.OrderNbr,
                CustomerCode = salesOrder.CustomerCode,
                OrderDate = salesOrder.OrderDate,
                Address = salesOrder.Address,
                Subtotal = salesOrder.Subtotal,
                TaxTotal = salesOrder.TaxTotal,
                OrderStatus = Enum.TryParse<OrderStatus>(salesOrder.OrderStatus, out var os) ? os : OrderStatus.Pending,
                PaymentStatus = Enum.TryParse<PaymentStatus>(salesOrder.PaymentStatus, out var ps) ? ps : PaymentStatus.Unpaid
            };
        }
        private static SalesOrder MapToEntity(SalesOrderDto salesOrderDto)
        {
            return new SalesOrder()
            {
                OrderNbr = salesOrderDto.OrderNbr,
                CustomerCode = salesOrderDto.CustomerCode,
                Address = salesOrderDto.Address,
                Subtotal = salesOrderDto.Subtotal,
                OrderStatus = salesOrderDto.OrderStatus.ToString(),
                PaymentStatus = salesOrderDto.PaymentStatus.ToString(),
                TaxTotal = salesOrderDto.TaxTotal
            };
        }
    }
}
