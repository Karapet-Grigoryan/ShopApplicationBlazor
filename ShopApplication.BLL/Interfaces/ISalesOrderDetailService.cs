using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Enums;
using ShopApplication.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Interfaces
{
    public interface ISalesOrderDetailService
    {
        Task<IReadOnlyList<SalesOrderDetailDto>> GetAllOrderLinesByOrderNbrAsync(string orderNbr);
        Task<IReadOnlyList<SalesOrderDetailDto>> GetAllOrderLinesAsync();
        Task<SalesOrderDetailDto?> GetOrderLineByIdAsync(int detailId);
        Task<bool> ExistsOrderLineAsync(int detailId);
        Task<ServiceResult> AddOrderLineAsync(SalesOrderDetailDto orderLinDto);
        Task<ServiceResult> UpdateOrderLineAsync(SalesOrderDetailDto orderLinDto);
        Task<ServiceResult> DeleteOrderLineAsync(int detailId);
    }
}
