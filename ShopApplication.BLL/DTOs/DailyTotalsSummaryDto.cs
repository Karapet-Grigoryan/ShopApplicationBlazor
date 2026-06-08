using System;
using System.Collections.Generic;
using System.Text;

namespace ShopApplication.BLL.DTOs
{
    public class DailyTotalsSummaryDto
    {
        public decimal TotalAmount { get; set; }
        public decimal TaxTotalAmount { get; set; }
        public DailyTotalsDto? MostSold { get; set; }
        public IReadOnlyList<DailyTotalsDto> Items { get; set; } = [];
    }
}
