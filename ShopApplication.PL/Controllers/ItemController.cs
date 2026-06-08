using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShopApplication.BLL.DTOs;
using ShopApplication.BLL.Enums;
using ShopApplication.BLL.Interfaces;

namespace ShopApplication.PL.Controllers
{
    public class ItemController : Controller
    {
        private readonly IItemService _itemService;

        public ItemController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await _itemService.GetAllItemsAsync();
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.ItemTypes = new SelectList(new List<string> { "Food", "Electronics", "Office supplies" });

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ItemDto itemDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ItemTypes = new SelectList(new List<string> { "Food", "Electronics", "Office supplies" });
                return View(itemDto);
            }

            var result = await _itemService.AddItemAsync(itemDto);

            switch (result)
            {
                case ServiceResult.Success:
                    return RedirectToAction(nameof(Index));

                case ServiceResult.AlreadyExists:
                    return AddErrorAndReturn("ItemCode", "Item with this code already exists.", itemDto, nameof(Create));

                default:
                    return AddErrorAndReturn(string.Empty, "Something went wrong.", itemDto, nameof(Create));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Update(string itemCode)
        {
            var item = await _itemService.GetByItemCodeAsync(itemCode);
            if (item is null)
            {
                return NotFound();
            }

            ViewBag.ItemTypes = new SelectList(new List<string> { "Food", "Electronics", "Office supplies" });
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ItemDto itemDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ItemTypes = new SelectList(new List<string> { "Food", "Electronics", "Office supplies" });
                return View(itemDto);
            }

            var result = await _itemService.UpdateItemAsync(itemDto);

            switch (result)
            {
                case ServiceResult.Success:
                    return RedirectToAction(nameof(Index));

                case ServiceResult.NotFound:
                    return NotFound();

                default:
                    return AddErrorAndReturn(string.Empty, "Something went wrong.", itemDto, nameof(Update));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string itemCode)
        {
            var result = await _itemService.DeleteItemAsync(itemCode);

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

        // AJAX
        [HttpGet]
        public async Task<IActionResult> GetItemByCode(string itemCode)
        {
            var item = await _itemService.GetByItemCodeAsync(itemCode);
            if (item is null)
            {
                return Json(null);
            }

            return Json(new
            {
                description = item.Description,
                itemType = item.ItemType,
                cost = item.Cost,
                price = item.Price,
                taxable = item.Taxable
                //quantity = item.Quantity
            });
        }

        private IActionResult AddErrorAndReturn(string key, string message, ItemDto dto, string viewName)
        {
            ModelState.AddModelError(key, message);
            return View(viewName, dto);
        }
    }
}
