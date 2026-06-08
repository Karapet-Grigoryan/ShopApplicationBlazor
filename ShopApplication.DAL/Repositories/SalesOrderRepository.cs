using Microsoft.EntityFrameworkCore;
using ShopApplication.DAL.Context;
using ShopApplication.DAL.Entities;
using ShopApplication.DAL.Interfaces;

namespace ShopApplication.DAL.Repositories
{
    internal class SalesOrderRepository : ISalesOrderRepository
    {
        private readonly ShopDbDevContext _db;

        public SalesOrderRepository(ShopDbDevContext db)
        {
            _db = db;
        }
        public async Task<IReadOnlyList<SalesOrder>> GetAllOrdersAsync()
        {
            return await _db.SalesOrders
                .OrderBy(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IReadOnlyList<SalesOrder>> GetAllPendingOrdersAsync()
        {
            return await GetOrdersByStatusAsync("Pending");
        }
        public async Task<IReadOnlyList<SalesOrder>> GetAllShippedOrdersAsync()
        {
            return await GetOrdersByStatusAsync("Shipped");
        }
        public async Task<IReadOnlyList<SalesOrder>> GetAllDeliveredOrdersAsync()
        {
            return await GetOrdersByStatusAsync("Delivered");
        }
        public async Task<SalesOrder?> GetByOrderNbrAsync(string orderNbr)
        {
            return await _db.SalesOrders
                .FirstOrDefaultAsync(o => o.OrderNbr == orderNbr);
        }
        public async Task<bool> ExistsOrderAsync(string orderNbr)
        {
            return await _db.SalesOrders
                .AnyAsync(o => o.OrderNbr == orderNbr);
        }
        public async Task<bool> AddOrderAsync(SalesOrder order)
        {
            await _db.SalesOrders.AddAsync(order);
            return await _db.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateOrderAsync(SalesOrder order)
        {
            return await _db.SalesOrders
                .Where(o => o.OrderNbr == order.OrderNbr)
                .ExecuteUpdateAsync(o => o
                .SetProperty(x => x.CustomerCode, order.CustomerCode)
                //.SetProperty(x => x.OrderDate, order.OrderDate)
                .SetProperty(x => x.Address, order.Address)
                .SetProperty(x => x.Subtotal, order.Subtotal)
                .SetProperty(x => x.OrderStatus, order.OrderStatus)
                .SetProperty(x => x.PaymentStatus, order.PaymentStatus)
                .SetProperty(x => x .TaxTotal, order.TaxTotal)) > 0;
        }
        public async Task<bool> DeleteOrderAsync(string orderNbr)
        {
            return await _db.SalesOrders
                .Where(o => o.OrderNbr == orderNbr)
                .ExecuteDeleteAsync() > 0;
        }

        private async Task<IReadOnlyList<SalesOrder>> GetOrdersByStatusAsync(string status)
        {
            return await _db.SalesOrders
                .Where(o => o.OrderStatus == status)
                .OrderBy(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
