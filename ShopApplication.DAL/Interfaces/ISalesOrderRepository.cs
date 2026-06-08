using ShopApplication.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.DAL.Interfaces
{
    public interface ISalesOrderRepository
    {
        Task<IReadOnlyList<SalesOrder>> GetAllOrdersAsync();
        Task<IReadOnlyList<SalesOrder>> GetAllPendingOrdersAsync();
        Task<IReadOnlyList<SalesOrder>> GetAllShippedOrdersAsync();
        Task<IReadOnlyList<SalesOrder>> GetAllDeliveredOrdersAsync();
        Task<SalesOrder?> GetByOrderNbrAsync(string orderNbr);
        Task<bool> ExistsOrderAsync(string orderNbr);
        Task<bool> AddOrderAsync(SalesOrder order);
        Task<bool> UpdateOrderAsync(SalesOrder order);
        Task<bool> DeleteOrderAsync(string orderNbr);
    }
}
