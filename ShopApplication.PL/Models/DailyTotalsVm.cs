using ShopApplication.BLL.DTOs;

namespace ShopApplication.PL.Models
{
    public class DailyTotalsVm
    {
        public DateOnly Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxTotalAmount { get; set; }
        public DailyTotalsDto? MostSold { get; set; }
        public IReadOnlyList<DailyTotalsDto> Items { get; set; } = [];
    }
}
