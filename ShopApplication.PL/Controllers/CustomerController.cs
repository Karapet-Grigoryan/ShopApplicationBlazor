using Microsoft.AspNetCore.Mvc;
using ShopApplication.BLL.Enums;
using ShopApplication.BLL.Interfaces;
using ShopApplication.BLL.DTOs;

namespace ShopApplication.PL.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
                _customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var customers = await _customerService.GetAllCustomersAsync();
            return View(customers);
        }


        [HttpGet]
        public async Task<IActionResult> Create(string customerCod)
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerDto customerDto)
        {
            if (!ModelState.IsValid)
            {
                return View(customerDto);
            }

            var result = await _customerService.AddCustomerAsync(customerDto);

            switch (result)
            {
                case ServiceResult.Success:
                    return RedirectToAction(nameof(Index));

                case ServiceResult.AlreadyExists:
                    return AddErrorAndReturn("CustomerCode", "Customer with this CustomerCode already exists.", customerDto, nameof(Create));

                default:
                    return AddErrorAndReturn(string.Empty, "Something went wrong.", customerDto, nameof(Create));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Update(string customerCode)
        {
            var customer = await _customerService.GetCustomerByCodeAsync(customerCode);
            if (customer is null)
            {
                return NotFound();
            }

            return View(customer);
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(CustomerDto customerDto)
        {
            if (!ModelState.IsValid) 
            {
                return View(customerDto);
            }

            var result = await _customerService.UpdateCustomerAsync(customerDto);

            switch (result)
            {
                case ServiceResult.Success:
                    return RedirectToAction(nameof(Index));

                case ServiceResult.NotFound:
                    return NotFound();

                default:
                    return AddErrorAndReturn(string.Empty, "Something went wrong.", customerDto, nameof(Update));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string customerCode)
        {
            var result = await _customerService.DeleteCustomerAsync(customerCode);

            switch (result)
            {
                case ServiceResult.Success:
                    return RedirectToAction(nameof(Index));

                case ServiceResult.NotFound:
                    return NotFound();

                default: // FIX
                    return RedirectToAction(nameof(Index));
            }
        }
        private IActionResult AddErrorAndReturn(string key, string message, CustomerDto dto, string viewName)
        {
            ModelState.AddModelError(key, message);
            return View(viewName, dto);
        }
    }
}
