using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
    internal class SalesOrderDetailService : ISalesOrderDetailService
    {
        private readonly ISalesOrderDetailRepository _salesOrderDetailRepository;

        public SalesOrderDetailService(ISalesOrderDetailRepository salesOrderDetailRepository)
        {
            _salesOrderDetailRepository = salesOrderDetailRepository;
        }

        public async Task<IReadOnlyList<SalesOrderDetailDto>> GetAllOrderLinesByOrderNbrAsync(string orderNbr)
        {
            var orderLines = await _salesOrderDetailRepository.GetAllOrderLinesByOrderNbrAsync(orderNbr);
            return [.. orderLines.Select(o => MapToDto(o))];
        }
        public async Task<IReadOnlyList<SalesOrderDetailDto>> GetAllOrderLinesAsync()
        {
            var orderLines = await _salesOrderDetailRepository.GetAllOrderLinesAsync();
            return [.. orderLines.Select(o => MapToDto(o))];
        }
        public async Task<SalesOrderDetailDto?> GetOrderLineByIdAsync(int detailId)
        {
            var orderLine = await _salesOrderDetailRepository.GetOrderLineByIdAsync(detailId);
            return orderLine is null ? null : MapToDto(orderLine);
        }
        public async Task<bool> ExistsOrderLineAsync(int detailId)
        {
            return await _salesOrderDetailRepository.ExistsOrderLineAsync(detailId);
        }
        public async Task<ServiceResult> AddOrderLineAsync(SalesOrderDetailDto orderLinDto)
        {
            var entity = MapToEntity(orderLinDto);
            entity.Amount = orderLinDto.Quantity * orderLinDto.Price;

            var added = await _salesOrderDetailRepository.AddOrderLineAsync(entity);
            return added ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> UpdateOrderLineAsync(SalesOrderDetailDto orderLinDto)
        {
            var exists = await _salesOrderDetailRepository.ExistsOrderLineAsync(orderLinDto.DetailId);

            if (!exists)
            {
                return ServiceResult.NotFound;
            }

            var entity = MapToEntity(orderLinDto);
            entity.Amount = orderLinDto.Quantity * orderLinDto.Price;

            var updated = await _salesOrderDetailRepository.UpdateOrderLineAsync(entity);
            return updated ? ServiceResult.Success : ServiceResult.ValidationError;
        }
        public async Task<ServiceResult> DeleteOrderLineAsync(int detailId)
        {
            var exists = await _salesOrderDetailRepository.ExistsOrderLineAsync(detailId);

            if (!exists)
            {
                return ServiceResult.NotFound;
            }

            var deleted = await _salesOrderDetailRepository.DeleteOrderLineAsync(detailId);
            return deleted ? ServiceResult.Success : ServiceResult.ValidationError;
        }

        private static SalesOrderDetailDto MapToDto(SalesOrderDetail salesOrderDetail)
        {
            return new SalesOrderDetailDto
            {
                DetailId = salesOrderDetail.DetailId,
                OrderNbr = salesOrderDetail.OrderNbr,
                ItemCode = salesOrderDetail.ItemCode,
                Description = salesOrderDetail.Description,
                Quantity = salesOrderDetail.Quantity,
                Price = salesOrderDetail.Price,
                Amount = salesOrderDetail.Amount,
                Taxable = salesOrderDetail.Taxable,
                TaxAmount = salesOrderDetail.TaxAmount,
                TaxRate = salesOrderDetail.TaxRate
            };
        }
        private static SalesOrderDetail MapToEntity(SalesOrderDetailDto salesOrderDetailDto)
        {
            return new SalesOrderDetail
            {
                DetailId = salesOrderDetailDto.DetailId,
                OrderNbr = salesOrderDetailDto.OrderNbr,
                ItemCode = salesOrderDetailDto.ItemCode,
                Description = salesOrderDetailDto.Description,
                Quantity = salesOrderDetailDto.Quantity,
                Price = salesOrderDetailDto.Price,
                Taxable = salesOrderDetailDto.Taxable,
                TaxAmount = salesOrderDetailDto.TaxAmount,
                TaxRate = salesOrderDetailDto.TaxRate
            };
        }
    }
}
