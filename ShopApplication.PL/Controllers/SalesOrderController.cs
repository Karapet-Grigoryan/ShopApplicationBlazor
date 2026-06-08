using Microsoft.AspNetCore.Mvc;
using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Enums;
using ShopApplication.BLL.Interfaces;
using ShopApplication.PL.Models;

namespace ShopApplication.PL.Controllers
{
    public class SalesOrderController : Controller
    {
        private readonly ISalesOrderService _salesOrderService;
        private readonly ISalesOrderDetailService _salesOrderDetailService;
        private readonly IItemService _itemService;
        private readonly ICustomerService _customerService;

        public SalesOrderController(
            ISalesOrderService salesOrderService,
            ISalesOrderDetailService salesOrderDetailService,
            IItemService itemService,
            ICustomerService customerService)
        {
            _salesOrderService = salesOrderService;
            _salesOrderDetailService = salesOrderDetailService;
            _itemService = itemService;
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var orders = await _salesOrderService.GetAllOrdersAsync();
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string orderNbr)
        {
            if (orderNbr is null)
            {
                return BadRequest();
            }

            var order = await _salesOrderService.GetByOrderNbrAsync(orderNbr);

            if (order is null)
            {
                return NotFound();
            }

            var details = await _salesOrderDetailService.GetAllOrderLinesByOrderNbrAsync(orderNbr);
            var customer = await _customerService.GetCustomerByCodeAsync(order.CustomerCode);

            ViewBag.Details = details;
            ViewBag.CustomerName = $"{customer?.FirstName} {customer?.LastName}";
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string orderNbr)
        {
            var result = await _salesOrderService.DeleteOrderAsync(orderNbr);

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

        [HttpGet]
        public async Task<IActionResult> Upsert(string? orderNbr)
        {
            ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
            ViewBag.Items = await _itemService.GetInStockItemsAsync();

            if (string.IsNullOrEmpty(orderNbr))
            {
                return View(new SalesOrderUpsertVm
                {
                    Order = new SalesOrderDto
                    {
                        OrderNbr = string.Empty,
                        CustomerCode = string.Empty
                    },
                    OrderLines = []
                });
            }

            var order = await _salesOrderService.GetByOrderNbrAsync(orderNbr);
            if (order is null)
            {
                return NotFound();
            }

            var orderLines = await _salesOrderDetailService.GetAllOrderLinesByOrderNbrAsync(orderNbr);

            return View(new SalesOrderUpsertVm
            {
                Order = order,
                OrderLines = [.. orderLines]
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert([Bind(Prefix = "")] SalesOrderUpsertVm vm)
        {
            //ModelState.Remove("Order.TotalAmount");
            ModelState.Remove("Order.Subtotal");
            ModelState.Remove("Order.TaxTotal");
            for (int i = 0; i < vm.OrderLines.Count; i++)
            {
                ModelState.Remove($"OrderLines[{i}].OrderNbr");
                ModelState.Remove($"OrderLines[{i}].Amount");
                ModelState.Remove($"OrderLines[{i}].TaxAmount");
                ModelState.Remove($"OrderLines[{i}].Taxable");
            }

            if (vm.OrderLines == null || vm.OrderLines.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Order must have at least one line.");
                ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
                ViewBag.Items = await _itemService.GetInStockItemsAsync();
                return View(vm);
            }

            // Lines validation
            foreach (var line in vm.OrderLines)
            {
                var item = await _itemService.GetByItemCodeAsync(line.ItemCode);
                if (item is not null && line.Price < item.Cost)
                {
                    ModelState.AddModelError(string.Empty, $"Price must be greater than Cost for item {line.ItemCode}.");
                    ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
                    ViewBag.Items = await _itemService.GetInStockItemsAsync();
                    return View(vm);
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
                ViewBag.Items = await _itemService.GetInStockItemsAsync();
                return View(vm);
            }

            vm.Order.OrderNbr = vm.Order.OrderNbr.Trim();
            vm.Order.Subtotal = vm.OrderLines.Sum(l => l.Quantity * l.Price);
            foreach (var line in vm.OrderLines)
            {
                line.OrderNbr = vm.Order.OrderNbr;
                line.Amount = line.Quantity * line.Price;
                line.TaxAmount = line.Taxable ? (line.Amount * line.TaxRate) / 100 : 0;
            }
            vm.Order.TaxTotal = vm.OrderLines.Where(l => l.Taxable).Sum(l => l.TaxAmount);

            // delet logic
            var existingLines = await _salesOrderDetailService.GetAllOrderLinesByOrderNbrAsync(vm.Order.OrderNbr);

            var incomingDetailIds = vm.OrderLines
                  .Where(x => x.DetailId > 0)
                  .Select(x => x.DetailId)
                  .ToHashSet();

            var deletedLines = existingLines
                    .Where(x => !incomingDetailIds.Contains(x.DetailId))
                    .ToList();

            foreach (var deletedLine in deletedLines)
            {
                await _itemService.IncreaseQuantityAsync(deletedLine.ItemCode, deletedLine.Quantity);

                await _salesOrderDetailService.DeleteOrderLineAsync(deletedLine.DetailId);
            }


            // Order save
            var exists = await _salesOrderService.ExistsOrderAsync(vm.Order.OrderNbr);
            ServiceResult result = !exists
                ? await _salesOrderService.AddOrderAsync(vm.Order)
                : await _salesOrderService.UpdateOrderAsync(vm.Order);

            if (result != ServiceResult.Success)
            {
                ModelState.AddModelError(string.Empty, "Something went wrong.");
                ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
                ViewBag.Items = await _itemService.GetInStockItemsAsync();
                return View(vm);
            }

            // Lines save
            foreach (var line in vm.OrderLines)
            {
                if (line.DetailId == 0)
                {
                    var decreased = await _itemService.DecreaseQuantityAsync(line.ItemCode, line.Quantity);
                    if (decreased == ServiceResult.ValidationError)
                    {
                        ModelState.AddModelError(string.Empty, $"Not enough stock for item {line.ItemCode}.");
                        ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
                        ViewBag.Items = await _itemService.GetInStockItemsAsync();
                        return View(vm);
                    }
                    await _salesOrderDetailService.AddOrderLineAsync(line);
                }
                else
                {
                    var oldLine = await _salesOrderDetailService.GetOrderLineByIdAsync(line.DetailId);
                    if (oldLine is not null)
                    {
                        if (oldLine.ItemCode != line.ItemCode)
                        {
                            await _itemService.IncreaseQuantityAsync(oldLine.ItemCode, oldLine.Quantity);

                            var decreaseResult = await _itemService.DecreaseQuantityAsync(line.ItemCode, line.Quantity);

                            if (decreaseResult != ServiceResult.Success)
                            {
                                ModelState.AddModelError(string.Empty, $"Not enough stock for item {line.ItemCode}.");
                                ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
                                ViewBag.Items = await _itemService.GetInStockItemsAsync();

                                return View(vm);
                            }
                        }
                        else
                        {
                            int diff = line.Quantity - oldLine.Quantity;
                            if (diff > 0)
                            {
                                var decreaseResult = await _itemService.DecreaseQuantityAsync(line.ItemCode, diff);

                                if (decreaseResult != ServiceResult.Success)
                                {
                                    ModelState.AddModelError(string.Empty, $"Not enough stock for item {line.ItemCode}.");
                                    ViewBag.Customers = await _customerService.GetActiveCustomersAsync();
                                    ViewBag.Items = await _itemService.GetInStockItemsAsync();

                                    return View(vm);
                                }
                            }
                            else if (diff < 0)
                            {
                                await _itemService.IncreaseQuantityAsync(line.ItemCode, Math.Abs(diff));

                            }
                        }
                    }
                    await _salesOrderDetailService.UpdateOrderLineAsync(line);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        //AJAX
        [HttpGet]
        public async Task<IActionResult> GetOrderByNbr(string orderNbr)
        {
            var order = await _salesOrderService.GetByOrderNbrAsync(orderNbr);
            if (order is null)
            {
                return Json(null);
            }
            var lines = await _salesOrderDetailService.GetAllOrderLinesByOrderNbrAsync(orderNbr);

            return Json(new
            {
                order,
                lines
            });
        }
    }
}

