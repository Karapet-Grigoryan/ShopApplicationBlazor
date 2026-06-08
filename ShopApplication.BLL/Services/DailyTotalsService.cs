using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Interfaces;
using ShopApplication.DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Services
{
    internal class DailyTotalsService : IDailyTotalsService
    {
        private readonly ISalesOrderRepository _salesOrderRepository;
        private readonly ISalesOrderDetailRepository _salesOrderDetailRepository;

        public DailyTotalsService(ISalesOrderRepository salesOrderRepository, ISalesOrderDetailRepository salesOrderDetailRepository)
        {
            _salesOrderDetailRepository = salesOrderDetailRepository;
            _salesOrderRepository = salesOrderRepository;
        }

        private async Task<IReadOnlyList<DailyTotalsDto>> GetDailyTotalsInternalAsync(DateOnly filterDate)
        {
            var orders = await _salesOrderRepository.GetAllOrdersAsync();
            var orderLines = await _salesOrderDetailRepository.GetAllOrderLinesAsync();

            var filteredOrderNbrs = orders
                .Where(o => o.OrderDate == filterDate)
                .Select(o => o.OrderNbr)
                .ToHashSet();

            var result = orderLines
                .Where(od => filteredOrderNbrs.Contains(od.OrderNbr))
                .GroupBy(od => new { od.ItemCode, od.Description })
                .Select(dto => new DailyTotalsDto
                {
                    ItemCode = dto.Key.ItemCode,
                    Description = dto.Key.Description,
                    TotalQuantity = dto.Sum(x => x.Quantity),
                    TotalAmount = dto.Sum(x => x.Amount),
                    TaxTotalAmount = dto.Sum(x => x.TaxAmount),
                })
                .ToList();

            return result;
        }

        public async Task<DailyTotalsSummaryDto> GetDailyTotalsSummaryAsync(DateOnly filterDate)
        {
            var totals = await GetDailyTotalsInternalAsync(filterDate);

            return new DailyTotalsSummaryDto
            {
                TotalAmount = totals.Sum(t => t.TotalAmount),
                TaxTotalAmount = totals.Sum(t => t.TaxTotalAmount),
                MostSold = totals.MaxBy(t => t.TotalQuantity),
                Items = totals,
            };
        }

        //public async Task<IReadOnlyList<DailyTotalsDto>> GetDailyTotalsAsync(DateOnly filterDate)
        //{
        //    return await GetDailyTotalsAsync(filterDate);
        //}
        //public async Task<decimal> GetTotalAmountAsync(DateOnly filterDate)
        //{
        //    var totals = await GetDailyTotalsInternalAsync(filterDate);
        //    return totals.Sum(t => t.TotalAmount);
        //}
        //public async Task<DailyTotalsDto?> GetMostSoldItemAsync(DateOnly filterDate)
        //{
        //    var totals = await GetDailyTotalsInternalAsync(filterDate);
        //    return totals.MaxBy(t => t.TotalQuantity);
        //}

    }
}
