using Microsoft.AspNetCore.Mvc;
using ShopApplication.BLL.Interfaces;
using ShopApplication.PL.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ShopApplication.PL.Controllers
{
    public class DailyTotalsController : Controller
    {
        private readonly IDailyTotalsService _dailyTotalsService;

        public DailyTotalsController(IDailyTotalsService dailyTotalsService)
        {
            _dailyTotalsService = dailyTotalsService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(DateTime? date)
        {
            var d = DateOnly.FromDateTime(date ?? DateTime.Today);
            var summary = await _dailyTotalsService.GetDailyTotalsSummaryAsync(d);

            var vm = new DailyTotalsVm()
            {
                Date = d,
                TotalAmount = summary.TotalAmount,
                TaxTotalAmount = summary.TaxTotalAmount,
                MostSold = summary.MostSold,
                Items = summary.Items,
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Partial(DateTime? date)
        {
            var d = DateOnly.FromDateTime(date ?? DateTime.Today);
            var summary = await _dailyTotalsService.GetDailyTotalsSummaryAsync(d);

            var vm = new DailyTotalsVm
            {
                Date = d,
                TotalAmount = summary.TotalAmount,
                MostSold = summary.MostSold,
                Items = summary.Items
            };

            return PartialView("_TotalsBody", vm);
        }
    }
}
