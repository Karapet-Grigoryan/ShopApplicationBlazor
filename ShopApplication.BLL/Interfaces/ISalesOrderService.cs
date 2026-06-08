using ShopApplication.BLL.DTOs;
using ShopApplication.DAL.Entities;
using ShopApplication.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Interfaces
{
    public interface ISalesOrderService
    {
        Task<IReadOnlyList<SalesOrderDto>> GetAllOrdersAsync();
        Task<IReadOnlyList<SalesOrderDto>> GetAllPendingOrdersAsync();
        Task<IReadOnlyList<SalesOrderDto>> GetAllShippedOrdersAsync();
        Task<IReadOnlyList<SalesOrderDto>> GetAllDeliveredOrdersAsync();
        Task<SalesOrderDto?> GetByOrderNbrAsync(string orderNbr);
        Task<bool> ExistsOrderAsync(string orderNbr);
        Task<ServiceResult> AddOrderAsync(SalesOrderDto orderDto);
        Task<ServiceResult> UpdateOrderAsync(SalesOrderDto orderDto);
        Task<ServiceResult> DeleteOrderAsync(string orderNbr);
    }
}
