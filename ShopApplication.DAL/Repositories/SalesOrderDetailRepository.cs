using Microsoft.EntityFrameworkCore;
using ShopApplication.DAL.Context;
using ShopApplication.DAL.Entities;
using ShopApplication.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.DAL.Repositories
{
    internal class SalesOrderDetailRepository : ISalesOrderDetailRepository
    {
        private readonly ShopDbDevContext _db;

        public SalesOrderDetailRepository(ShopDbDevContext db)
        {
                _db = db;
        }

        public async Task<IReadOnlyList<SalesOrderDetail>> GetAllOrderLinesByOrderNbrAsync(string orderNbr)
        {
            return await _db.SalesOrderDetails
                .Where(od => od.OrderNbr == orderNbr)
                .OrderBy(od => od.DetailId)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<IReadOnlyList<SalesOrderDetail>> GetAllOrderLinesAsync()
        {
            return await _db.SalesOrderDetails
                .OrderBy(od => od.DetailId)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<SalesOrderDetail?> GetOrderLineByIdAsync(int detailId)
        {
            return await _db.SalesOrderDetails
                .FirstOrDefaultAsync(od => od.DetailId == detailId);
        }
        public async Task<bool> ExistsOrderLineAsync(int detailId) 
        {
            return await _db.SalesOrderDetails
                .AnyAsync(od => od.DetailId == detailId);
        }
        public async Task<bool> AddOrderLineAsync(SalesOrderDetail orderLin)
        {
            await _db.SalesOrderDetails .AddAsync(orderLin);
            return await _db.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateOrderLineAsync(SalesOrderDetail orderLin)
        {
            return await _db.SalesOrderDetails
                .Where(od => od.DetailId == orderLin.DetailId)
                .ExecuteUpdateAsync(s => s
                .SetProperty(od => od.OrderNbr, orderLin.OrderNbr)
                .SetProperty(od => od.ItemCode, orderLin.ItemCode)
                .SetProperty(od => od.Description, orderLin.Description)
                .SetProperty(od => od.Quantity, orderLin.Quantity)
                .SetProperty(od => od.Price, orderLin.Price)
                .SetProperty(od => od.Amount, orderLin.Amount)
                .SetProperty(od => od.Taxable, orderLin.Taxable)
                .SetProperty(od => od.TaxAmount, orderLin.TaxAmount)
                .SetProperty(od => od.TaxRate, orderLin.TaxRate)) > 0;
        }
        public async Task<bool> DeleteOrderLineAsync(int detailId)
        {
            return await _db.SalesOrderDetails
                .Where(od => od.DetailId == detailId)
                .ExecuteDeleteAsync() > 0;
        }
    }
}
