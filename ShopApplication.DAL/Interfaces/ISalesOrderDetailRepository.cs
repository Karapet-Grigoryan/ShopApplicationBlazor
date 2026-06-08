using ShopApplication.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.DAL.Interfaces
{
    public interface ISalesOrderDetailRepository
    {
        Task<IReadOnlyList<SalesOrderDetail>> GetAllOrderLinesByOrderNbrAsync(string orderNbr);
        Task<IReadOnlyList<SalesOrderDetail>> GetAllOrderLinesAsync();
        Task<SalesOrderDetail?> GetOrderLineByIdAsync(int detailId);
        Task<bool> ExistsOrderLineAsync(int detailId);
        Task<bool> AddOrderLineAsync(SalesOrderDetail orderLin);
        Task<bool> UpdateOrderLineAsync(SalesOrderDetail orderLin);
        Task<bool> DeleteOrderLineAsync(int detailId);
    }
}
