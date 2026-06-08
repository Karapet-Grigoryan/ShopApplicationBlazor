using ShopApplication.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.Interfaces
{
    public interface IDailyTotalsService
    {
        Task<DailyTotalsSummaryDto> GetDailyTotalsSummaryAsync(DateOnly filterDate);

        //Task<IReadOnlyList<DailyTotalsDto>> GetDailyTotalsAsync(DateOnly filterDate);
        //Task<decimal> GetTotalAmountAsync(DateOnly filterDate);
        //Task<DailyTotalsDto?> GetMostSoldItemAsync(DateOnly filterDate);
    }
}
